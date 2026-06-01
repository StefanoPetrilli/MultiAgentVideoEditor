using AgenticVideoEditor.Components.SpeechToText.Models;
using AgenticVideoEditor.Components.TopicAnalysis.Models;
using AgenticVideoEditor.Components.VideoEditing.Models;

namespace AgenticVideoEditor.Components.VideoEditing.Services;

public interface IEditorReviewerWorkflowService
{
    Task<EditorResult> RunEditorReviewerLoopAsync(TranscriptionResponse transcription, VideoTopicAnalysis topicAnalysis);
}
