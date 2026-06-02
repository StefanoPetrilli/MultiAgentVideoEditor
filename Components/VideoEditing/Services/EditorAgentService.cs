using System.Text.Json;
using MultiAgentVideoEditor.Components.SpeechToText.Models;
using MultiAgentVideoEditor.Components.TopicAnalysis.Models;
using MultiAgentVideoEditor.Components.VideoEditing.Models;
using MultiAgentVideoEditor.Utils;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace MultiAgentVideoEditor.Components.VideoEditing.Services;

public class EditorAgentService(string openRouterApiKey, string openRouterEndpoint, string editorAgentModelName, int targetDurationSeconds) : IEditorAgentService
{
    public ChatClientAgent CreateAgent(IChatClient baseClient)
    {
        return new ChatClientAgent(
            baseClient,
            instructions: $$"""
                You are a video editor agent. Your task is to analyze a transcription of a video
                and select the most important and cohesive narrative segments that tell the core story.
                The total combined duration of selected segments MUST NOT exceed {{targetDurationSeconds}} seconds.

                ### MANDATORY CONSTRAINTS:
                - You MUST select ONLY from the provided segments.
                - You MUST use the segments EXACTLY as they are provided, including their Start and End timestamps.
                - You are NOT allowed to trim, split, or modify the duration of any segment. You either include the WHOLE segment or you do not include it at all.
                - The final selection must be a subset of the original segments.

                You will receive:
                1. The overall Topic and Key Concepts of the video.
                2. The transcription as a list of segments with Start time, End time, and Text.

                Use the Topic and Key Concepts to prioritize segments that are most relevant to the main message.
                Identify the key parts that preserve the essential message and narrative flow.

                First, reason about which segments are most important based on the provided topic analysis and how they form a cohesive narrative.
                Then, output the final selection as a valid JSON object in the following format:
                {"segments": [{"Start": <double>, "End": <double>, "Text": "<string>"}, ...]}

                If you receive feedback from the Reviewer Agent, adjust your selection accordingly and respond again with the JSON format.
                """,
            name: "Editor",
            description: "Identifies key narrative segments from video transcriptions.");
    }

    public async Task<EditorResult> IdentifyKeySegmentsAsync(TranscriptionResponse transcription, VideoTopicAnalysis? topicAnalysis = null)
    {
        IChatClient baseClient = new OpenAIClient(
                new ApiKeyCredential(openRouterApiKey ?? throw new InvalidOperationException("OpenRouter API key is not configured.")),
                new OpenAIClientOptions { Endpoint = new Uri(openRouterEndpoint) })
            .GetChatClient(editorAgentModelName)
            .AsIChatClient();

        ChatClientAgent editor = CreateAgent(baseClient);

        string transcriptionPrompt = BuildTranscriptionPrompt(transcription, topicAnalysis);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.User, transcriptionPrompt)
        };

        AgentResponse response = await editor.RunAsync(messages);

        string? responseText = response.Messages.LastOrDefault()?.Text;
        if (string.IsNullOrEmpty(responseText))
        {
            throw new InvalidOperationException("Editor agent returned an empty response.");
        }

        Console.WriteLine("DEBUG: Editor raw response:");
        Console.WriteLine(responseText);

        string jsonPart = JsonUtils.ExtractJson(responseText);
        EditorResult? result = JsonSerializer.Deserialize<EditorResult>(jsonPart, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (result == null || result.Segments.Count == 0)
        {
            throw new InvalidOperationException("Editor agent failed to produce valid segments.");
        }

        double totalDuration = result.Segments.Sum(s => s.End - s.Start);
        Console.WriteLine($"Editor selected {result.Segments.Count} segments (total: {totalDuration:F1}s / {targetDurationSeconds}s target)");

        return result;
    }

    public static string BuildTranscriptionPrompt(TranscriptionResponse transcription, VideoTopicAnalysis? topicAnalysis = null)
    {
        var lines = new List<string>();

        string? topicHeader = null;
        if (topicAnalysis != null)
        {
            topicHeader = $"### Video Topic: {topicAnalysis.VideoTopic}";
            lines.Add(topicHeader);
            lines.Add("");
        }

        lines.Add("### Transcription Segments");
        if (transcription.Segments == null || transcription.Segments.Count == 0)
        {
            lines.Add(transcription.Text);
        }
        else
        {
            foreach (var seg in transcription.Segments)
            {
                lines.Add($"[{seg.Start:F1}s - {seg.End:F1}s] {seg.Text}");
            }
        }

        if (topicHeader != null)
        {
            lines.Add("");
            lines.Add(topicHeader);
        }

        return string.Join("\n", lines);
    }
}