using MultiAgentVideoEditor.Components.SpeechToText.Models;
using MultiAgentVideoEditor.Components.TopicAnalysis.Models;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MultiAgentVideoEditor.Components.TopicAnalysis.Services;

public interface ITopicAgentService
{
    ChatClientAgent CreateAgent(IChatClient baseClient);
    Task<VideoTopicAnalysis> AnalyzeTopicAsync(TranscriptionResponse transcription);
}