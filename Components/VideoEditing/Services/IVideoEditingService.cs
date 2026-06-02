using MultiAgentVideoEditor.Components.VideoEditing.Models;

namespace MultiAgentVideoEditor.Components.VideoEditing.Services;

public interface IVideoEditingService
{
    Task<string> CreateVideoAsync(string videoPath, EditorResult editorResult);
}