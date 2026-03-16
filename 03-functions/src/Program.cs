// Topic 3: Functions (tools)
// Register a C# method as a tool; the model can call it and use the result.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY.");
string model = Environment.GetEnvironmentVariable("OPENAI_CHAT_MODEL_NAME") ?? "gpt-4o-mini";

[Description("Get the current weather for a location.")]
static string GetWeather(
    [Description("City name, e.g. London or Paris.")] string location)
    => $"The weather in {location} is sunny, 22°C.";

AIAgent agent = new OpenAIClient(apiKey)
    .GetChatClient(model)
    .AsAIAgent(
        instructions: "You are a helpful assistant. Use the weather tool when the user asks about weather.",
        name: "Assistant",
        tools: [AIFunctionFactory.Create(GetWeather)]);

var response = await agent.RunAsync("What's the weather in Berlin?");
Console.WriteLine(response.Text);
