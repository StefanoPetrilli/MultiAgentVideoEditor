using FFMpegCore;
using FFMpegCore.Pipes;

namespace MultiAgentVideoEditor.Components.AudioExtraction.Services;

public class AudioExtractionService : IAudioExtractionService
{
    public async Task<Stream> ExtractAudioAsync(string videoPath)
    {
        var outputStream = new MemoryStream();

        Console.WriteLine("Extracting audio to memory (16kHz, Mono, WAV) using FFMpegCore...");

        await FFMpegArguments
            .FromFileInput(videoPath)
            .OutputToPipe(new StreamPipeSink(outputStream), options => options
                .WithAudioSamplingRate(16000)
                .WithCustomArgument("-ac 1")
                .WithCustomArgument("-c:a pcm_s16le")
                .ForceFormat("wav"))
            .ProcessAsynchronously();

        outputStream.Position = 0;
        Console.WriteLine($"Audio extracted to memory. Size: {outputStream.Length / 1024.0 / 1024.0:F2} MB");
        return outputStream;
    }
}