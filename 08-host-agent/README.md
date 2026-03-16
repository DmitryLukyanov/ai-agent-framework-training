# 8. Host your agent (Azure Functions)

**Showcase:** The same kind of agent as in topic 1, but **hosted as an HTTP API** with Azure Functions. Run the function app, then `POST` to `/api/agents/HostedAgent/run` to chat with the agent over HTTP.

- **src**: Function app — agent registered with `ConfigureDurableAgents`; endpoints are generated for the agent.
- **tests**: Empty.

**Prerequisites**: Azure Functions Core Tools, Azure OpenAI (`AZURE_OPENAI_ENDPOINT`, `AZURE_OPENAI_DEPLOYMENT_NAME`). Use `az login` or appropriate Azure credential.

**Local settings**: Copy `src/local.settings.json.example` to `src/local.settings.json` and set your Azure OpenAI endpoint and deployment name (or set the same as environment variables).

**Run**: `func start` then `POST http://localhost:7071/api/agents/HostedAgent/run`

**Note:** This project is not included in the solution so `dotnet build` works without Azure Functions; build and run it separately.
