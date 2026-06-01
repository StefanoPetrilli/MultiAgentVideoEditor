using AgenticVideoEditor.Components.VideoEditing.Models;

namespace AgenticVideoEditor.Components.VideoEditing.Services;

public interface IVideoEditingService
{
    Task<string> CreateVideoAsync(string videoPath, EditorResult editorResult);
}