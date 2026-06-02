using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MultiAgentVideoEditor.Components.VideoEditing.Services;

public interface IReviewerAgentService
{
    ChatClientAgent CreateAgent(IChatClient baseClient);
}