// Topic 6: OpenAI Responses API
// One case: agent with a function (tool) and a filter that intercepts tool calls before they run.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY.");
string model = Environment.GetEnvironmentVariable("OPENAI_CHAT_MODEL_NAME") ?? "gpt-4o-mini";

[Description("Get the current time in a city (for demo purposes, returns a fixed time).")]
static string GetCurrentTime([Description("City name, e.g. Paris or London.")] string city)
    => $"The current time in {city} is 14:30 UTC.";

async ValueTask<object?> ToolCallFilter(
    AIAgent innerAgent,
    FunctionInvocationContext context,
    Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
    CancellationToken cancellationToken)
{
    var call = context.CallContent;
    Console.WriteLine("[Filter] Intercepted tool call:");
    Console.WriteLine($"         Iteration={context.Iteration}, CallIndex={context.FunctionCallIndex}/{context.FunctionCount}");
    if (call is not null)
        Console.WriteLine($"         Name={call.Name}, CallId={call.CallId}, Arguments={call.Arguments}");
    var result = await next(context, cancellationToken);
    Console.WriteLine($"[Filter] Tool result: {result}");
    return result;
}

AIAgent agentWithTool = new OpenAIClient(apiKey)
    .GetResponsesClient(model)
    .AsAIAgent(
        instructions: "You are a helpful assistant. Use the time tool when the user asks about the current time.",
        name: "Assistant",
        tools: [AIFunctionFactory.Create(GetCurrentTime)]);

AIAgent agentWithFilter = agentWithTool.AsBuilder().Use(ToolCallFilter).Build();

Console.WriteLine("Ask: What's the current time in Paris?\n");
var response = await agentWithFilter.RunAsync("What's the current time in Paris?");
Console.WriteLine($"Answer: {response.Text}");
