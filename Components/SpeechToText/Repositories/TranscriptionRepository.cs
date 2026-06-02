using System.Text.Json;
using MultiAgentVideoEditor.Components.SpeechToText.Models;

namespace MultiAgentVideoEditor.Components.SpeechToText.Repositories;

public class TranscriptionRepository(string outputFolder) : ITranscriptionRepository
{
    public TranscriptionResponse? Transcription { get; private set; }
    private string FilePath => Path.Combine(outputFolder, "transcription.json");

    public async Task SaveAsync(TranscriptionResponse transcription)
    {
        Transcription = transcription;
        var json = JsonSerializer.Serialize(transcription, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(FilePath, json);
        Console.WriteLine($"Transcription saved to {FilePath}.");
    }

    public async Task<TranscriptionResponse?> LoadAsync()
    {
        if (File.Exists(FilePath))
        {
            var json = await File.ReadAllTextAsync(FilePath);
            Transcription = JsonSerializer.Deserialize<TranscriptionResponse>(json);
            Console.WriteLine($"Transcription loaded from {FilePath}.");
            return Transcription;
        }

        Console.WriteLine("No saved transcription found.");
        return null;
    }
}