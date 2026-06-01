using AgenticVideoEditor.Components.SpeechToText.Models;
using AgenticVideoEditor.Components.TopicAnalysis.Models;
using AgenticVideoEditor.Components.VideoEditing.Models;
using AgenticVideoEditor.Utils;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace AgenticVideoEditor.Components.VideoEditing.Services;

public interface IEditorAgentService
{
    ChatClientAgent CreateAgent(IChatClient baseClient);
    Task<EditorResult> IdentifyKeySegmentsAsync(TranscriptionResponse transcription, VideoTopicAnalysis? topicAnalysis = null);
}