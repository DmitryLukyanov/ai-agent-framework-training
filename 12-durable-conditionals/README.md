# 12. Durable agent orchestration with conditionals

**Showcase:** A **Durable Task** orchestrator that runs two AI agents with **conditional branching**: spam-detection agent analyzes the email; if spam → handle spam activity, else → email-assistant agent drafts a reply and send activity. Run the host and submit an email to see the branch in action.

- **src**: Orchestrator calls spam agent, then either `HandleSpamEmail` or email agent + `SendEmail`; activities are regular functions.
- **tests**: Empty.

Requires **Azure OpenAI** and a **Durable Task Scheduler** (`DURABLE_TASK_SCHEDULER_CONNECTION_STRING`, default `Endpoint=http://localhost:8080;TaskHub=default;Authentication=None`). 
