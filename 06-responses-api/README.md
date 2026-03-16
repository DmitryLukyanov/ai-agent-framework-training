# 6. OpenAI Responses API

**Showcase:** An agent with a **tool** (e.g. get current time) and a **tool-call filter**. When you ask for the time in Paris, the filter runs before the tool and logs the invocation (iteration, name, call id, arguments) and the result; then you see the agent's answer.

- **src**: Console app — `GetResponsesClient(model)` → `AsAIAgent` with a time tool, then `AsBuilder().Use(ToolCallFilter).Build()`. One `RunAsync` asks for the current time in Paris.
- **tests**: Empty; add tests as needed.

Requires `OPENAI_API_KEY` (and optionally `OPENAI_CHAT_MODEL_NAME`, default `gpt-4o-mini`). See [Migrate to the Responses API](https://developers.openai.com/api/docs/guides/migrate-to-responses/) and [Why we built the Responses API](https://developers.openai.com/blog/responses-api).
