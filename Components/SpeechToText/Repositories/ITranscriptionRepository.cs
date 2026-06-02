using MultiAgentVideoEditor.Components.SpeechToText.Models;

namespace MultiAgentVideoEditor.Components.SpeechToText.Repositories;

public interface ITranscriptionRepository
{
    TranscriptionResponse? Transcription { get; }
    Task SaveAsync(TranscriptionResponse transcription);
    Task<TranscriptionResponse?> LoadAsync();
}