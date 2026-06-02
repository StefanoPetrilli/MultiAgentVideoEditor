using System.Text.Json;
using MultiAgentVideoEditor.Components.TopicAnalysis.Models;

namespace MultiAgentVideoEditor.Components.TopicAnalysis.Repositories;

public class TopicRepository(string outputFolder) : ITopicRepository
{
    private string TopicPath => Path.Combine(outputFolder, "topic_analysis.json");


    public async Task SaveAsync(VideoTopicAnalysis topic)
    {
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        string json = JsonSerializer.Serialize(topic, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(TopicPath, json);
        Console.WriteLine($"Topic analysis saved to {TopicPath}");
    }

    public async Task<VideoTopicAnalysis?> LoadAsync()
    {
        if (!File.Exists(TopicPath))
        {
            return null;
        }

        string json = await File.ReadAllTextAsync(TopicPath);
        return JsonSerializer.Deserialize<VideoTopicAnalysis>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
}