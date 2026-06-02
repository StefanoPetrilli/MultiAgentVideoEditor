using MultiAgentVideoEditor.Components.VideoEditing.Models;

namespace MultiAgentVideoEditor.Components.VideoEditing.Repositories;

public class EditorResultRepository : IEditorResultRepository
{
    public EditorResult? Result { get; private set; }

    public Task SaveAsync(EditorResult result)
    {
        Result = result;
        Console.WriteLine($"Editor result saved ({result.Segments.Count} segments).");
        return Task.CompletedTask;
    }
}