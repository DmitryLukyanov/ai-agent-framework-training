# 9. Human-in-the-loop workflow

**Showcase:** A workflow that **requests input from the user** (RequestPort) and continues when the user responds. More complex pipeline: **RequestPort → Validator → Judge → RequestPort** (or output). Validator enforces guess range (1–100); invalid input sends `InvalidRange` back so the human can re-enter.

- **src**: `WorkflowFactory` builds a workflow with three nodes: `RequestPort<NumberSignal, int>`, `ValidatorExecutor` (range check), `JudgeExecutor` (target 42). Edges: RequestPort → Validator → Judge → RequestPort; output from Judge on win. `InProcessExecution.RunAsync` runs it once. Full interactive loop (RunStreamingAsync, RequestInfoEvent, SendResponseAsync) is in the linked sample.
- **tests**: Empty.

No API key required (pure workflow).
