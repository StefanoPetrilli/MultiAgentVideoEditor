using System.Text;
using System.Globalization;
using System.Linq;
using MultiAgentVideoEditor.Components.VideoEditing.Models;
using FFMpegCore;

namespace MultiAgentVideoEditor.Components.VideoEditing.Services;

public class VideoEditingService(string outputFolder) : IVideoEditingService
{
    public async Task<string> CreateVideoAsync(string videoPath, EditorResult editorResult)
    {
        if (editorResult.Segments == null || editorResult.Segments.Count == 0)
        {
            return "No segments provided for editing.";
        }

        string fileName = Path.GetFileNameWithoutExtension(videoPath);
        string extension = Path.GetExtension(videoPath);
        string outputPath = Path.Combine(outputFolder, $"{fileName}_edited_{DateTime.Now:yyyyMMddHHmmss}{extension}");

        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            var analysis = await FFProbe.AnalyseAsync(videoPath);
            bool hasAudio = analysis.AudioStreams.Any();

            var videoFilter = BuildFilter(editorResult.Segments, false);
            var audioFilter = hasAudio ? BuildFilter(editorResult.Segments, true) : null;

            Console.WriteLine($"FFMpeg Video Filter: {videoFilter}");
            if (hasAudio && audioFilter != null)
            {
                Console.WriteLine($"FFMpeg Audio Filter: {audioFilter}");
            }

            bool success = await FFMpegArguments
                .FromFileInput(videoPath)
                .OutputToFile(outputPath, true, options => {
                    options.WithCustomArgument("-vf")
                           .WithCustomArgument(videoFilter);

                    if (hasAudio && audioFilter != null)
                    {
                        options.WithCustomArgument("-af")
                               .WithCustomArgument(audioFilter)
                               .WithAudioCodec(FFMpegCore.Enums.AudioCodec.Aac);
                    }

                    options.WithCustomArgument("-preset")
                           .WithCustomArgument("ultrafast");
                })
                .ProcessAsynchronously();

            return success ? outputPath : "Video processing failed.";
        }
        catch (Exception ex)
        {
            return $"Error during video editing: {ex.Message}";
        }
    }

    private static string BuildFilter(List<EditorSegment> segments, bool isAudio)
    {
        var betweenClauses = segments.Select(s =>
            $"between(t,{s.Start.ToString(CultureInfo.InvariantCulture)},{s.End.ToString(CultureInfo.InvariantCulture)})");

        string filterName = isAudio ? "aselect" : "select";
        string ptsFilter = isAudio ? "asetpts=N/SR/TB" : "setpts=N/FRAME_RATE/TB";

        return $"{filterName}='{string.Join("+", betweenClauses)}',{ptsFilter}";
    }
}