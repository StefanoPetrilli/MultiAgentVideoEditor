using MultiAgentVideoEditor.Components.SpeechToText.Models;
using MultiAgentVideoEditor.Components.TopicAnalysis.Models;
using MultiAgentVideoEditor.Components.VideoEditing.Models;
using MultiAgentVideoEditor.Utils;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace MultiAgentVideoEditor.Components.VideoEditing.Services;

public interface IEditorAgentService
{
    ChatClientAgent CreateAgent(IChatClient baseClient);
    Task<EditorResult> IdentifyKeySegmentsAsync(TranscriptionResponse transcription, VideoTopicAnalysis? topicAnalysis = null);
}