# 4. MCP (Model Context Protocol)

**Showcase:** The agent uses a **hosted MCP server** (Microsoft Learn) as a tool. Ask "What is the Model Context Protocol (MCP)?" and the model calls the remote search tool to answer.

- **src**: Console app — `HostedMcpServerTool`, `GetResponsesClient`, `AsAIAgent` with `tools`.
- **tests**: Empty; add tests as needed.

Requires `OPENAI_API_KEY`. Uses Microsoft Learn MCP endpoint.
