using MultiAgentVideoEditor.Components.TopicAnalysis.Models;

namespace MultiAgentVideoEditor.Components.TopicAnalysis.Repositories;

public interface ITopicRepository
{
    Task SaveAsync(VideoTopicAnalysis topic);
    Task<VideoTopicAnalysis?> LoadAsync();
}