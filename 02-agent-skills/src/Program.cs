// Topic 2: Agent Skills
// Agent Skills are modular packages of instructions and resources (advertise → load → read).
// This project includes the travel-booking skill in skills/; the runnable code uses the same
// agent pattern as topic 6 (Responses API).

using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Responses;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY.");
string model = Environment.GetEnvironmentVariable("OPENAI_CHAT_MODEL_NAME") ?? "gpt-4o-mini";

// Agent with instructions that reference the travel-booking policy (skills are in skills/travel-booking/).
// In the full framework sample, skills are advertised and loaded via FileAgentSkillsProvider.
AIAgent agent = new OpenAIClient(apiKey)
    .GetResponsesClient(model)
    .AsAIAgent(
        instructions: "You are a helpful assistant. When asked about business travel booking, use the Contoso travel policy: " +
            "economy flights (premium economy if >6 hours); book ≥14 days domestic; manager approval if flight >$800 or hotel >$250/night. " +
            "Use skills/travel-booking for channels, limits, and the request template. Be brief.",
        name: "SkillsAgent");

Console.WriteLine("Example 1: Travel policy (approval and class)");
Console.WriteLine("---------------------------------------");
AgentResponse r1 = await agent.RunAsync("I need to book a flight to London next month, about $1,200. Do I need approval? Can I book premium economy?");
Console.WriteLine($"Agent: {r1.Text}\n");

Console.WriteLine("Example 2: Draft travel request");
Console.WriteLine("---------------------------------------");
AgentSession session = await agent.CreateSessionAsync();
AgentResponse r2 = await agent.RunAsync(
    "I'm going to a client workshop in Chicago for 2 nights, flying from Boston. Give a short draft travel request and what approvals I need.",
    session);
Console.WriteLine($"Agent: {r2.Text}\n");
