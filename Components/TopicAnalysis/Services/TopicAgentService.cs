using System.Text.Json;
using MultiAgentVideoEditor.Components.SpeechToText.Models;
using MultiAgentVideoEditor.Components.TopicAnalysis.Models;
using MultiAgentVideoEditor.Components.TopicAnalysis.Repositories;
using MultiAgentVideoEditor.Utils;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace MultiAgentVideoEditor.Components.TopicAnalysis.Services;

public class TopicAgentService(string openRouterApiKey, string openRouterEndpoint, string orchestratorAgentModelName, ITopicRepository topicRepository) : ITopicAgentService
{
    public ChatClientAgent CreateAgent(IChatClient baseClient)
    {
        return new ChatClientAgent(
            baseClient,
            instructions: """
                You are a video analysis agent. Your task is to analyze a transcription of a video
                and determine what the video is about.

                Provide your analysis as a valid JSON object in the following format:
                {
                    "videoTopic": "A concise summary of the main topic of the video"
                }
                """,
            name: "TopicAnalyzer",
            description: "Analyzes video transcriptions to identify the main topic.");
    }

    public async Task<VideoTopicAnalysis> AnalyzeTopicAsync(TranscriptionResponse transcription)
    {
        Console.WriteLine("Analyzing video topic and key concepts...");
        var cached = await topicRepository.LoadAsync();
        if (cached != null)
        {
            Console.WriteLine("Loaded topic analysis from cache.");
            return cached;
        }

        IChatClient baseClient = new OpenAIClient(
                new ApiKeyCredential(openRouterApiKey ?? throw new InvalidOperationException("OpenRouter API key is not configured.")),
                new OpenAIClientOptions { Endpoint = new Uri(openRouterEndpoint) })
            .GetChatClient(orchestratorAgentModelName)
            .AsIChatClient();

        ChatClientAgent agent = CreateAgent(baseClient);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.User, transcription.Text)
        };

        AgentResponse response = await agent.RunAsync(messages);

        string? responseText = response.Messages.LastOrDefault()?.Text;
        if (string.IsNullOrEmpty(responseText))
        {
            throw new InvalidOperationException("Topic agent returned an empty response.");
        }

        string jsonPart = JsonUtils.ExtractJson(responseText);
        VideoTopicAnalysis? result = JsonSerializer.Deserialize<VideoTopicAnalysis>(jsonPart, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (result == null)
        {
            throw new InvalidOperationException("Topic agent failed to produce valid analysis.");
        }

        await topicRepository.SaveAsync(result);

        return result;
    }
}