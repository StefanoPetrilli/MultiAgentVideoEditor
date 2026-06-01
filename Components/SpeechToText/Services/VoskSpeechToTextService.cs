using System.Text.Json;
using AgenticVideoEditor.Components.SpeechToText.Models;
using AgenticVideoEditor.Components.SpeechToText.Repositories;
using Vosk;
using System.IO.Compression;

namespace AgenticVideoEditor.Components.SpeechToText.Services;

public class VoskSpeechToTextService(string language, string tempFolder, bool skipTranscription, ITranscriptionRepository transcriptionRepository) : ISpeechToTextService
{
    private static readonly Dictionary<string, (string url, string name)> ModelMap = new()
    {
        { "en", ("https://alphacephei.com/vosk/models/vosk-model-small-en-us-0.15.zip", "vosk-model-small-en-us-0.15") },
        { "it", ("https://alphacephei.com/vosk/models/vosk-model-small-it-0.22.zip", "vosk-model-small-it-0.22") },
        { "fr", ("https://alphacephei.com/vosk/models/vosk-model-small-fr-0.22.zip", "vosk-model-small-fr-0.22") },
        { "es", ("https://alphacephei.com/vosk/models/vosk-model-small-es-0.42.zip", "vosk-model-small-es-0.42") },
        { "de", ("https://alphacephei.com/vosk/models/vosk-model-small-de-0.15.zip", "vosk-model-small-de-0.15") },
        { "cn", ("https://alphacephei.com/vosk/models/vosk-model-small-cn-0.22.zip", "vosk-model-small-cn-0.22") }
    };

    public async Task<TranscriptionResponse> TranscribeAsync(Stream audioStream)
    {
        if (skipTranscription)
        {
            Console.WriteLine("SkipTranscription is enabled. Attempting to load from cache...");
            var cached = await transcriptionRepository.LoadAsync();
            if (cached != null)
            {
                return cached;
            }
        }

        string currentLanguage = language.ToLower();
        if (!ModelMap.TryGetValue(currentLanguage, out var modelInfo))
        {
            Console.WriteLine($"Warning: Language '{currentLanguage}' not directly mapped. Defaulting to English.");
            modelInfo = ModelMap["en"];
            currentLanguage = "en";
        }

        string modelPath = Path.Combine(tempFolder, $"vosk-model-{currentLanguage}");
        await EnsureModelDownloaded(modelPath, modelInfo.url, modelInfo.name);

        Vosk.Vosk.SetLogLevel(0);
        using var model = new Model(modelPath);
        using var rec = new VoskRecognizer(model, 16000.0f);
        rec.SetWords(true);

        byte[] buffer = new byte[4096];
        int bytesRead;

        var segments = new List<TranscriptionSegment>();
        var fullTranscriptBuilder = new System.Text.StringBuilder();

        while ((bytesRead = await audioStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            if (rec.AcceptWaveform(buffer, bytesRead))
            {
                var result = rec.Result();
                AddSegmentsFromResult(result, segments, fullTranscriptBuilder);
            }
        }

        var finalResult = rec.FinalResult();
        AddSegmentsFromResult(finalResult, segments, fullTranscriptBuilder);

        var response = new TranscriptionResponse
        {
            Text = fullTranscriptBuilder.ToString().Trim(),
            Segments = segments
        };

        await transcriptionRepository.SaveAsync(response);

        return response;
    }

    private void AddSegmentsFromResult(string jsonResult, List<TranscriptionSegment> segments, System.Text.StringBuilder fullTranscript)
    {
        using var doc = JsonDocument.Parse(jsonResult);
        var root = doc.RootElement;

        if (root.TryGetProperty("text", out var textElement))
        {
            string text = textElement.GetString() ?? "";
            if (string.IsNullOrWhiteSpace(text)) return;

            fullTranscript.Append(text).Append(" ");

            if (root.TryGetProperty("result", out var wordsArray) && wordsArray.GetArrayLength() > 0)
            {
                double start = wordsArray[0].GetProperty("start").GetDouble();
                double end = wordsArray[wordsArray.GetArrayLength() - 1].GetProperty("end").GetDouble();

                segments.Add(new TranscriptionSegment
                {
                    Start = start,
                    End = end,
                    Text = text
                });
            }
        }
    }

    private async Task EnsureModelDownloaded(string modelPath, string url, string zipName)
    {
        if (Directory.Exists(modelPath)) return;

        if (!Directory.Exists(tempFolder))
        {
            Directory.CreateDirectory(tempFolder);
        }

        string zipPath = Path.Combine(tempFolder, $"{zipName}.zip");

        if (!File.Exists(zipPath))
        {
            Console.WriteLine($"Downloading Vosk model ({zipName}) to {zipPath}...");
            using var client = new HttpClient();
            var data = await client.GetByteArrayAsync(url);
            await File.WriteAllBytesAsync(zipPath, data);
            Console.WriteLine("Model downloaded.");
        }

        Console.WriteLine($"Extracting Vosk model {zipName} to {tempFolder}...");
        ZipFile.ExtractToDirectory(zipPath, tempFolder);

        string extractedPath = Path.Combine(tempFolder, zipName);
        if (Directory.Exists(extractedPath))
        {
            Directory.Move(extractedPath, modelPath);
        }

        File.Delete(zipPath);
        Console.WriteLine("Model extraction complete.");
    }
}