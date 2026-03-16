// Scenario: Group chat with tool-approval (human-in-the-loop for sensitive tools).
// Based on: https://github.com/microsoft/agent-framework/blob/main/dotnet/samples/03-workflows/Agents/GroupChatToolApproval/Program.cs
// Multi-agent workflow: QA and DevOps agents; DeployToProduction requires approval.

using System.ComponentModel;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;
using GroupChatToolApproval;

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT is not set.");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "gpt-4o-mini";

IChatClient client = new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsIChatClient();

ChatClientAgent qaEngineer = new(
    client,
    "You are a QA engineer. Run the appropriate test suites and report results.",
    "QAEngineer",
    "QA engineer who runs tests",
    [AIFunctionFactory.Create(RunTests)]);

ChatClientAgent devopsEngineer = new(
    client,
    "You are a DevOps engineer. Check staging, create rollback plan, then deploy. Ensure safety before deploying.",
    "DevOpsEngineer",
    "DevOps engineer who handles deployments",
    [
        AIFunctionFactory.Create(CheckStagingStatus),
        AIFunctionFactory.Create(CreateRollbackPlan),
        new ApprovalRequiredAIFunction(AIFunctionFactory.Create(DeployToProduction))
    ]);

DeploymentGroupChatManager manager = new([qaEngineer, devopsEngineer]) { MaximumIterationCount = 4 };

Workflow workflow = AgentWorkflowBuilder
    .CreateGroupChatBuilderWith(_ => manager)
    .AddParticipants([qaEngineer, devopsEngineer])
    .Build();

Console.WriteLine("Starting group chat workflow for software deployment...");
List<ChatMessage> messages = [new ChatMessage(ChatRole.User, "We need to deploy version 2.4.0 to production. Please coordinate the deployment.")];

await using Run run = await InProcessExecution.RunAsync(workflow, messages);
// Full streaming (Lockstep.RunStreamingAsync, TrySendMessageAsync, WatchStreamAsync, approval handling)
// may require a matching Microsoft.Agents.AI.Workflows version; see agent-framework sample.
Console.WriteLine("Deployment workflow run started. See agent-framework GroupChatToolApproval sample for full streaming.");

[Description("Run automated tests for the application.")]
static string RunTests([Description("Name of the test suite")] string testSuite)
    => $"Test suite '{testSuite}' completed: 47 passed, 0 failed.";

[Description("Check the current status of the staging environment.")]
static string CheckStagingStatus()
    => "Staging: Healthy, Version 2.3.0 deployed.";

[Description("Deploy to production. Requires human approval.")]
static string DeployToProduction([Description("Version to deploy")] string version, [Description("Components")] string components)
    => $"Production deployment complete: Version {version}, Components: {components}";

[Description("Create a rollback plan for the deployment.")]
static string CreateRollbackPlan([Description("Version being deployed")] string version)
    => $"Rollback plan for {version}: Automated rollback to v2.2.0 if health checks fail within 5 minutes.";
