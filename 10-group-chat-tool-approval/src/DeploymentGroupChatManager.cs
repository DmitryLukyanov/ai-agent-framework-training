// Custom GroupChatManager: selects next speaker (QA then DevOps).
// Based on: https://github.com/microsoft/agent-framework/blob/main/dotnet/samples/03-workflows/Agents/GroupChatToolApproval/DeploymentGroupChatManager.cs

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace GroupChatToolApproval;

internal sealed class DeploymentGroupChatManager(IReadOnlyList<AIAgent> agents) : GroupChatManager
{
    protected override ValueTask<AIAgent> SelectNextAgentAsync(
        IReadOnlyList<ChatMessage> history,
        CancellationToken cancellationToken = default)
    {
        if (history.Count == 0)
            throw new InvalidOperationException("Conversation is empty; cannot select next speaker.");
        if (IterationCount == 0)
            return new ValueTask<AIAgent>(agents.First(a => a.Name == "QAEngineer"));
        return new ValueTask<AIAgent>(agents.First(a => a.Name == "DevOpsEngineer"));
    }
}
