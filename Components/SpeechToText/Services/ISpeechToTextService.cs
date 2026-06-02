using MultiAgentVideoEditor.Components.SpeechToText.Models;

namespace MultiAgentVideoEditor.Components.SpeechToText.Services;

public interface ISpeechToTextService
{
    Task<TranscriptionResponse> TranscribeAsync(Stream audioStream);
}