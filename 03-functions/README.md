# 3. Functions (tools)

**Showcase:** Register a C# method as a **tool**; the model decides when to call it and uses the result in its reply.

- **src**: Console app — `GetChatClient(model)` → `AsAIAgent` with `tools: [AIFunctionFactory.Create(GetWeather)]`. One question: "What's the weather in Berlin?" — the model calls your `GetWeather` method and responds with the result.
- **tests**: Empty; add tests as needed.

**What you'll see:** The agent uses the weather tool to answer the question; you see the final answer in the console.

Requires `OPENAI_API_KEY` (and optionally `OPENAI_CHAT_MODEL_NAME`, default `gpt-4o-mini`).
