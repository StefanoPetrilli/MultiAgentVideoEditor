using System.Text.Json;
using MultiAgentVideoEditor.Components.SpeechToText.Models;
using MultiAgentVideoEditor.Components.TopicAnalysis.Models;
using MultiAgentVideoEditor.Components.VideoEditing.Models;
using MultiAgentVideoEditor.Components.VideoEditing.Repositories;
using MultiAgentVideoEditor.Utils;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace MultiAgentVideoEditor.Components.VideoEditing.Services;

public class EditorReviewerWorkflowService(
    IEditorAgentService editorService,
    IReviewerAgentService reviewerService,
    IEditorResultRepository editorResultRepository,
    string openRouterApiKey,
    string openRouterEndpoint,
    string editorAgentModelName,
    string reviewerAgentModelName) : IEditorReviewerWorkflowService
{
    public async Task<EditorResult> RunEditorReviewerLoopAsync(TranscriptionResponse transcription, VideoTopicAnalysis topicAnalysis)
    {
        IChatClient editorBaseClient = new OpenAIClient(
                new ApiKeyCredential(openRouterApiKey ?? throw new InvalidOperationException("OpenRouter API key is not configured.")),
                new OpenAIClientOptions { Endpoint = new Uri(openRouterEndpoint) })
            .GetChatClient(editorAgentModelName)
            .AsIChatClient();

        editorBaseClient = new ThinkingDisplayChatClient(editorBaseClient);

        ChatClientAgent editorAgent = editorService.CreateAgent(editorBaseClient);

        IChatClient reviewerBaseClient = new OpenAIClient(
                new ApiKeyCredential(openRouterApiKey ?? throw new InvalidOperationException("OpenRouter API key is not configured.")),
                new OpenAIClientOptions { Endpoint = new Uri(openRouterEndpoint) })
            .GetChatClient(reviewerAgentModelName)
            .AsIChatClient();

        ChatClientAgent reviewerAgent = reviewerService.CreateAgent(reviewerBaseClient);

        var workflow = AgentWorkflowBuilder
            .CreateGroupChatBuilderWith(agents => new VideoWorkflowManager(agents) { MaximumIterationCount = 5 })
            .AddParticipants(editorAgent, reviewerAgent)
            .Build();

        string transcriptionPrompt = EditorAgentService.BuildTranscriptionPrompt(transcription, topicAnalysis);
        var workflowMessages = new List<ChatMessage> {
            new(ChatRole.User, transcriptionPrompt)
        };

        EditorResult? finalEditorResult = null;

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, workflowMessages);
        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

        string? lastExecutorId = null;

        await foreach (WorkflowEvent evt in run.WatchStreamAsync().ConfigureAwait(false))
        {
            if (evt is AgentResponseUpdateEvent update)
            {
                if (update.ExecutorId != lastExecutorId)
                {
                    if (lastExecutorId != null)
                        Console.WriteLine();
                    Console.Write($"\n[{update.ExecutorId}]: ");
                    lastExecutorId = update.ExecutorId;
                }

                AgentResponse response = update.AsResponse();
                foreach (ChatMessage message in response.Messages)
                {
                    string? chunk = message.Text;
                    if (!string.IsNullOrEmpty(chunk))
                        Console.Write(chunk);
                }
            }
            else if (evt is WorkflowOutputEvent output)
            {
                if (lastExecutorId != null)
                    Console.WriteLine();
                var conversationHistory = output.As<List<ChatMessage>>();
                if (conversationHistory != null)
                {
                    var lastEditorMessage = conversationHistory.LastOrDefault(m => m.AuthorName == "Editor");
                    if (lastEditorMessage != null && lastEditorMessage.Text != null)
                    {
                        try
                        {
                            string jsonPart = JsonUtils.ExtractJson(lastEditorMessage.Text);
                            finalEditorResult = JsonSerializer.Deserialize<EditorResult>(jsonPart, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error deserializing editor result: {ex.Message}");
                        }
                    }
                }
                break;
            }
        }

        if (finalEditorResult == null)
        {
            throw new InvalidOperationException("Failed to obtain an approved editor result.");
        }

        await editorResultRepository.SaveAsync(finalEditorResult);

        return finalEditorResult;
    }
}
