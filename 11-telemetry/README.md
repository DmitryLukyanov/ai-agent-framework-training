# 11. Agent telemetry (framework built-in)

**Showcase:** Use the **Agent Framework's built-in OpenTelemetry** support: `.AsBuilder().UseOpenTelemetry().Build()`. The framework instruments the agent pipeline and emits traces (and optionally metrics/logs) following [OpenTelemetry GenAI semantic conventions](https://opentelemetry.io/docs/specs/semconv/gen-ai/).

- **src**: Console app — create agent as usual, then `agent.AsBuilder().UseOpenTelemetry(sourceName: "AgentTelemetryDemo").Build()`. Configure the OpenTelemetry SDK to listen to the framework's activity sources and export to the console. One `RunAsync` so you see the framework-generated spans.
- **tests**: Empty; add tests as needed.

**What you'll see:** The agent answers a simple question; the console shows traces (spans) emitted by the framework for the agent run (e.g. usage, timing, request/response attributes as per GenAI conventions).


Requires `OPENAI_API_KEY` (and optionally `OPENAI_CHAT_MODEL_NAME`). For full setup with Aspire Dashboard or Azure Monitor, see [Agent observability](https://learn.microsoft.com/en-us/agent-framework/user-guide/agents/agent-observability).