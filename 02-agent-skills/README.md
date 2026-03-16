# 2. Agent Skills

**Showcase:** A **travel-booking** skill (SKILL.md + references + assets) and an agent that uses that policy. Run two examples: travel-policy Q&A and a draft travel request.

This topic ships the skill folder and runnable examples; the agent uses the skill content via instructions.

## What are Agent Skills?

Agent Skills are modular packages that extend an agent’s capabilities. They follow the [Agent Skills specification](https://agentskills.io/) and a **progressive disclosure** pattern:

1. **Advertise** — Skills are advertised with name + description (~100 tokens per skill).
2. **Load** — Full instructions are loaded on demand via the `load_skill` tool.
3. **Resources** — References and assets are read via the `read_skill_resource` tool.

## Skills in this topic

### travel-booking

Business travel booking policy: channels, advance booking, approval limits, preferred vendors.

- `references/TRAVEL_FAQ.md` — Travel policy Q&A (flights, hotels, rental, approval, changes).
- `assets/travel-request-template.md` — Travel request form template.

## Project structure

```
02-agent-skills/
├── src/
│   ├── Program.cs
│   └── AgentSkills.csproj
├── tests/
└── skills/
    └── travel-booking/
        ├── SKILL.md
        ├── references/
        │   └── TRAVEL_FAQ.md
        └── assets/
            └── travel-request-template.md
```

## Run

### Prerequisites

- .NET 8 SDK
- **OpenAI API key** (this project uses the same setup as topic 1 for portability).

### Setup

1. Set environment variables:

   ```bash
   set OPENAI_API_KEY=your-key
   set OPENAI_CHAT_MODEL_NAME=gpt-4o-mini
   ```

2. Run:

   ```bash
   cd 02-agent-skills/src
   dotnet run
   ```

### What the sample does

1. **Travel policy** — Asks about booking a $1,200 flight to London: approval needed? Premium economy allowed? The agent uses the travel-booking skill and FAQ.
2. **Draft travel request** — Asks for a draft travel request for a 2-night Chicago trip; the agent uses the template and states required approvals.

## Full sample (FileAgentSkillsProvider)

This repo uses the same Responses API agent pattern as topic 6 so the solution builds with the current preview packages. You can add more skills under `skills/` using the same layout (SKILL.md, references/, assets/).

## Learn more

- [Agent Skills specification](https://agentskills.io/)
- [Microsoft Agent Framework](https://github.com/microsoft/agent-framework) (Python & .NET)
