using AgenticVideoEditor.Components.SpeechToText.Models;
using AgenticVideoEditor.Components.TopicAnalysis.Models;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgenticVideoEditor.Components.TopicAnalysis.Services;

public interface ITopicAgentService
{
    ChatClientAgent CreateAgent(IChatClient baseClient);
    Task<VideoTopicAnalysis> AnalyzeTopicAsync(TranscriptionResponse transcription);
}