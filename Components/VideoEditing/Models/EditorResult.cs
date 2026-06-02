using System.Text.Json.Serialization;

namespace MultiAgentVideoEditor.Components.VideoEditing.Models;

public class EditorResult
{
    [JsonPropertyName("segments")]
    public List<EditorSegment> Segments { get; set; } = [];
}