# 10. Group chat with tool approval

**Showcase:** A **multi-agent group chat** (QA engineer + DevOps engineer) coordinating a deployment. One tool, DeployToProduction, is marked as requiring human approval. You see the workflow start and the agents interact; full streaming and approval UI are in the linked sample.

- **src**: `GroupChatBuilder` with custom manager, `ApprovalRequiredAIFunction` for DeployToProduction; `InProcessExecution.RunAsync` runs the workflow.
- **tests**: Empty.

Requires **Azure OpenAI** (`AZURE_OPENAI_ENDPOINT`, `AZURE_OPENAI_DEPLOYMENT_NAME`).
