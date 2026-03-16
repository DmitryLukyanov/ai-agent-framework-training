// Topic 1: General GPT model calls
// Create an agent, get a text response. Uses local history (session) for multi-turn chat.

using System.Text.Json;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY.");
string model = Environment.GetEnvironmentVariable("OPENAI_CHAT_MODEL_NAME") ?? "gpt-4o-mini";

AIAgent agent = new OpenAIClient(apiKey)
    .GetChatClient(model)
    .AsAIAgent(instructions: "You are a helpful assistant. Be brief.", name: "Assistant");

// Local history: session is stored in this process (in memory). Persist by serializing to JSON
// and saving to file (or your server); restore with DeserializeSessionAsync.
const string SessionFilePath = "session.json";
AgentSession session;
if (File.Exists(SessionFilePath))
{
    string json = await File.ReadAllTextAsync(SessionFilePath);
    using var doc = JsonDocument.Parse(json);
    session = await agent.DeserializeSessionAsync(doc.RootElement);
    Console.WriteLine("(Restored session from session.json)\n");
}
else
{
    session = await agent.CreateSessionAsync();
}

Console.WriteLine("Chat (local history). Type a message and press Enter; type 'exit' to quit.\n");
while (true)
{
    Console.Write("You: ");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;
    var response = await agent.RunAsync(input, session);
    Console.WriteLine($"Assistant: {response.Text}\n");
}

// Persist session to file so it can be restored on next run (or stored on your server).
System.Text.Json.JsonElement serialized = await agent.SerializeSessionAsync(session);
await File.WriteAllTextAsync(SessionFilePath, serialized.GetRawText());
Console.WriteLine("Session saved to session.json.");
