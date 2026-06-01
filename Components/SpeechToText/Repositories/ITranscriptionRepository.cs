using AgenticVideoEditor.Components.SpeechToText.Models;

namespace AgenticVideoEditor.Components.SpeechToText.Repositories;

public interface ITranscriptionRepository
{
    TranscriptionResponse? Transcription { get; }
    Task SaveAsync(TranscriptionResponse transcription);
    Task<TranscriptionResponse?> LoadAsync();
}