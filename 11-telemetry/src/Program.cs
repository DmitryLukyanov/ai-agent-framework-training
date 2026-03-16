// Topic 11: Agent telemetry (framework built-in OpenTelemetry)
// Use the Agent Framework's built-in observability: .AsBuilder().UseOpenTelemetry().Build()
// so the agent pipeline emits traces (and optionally metrics/logs) per OpenTelemetry GenAI conventions.
// See: https://learn.microsoft.com/en-us/agent-framework/user-guide/agents/agent-observability

using Microsoft.Agents.AI;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenAI;
using OpenAI.Chat;

const string ServiceName = "AgentTelemetryDemo";

// Subscribe to the framework's telemetry and export to console.
// The framework emits from sources such as Microsoft.Agents.AI / Microsoft.Extensions.AI.
using var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(ServiceName))
    .AddSource("*Microsoft.Agents.AI*")
    .AddSource("*Microsoft.Extensions.AI*")
    .AddSource("*Microsoft.Extensions.Agents*")
    .AddConsoleExporter()
    .Build();

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY.");
string model = Environment.GetEnvironmentVariable("OPENAI_CHAT_MODEL_NAME") ?? "gpt-4o-mini";

AIAgent agent = new OpenAIClient(apiKey)
    .GetChatClient(model)
    .AsAIAgent(instructions: "You are a helpful assistant. Reply in one short sentence.", name: "TelemetryDemoAgent");

// Use the framework's built-in OpenTelemetry: instrument the agent pipeline
AIAgent instrumentedAgent = agent.AsBuilder().UseOpenTelemetry(sourceName: ServiceName).Build();

Console.WriteLine("=== Agent telemetry (framework built-in) ===\n");
Console.WriteLine("Traces from the agent pipeline will appear below (OpenTelemetry GenAI conventions).\n");

var response = await instrumentedAgent.RunAsync("What is 2 + 2? Reply with only the number.");
Console.WriteLine($"Answer: {response.Text}");
