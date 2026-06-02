namespace MultiAgentVideoEditor.Components.AudioExtraction.Services;

public interface IAudioExtractionService
{
    Task<Stream> ExtractAudioAsync(string videoPath);
}