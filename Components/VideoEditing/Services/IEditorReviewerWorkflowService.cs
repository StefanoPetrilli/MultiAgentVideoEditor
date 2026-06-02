using MultiAgentVideoEditor.Components.SpeechToText.Models;
using MultiAgentVideoEditor.Components.TopicAnalysis.Models;
using MultiAgentVideoEditor.Components.VideoEditing.Models;

namespace MultiAgentVideoEditor.Components.VideoEditing.Services;

public interface IEditorReviewerWorkflowService
{
    Task<EditorResult> RunEditorReviewerLoopAsync(TranscriptionResponse transcription, VideoTopicAnalysis topicAnalysis);
}
