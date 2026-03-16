// Topic 4: MCP (Model Context Protocol)
// Use a hosted MCP server as a tool so the model can call remote tools (e.g. search docs).

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY.");
string model = Environment.GetEnvironmentVariable("OPENAI_CHAT_MODEL_NAME") ?? "gpt-4o-mini";

// Hosted MCP tool: Microsoft Learn docs search (no approval required for simplicity)
var mcpTool = new HostedMcpServerTool(
    serverName: "microsoft_learn",
    serverAddress: "https://learn.microsoft.com/api/mcp")
{
    AllowedTools = ["microsoft_docs_search"],
    ApprovalMode = HostedMcpServerToolApprovalMode.NeverRequire
};

// Responses client supports MCP tools; create agent with the tool
AIAgent agent = new OpenAIClient(apiKey)
    .GetResponsesClient(model)
    .AsAIAgent(
        instructions: "You answer by searching Microsoft Learn only. Be brief.",
        name: "DocsAgent",
        tools: [mcpTool]);

var session = await agent.CreateSessionAsync();
var response = await agent.RunAsync("What is the Model Context Protocol (MCP)?", session);
Console.WriteLine(response.Text);
