using AgenticVideoEditor.Components.SpeechToText.Models;

namespace AgenticVideoEditor.Components.SpeechToText.Services;

public interface ISpeechToTextService
{
    Task<TranscriptionResponse> TranscribeAsync(Stream audioStream);
}