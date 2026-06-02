using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace MultiAgentVideoEditor.Utils;

public class VideoWorkflowManager(IReadOnlyList<AIAgent> agents) : RoundRobinGroupChatManager(agents)
{
    protected override ValueTask<bool> ShouldTerminateAsync(IReadOnlyList<ChatMessage> history, CancellationToken cancellationToken = default)
    {
        var lastMessage = history.LastOrDefault();
        bool isApproved = lastMessage?.AuthorName == "Reviewer" &&
                          lastMessage.Text?.Trim().Contains("APPROVED", StringComparison.OrdinalIgnoreCase) == true;

        return ValueTask.FromResult(isApproved);
    }
}