# 1. General GPT calls

**Showcase:** Create an agent, have a multi-turn chat, and persist the conversation with a session (save/restore to file).

- **src**: Console app — `OpenAIClient` → `GetChatClient(model)` → `AsAIAgent`. Uses a **session** for multi-turn chat; on startup restores from `session.json` if present; on exit serializes the session to `session.json`.
- **tests**: Empty; add tests as needed.

**What you'll see:** A chat loop. Type messages and get replies; type `exit` to quit. On the next run, the session is restored from file so the agent has context from the previous run.

Requires `OPENAI_API_KEY` (and optionally `OPENAI_CHAT_MODEL_NAME`, default `gpt-4o-mini`).
