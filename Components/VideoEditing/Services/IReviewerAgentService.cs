using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgenticVideoEditor.Components.VideoEditing.Services;

public interface IReviewerAgentService
{
    ChatClientAgent CreateAgent(IChatClient baseClient);
}