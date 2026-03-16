// Scenario: Human-in-the-loop workflow (RequestPort + multiple executors).
//
// More complex flow: RequestPort(guess) -> Validator(1-100) -> Judge(compare to target) -> RequestPort or Output.
// - Validator rejects out-of-range guesses and sends InvalidRange back to the port so the human can re-enter.
// - Judge sends Above/Below or yields the win message.
// Full interactive loop (RunStreamingAsync, RequestInfoEvent, SendResponseAsync) requires a matching
// Microsoft.Agents.AI.Workflows package; this sample builds the workflow and runs once.

using HumanInTheLoop;
using Microsoft.Agents.AI.Workflows;

var workflow = WorkflowFactory.BuildWorkflow();

Console.WriteLine("Human-in-the-loop workflow (number guessing, 1–100 range).");
Console.WriteLine("Flow: RequestPort -> Validator -> Judge -> RequestPort (or output).");
Console.WriteLine("Workflow built. For full RunStreamingAsync + RequestInfoEvent handling, use the agent-framework sample:");

await using Run run = await InProcessExecution.RunAsync(workflow, NumberSignal.Init);
