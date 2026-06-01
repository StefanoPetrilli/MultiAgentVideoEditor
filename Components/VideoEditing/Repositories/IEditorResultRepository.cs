using AgenticVideoEditor.Components.VideoEditing.Models;

namespace AgenticVideoEditor.Components.VideoEditing.Repositories;

public interface IEditorResultRepository
{
    EditorResult? Result { get; }
    Task SaveAsync(EditorResult result);
}