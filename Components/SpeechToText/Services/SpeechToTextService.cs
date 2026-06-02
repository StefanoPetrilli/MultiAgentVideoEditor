using MultiAgentVideoEditor.Components.SpeechToText.Models;
using Whisper.net;
using Whisper.net.Ggml;

namespace MultiAgentVideoEditor.Components.SpeechToText.Services;

public class SpeechToTextService(string modelsFolder) : ISpeechToTextService
{
    public async Task<TranscriptionResponse> TranscribeAsync(Stream audioStream)
    {
        string modelName = "ggml-large-v3-turbo.bin";
        string modelPath = Path.Combine(modelsFolder, modelName);

        await EnsureModelDownloaded(modelPath, modelName);

        using var factory = WhisperFactory.FromPath(modelPath);

        using var processor = factory.CreateBuilder()
            .WithLanguage("auto")
            .WithTokenTimestamps()
            .Build();

        var wordSegments = new List<TranscriptionSegment>();
        var fullTranscriptBuilder = new System.Text.StringBuilder();

        await foreach (var segment in processor.ProcessAsync(audioStream))
        {
            if (segment.Tokens != null)
            {
                foreach (var token in segment.Tokens)
                {
                    if (token.Text == null) continue;

                    string text = token.Text.Replace(" ", " ").Trim();
                    if (string.IsNullOrEmpty(text)) continue;
                    if (text.StartsWith("[") && text.EndsWith("]")) continue;

                    wordSegments.Add(new TranscriptionSegment
                    {
                        Start = token.Start / 1000.0,
                        End = token.End / 1000.0,
                        Text = text
                    });

                    fullTranscriptBuilder.Append(token.Text);
                }
            }
        }

        var fullTranscript = fullTranscriptBuilder.ToString();
        Console.WriteLine($"Transcription length: {fullTranscript.Length} characters.");
        Console.WriteLine($"Total word segments: {wordSegments.Count}");

        return new TranscriptionResponse
        {
            Text = fullTranscript.Trim(),
            Segments = wordSegments
        };
    }

    private async Task EnsureModelDownloaded(string modelPath, string modelName)
    {
        if (!File.Exists(modelPath))
        {
            if (!Directory.Exists(modelsFolder))
            {
                Directory.CreateDirectory(modelsFolder);
            }
            Console.WriteLine($"Downloading Whisper model to {modelPath}...");
            using var modelStream = await WhisperGgmlDownloader.Default.GetGgmlModelAsync(GgmlType.LargeV3Turbo);
            using var fileStream = File.OpenWrite(modelPath);
            await modelStream.CopyToAsync(fileStream);
            Console.WriteLine("Model downloaded successfully.");
        }
    }
}