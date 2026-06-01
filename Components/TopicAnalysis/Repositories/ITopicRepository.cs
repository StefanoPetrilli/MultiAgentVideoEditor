using AgenticVideoEditor.Components.TopicAnalysis.Models;

namespace AgenticVideoEditor.Components.TopicAnalysis.Repositories;

public interface ITopicRepository
{
    Task SaveAsync(VideoTopicAnalysis topic);
    Task<VideoTopicAnalysis?> LoadAsync();
}