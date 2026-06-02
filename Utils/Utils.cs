using System.Text.RegularExpressions;

namespace MultiAgentVideoEditor.Utils;

public static partial class JsonUtils
{
    public static string EnsureVideoExists(string inputFolder)
    {
        if (!Directory.Exists(inputFolder))
        {
            Directory.CreateDirectory(inputFolder);
            Console.WriteLine($"Created missing input folder: {inputFolder}");
        }

        string videoPath = Path.Combine(inputFolder, "video.mp4");
        if (!File.Exists(videoPath))
        {
            Console.WriteLine($"Error: 'video.mp4' not found in the Input folder.");
            Console.WriteLine($"Please place the file at: {videoPath}");
            Environment.Exit(1);
        }

        return Path.GetFullPath(videoPath);
    }

    public static string ExtractJson(string input)
    {
        var match = MyRegex().Match(input);
        return match.Success ? match.Value : input;
    }

  [GeneratedRegex(@"\{[\s\S]*\}", RegexOptions.Multiline)]
  private static partial Regex MyRegex();
}