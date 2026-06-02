using System.Text.Json.Serialization;

namespace MultiAgentVideoEditor.Components.SpeechToText.Models;

public class TranscriptionResponse
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = "";

    [JsonPropertyName("language")]
    public string? Language { get; set; }

    [JsonPropertyName("segments")]
    public List<TranscriptionSegment>? Segments { get; set; }
}