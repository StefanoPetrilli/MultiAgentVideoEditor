namespace MultiAgentVideoEditor.Components.SpeechToText.Models;

public class TranscriptionSegment
{
    public double Start { get; set; }
    public double End { get; set; }
    public string Text { get; set; } = "";
}