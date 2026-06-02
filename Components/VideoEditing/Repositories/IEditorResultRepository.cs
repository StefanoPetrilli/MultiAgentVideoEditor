using MultiAgentVideoEditor.Components.VideoEditing.Models;

namespace MultiAgentVideoEditor.Components.VideoEditing.Repositories;

public interface IEditorResultRepository
{
    EditorResult? Result { get; }
    Task SaveAsync(EditorResult result);
}