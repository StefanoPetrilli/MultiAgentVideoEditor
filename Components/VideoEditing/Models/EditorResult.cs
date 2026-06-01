using System.Text.Json.Serialization;

namespace AgenticVideoEditor.Components.VideoEditing.Models;

public class EditorResult
{
    [JsonPropertyName("segments")]
    public List<EditorSegment> Segments { get; set; } = [];
}