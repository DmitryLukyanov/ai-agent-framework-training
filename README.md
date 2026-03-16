# AI Agentic Training — C# / .NET

Training materials for building AI agents with the [Microsoft Agent Framework](https://github.com/microsoft/agent-framework) and .NET.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- OpenAI API key (set `OPENAI_API_KEY`) or Azure OpenAI (set `AZURE_OPENAI_ENDPOINT` and use Azure auth)
- For **RAG (Chroma)**: [Chroma](https://www.trychroma.com/) running locally (e.g. Docker: `docker run -p 8000:8000 chromadb/chroma`)

## Student plan (order of topics)

Each row is a **showcase scenario**: run the app and see the topic in action.

| # | Topic | Folder | What you'll see (showcase) |
|---|--------|--------|----------------------------|
| 1 | **General GPT calls** | [01-general-gpt-calls](./01-general-gpt-calls/) | Create an agent, multi-turn chat with session; save/restore session to `session.json`. |
| 2 | **Agent Skills** | [02-agent-skills](./02-agent-skills/) | Skill folder (SKILL.md, references, assets); agent answers travel-policy and draft-request questions using that content. |
| 3 | **Functions** | [03-functions](./03-functions/) | Register a C# method as a tool; ask "What's the weather in Berlin?" and see the model call your method. |
| 4 | **MCP** | [04-mcp](./04-mcp/) | Agent uses a hosted MCP server (Microsoft Learn search) as a tool to answer "What is MCP?". |
| 5 | **RAG with Chroma** | [05-rag-chroma](./05-rag-chroma/) | Add docs to Chroma, embed and query; agent answers "What is the return policy?" from retrieved context. |
| 6 | **Responses API** | [06-responses-api](./06-responses-api/) | Agent with a tool and a **tool-call filter** that logs every tool invocation before it runs. |
| 7 | **Host your agent** | [08-host-agent](./08-host-agent/) | Host the agent as an HTTP API with Azure Functions; `POST /api/agents/HostedAgent/run` to chat. |
| 8 | **Human-in-the-loop** | [09-human-in-the-loop](./09-human-in-the-loop/) | Workflow that can request user input (RequestPort); run the number-guessing workflow structure. |
| 9 | **Group chat + tool approval** | [10-group-chat-tool-approval](./10-group-chat-tool-approval/) | QA + DevOps agents; one tool (DeployToProduction) requires approval; group chat coordinates deployment. |
| 10 | **Agent telemetry** | [11-telemetry](./11-telemetry/) | Use the framework's built-in **.UseOpenTelemetry()** on the agent pipeline; see traces in the console (OpenTelemetry GenAI conventions). |
| 11 | **Durable conditionals** | [12-durable-conditionals](./12-durable-conditionals/) | Durable Task orchestrator: spam-detection agent → if spam handle, else email-assistant agent drafts reply. |

## How to run a topic

```bash
cd 01-general-gpt-calls/src
dotnet run
```

Set `OPENAI_API_KEY` (or Azure env vars) before running.

**Note:** The solution does not include **08-host-agent** (Azure Functions) so that `dotnet build` succeeds; the code remains in [08-host-agent](./08-host-agent/) for reference. Build it separately if your Azure Functions / Hosting package versions are compatible.

## References

- [Microsoft Agent Framework](https://github.com/microsoft/agent-framework) (Python & .NET)
- [Agent Framework .NET samples](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples) — 01-get-started, 02-agents (incl. AgentOpenTelemetry, AgentSkills, MCP), 03-workflows, 04-hosting, 05-end-to-end
- [OpenAI: Migrate to the Responses API](https://developers.openai.com/api/docs/guides/migrate-to-responses/)
- [Chroma](https://www.trychroma.com/) — vector DB for RAG
