// Scenario: Multi-agent conditional orchestration with Durable Task.
// Orchestrator: spam detection agent -> if spam handle spam else email agent drafts reply and send.

using System.Text.Json;
using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using DurableConditionals;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DurableTask;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.DurableTask.Client.AzureManaged;
using Microsoft.DurableTask.Worker;
using Microsoft.DurableTask.Worker.AzureManaged;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

string endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT is not set.");
string deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME")
    ?? throw new InvalidOperationException("AZURE_OPENAI_DEPLOYMENT_NAME is not set.");
string dtsConnectionString = Environment.GetEnvironmentVariable("DURABLE_TASK_SCHEDULER_CONNECTION_STRING")
    ?? "Endpoint=http://localhost:8080;TaskHub=default;Authentication=None";

string? azureOpenAiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");
AzureOpenAIClient client = !string.IsNullOrEmpty(azureOpenAiKey)
    ? new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(azureOpenAiKey))
    : new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential());

const string SpamDetectionAgentName = "SpamDetectionAgent";
const string SpamDetectionAgentInstructions =
    "You are an expert email spam detection system. Analyze emails and determine if they are spam. Return JSON with 'is_spam' (boolean) and 'reason' (string).";
const string EmailAssistantAgentName = "EmailAssistantAgent";
const string EmailAssistantAgentInstructions =
    "You are a professional email assistant. Draft a professional reply. Return JSON with a 'response' field containing the reply.";

AIAgent spamDetectionAgent = client.GetChatClient(deploymentName).AsAIAgent(SpamDetectionAgentInstructions, SpamDetectionAgentName);
AIAgent emailAssistantAgent = client.GetChatClient(deploymentName).AsAIAgent(EmailAssistantAgentInstructions, EmailAssistantAgentName);

static async Task<string> RunOrchestratorAsync(TaskOrchestrationContext context, Email email)
{
    DurableAIAgent spamDetectionAgent = context.GetAgent(SpamDetectionAgentName);
    AgentSession spamSession = await spamDetectionAgent.CreateSessionAsync();
    AgentResponse spamDetectionResponse = await spamDetectionAgent.RunAsync(
        $"Analyze this email for spam. Return JSON with 'is_spam' and 'reason':\nEmail: {email.EmailContent}",
        spamSession);
    DetectionResult result = JsonSerializer.Deserialize<DetectionResult>(spamDetectionResponse.Text ?? "{}") ?? new DetectionResult();

    if (result.IsSpam)
        return await context.CallActivityAsync<string>(nameof(HandleSpamEmail), result.Reason);

    DurableAIAgent emailAssistantAgent = context.GetAgent(EmailAssistantAgentName);
    AgentSession emailSession = await emailAssistantAgent.CreateSessionAsync();
    AgentResponse emailAssistantResponse = await emailAssistantAgent.RunAsync(
        $"Draft a professional response to this email. Return JSON with 'response' field:\nEmail: {email.EmailContent}",
        emailSession);
    EmailResponse emailResponse = JsonSerializer.Deserialize<EmailResponse>(emailAssistantResponse.Text ?? "{}") ?? new EmailResponse();
    return await context.CallActivityAsync<string>(nameof(SendEmail), emailResponse.Response);
}

static string HandleSpamEmail(TaskActivityContext context, string reason)
{
    Console.WriteLine($"Email marked as spam: {reason}");
    return $"Spam: {reason}";
}

static string SendEmail(TaskActivityContext context, string message)
{
    Console.WriteLine($"Email sent: {message}");
    return message;
}

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureLogging(lb => lb.SetMinimumLevel(LogLevel.Warning))
    .ConfigureServices(services =>
    {
        services.ConfigureDurableAgents(
            options => options.AddAIAgent(spamDetectionAgent).AddAIAgent(emailAssistantAgent),
            workerBuilder: builder =>
            {
                builder.UseDurableTaskScheduler(dtsConnectionString);
                builder.AddTasks(registry =>
                {
                    registry.AddOrchestratorFunc(nameof(RunOrchestratorAsync), (TaskOrchestrationContext ctx) => RunOrchestratorAsync(ctx, ctx.GetInput<Email>()!));
                    registry.AddActivityFunc<string, string>(nameof(HandleSpamEmail), (ctx, reason) => Task.FromResult(HandleSpamEmail(ctx, reason)));
                    registry.AddActivityFunc<string, string>(nameof(SendEmail), (ctx, message) => Task.FromResult(SendEmail(ctx, message)));
                });
            },
            clientBuilder: b => b.UseDurableTaskScheduler(dtsConnectionString));
    })
    .Build();

await host.StartAsync();
var durableTaskClient = host.Services.GetRequiredService<DurableTaskClient>();

Console.WriteLine("=== Multi-Agent Conditional Orchestration ===");
Console.WriteLine("Enter email content:");
string? emailContent = Console.ReadLine();
if (string.IsNullOrWhiteSpace(emailContent)) { Console.WriteLine("Email content required."); return; }

var email = new Email { EmailId = $"email-{Guid.NewGuid():N}", EmailContent = emailContent };
string instanceId = await durableTaskClient.ScheduleNewOrchestrationInstanceAsync(nameof(RunOrchestratorAsync), email);
Console.WriteLine($"Started orchestration: {instanceId}");
var status = await durableTaskClient.WaitForInstanceCompletionAsync(instanceId, getInputsAndOutputs: true);

if (status.RuntimeStatus == OrchestrationRuntimeStatus.Completed)
    Console.WriteLine("Result: " + status.ReadOutputAs<string>());
else if (status.RuntimeStatus == OrchestrationRuntimeStatus.Failed)
    Console.WriteLine("Failed: " + status.FailureDetails?.ErrorMessage);

await host.StopAsync();
