// Workflow: number guessing game with human-in-the-loop (RequestPort).
// More complex scenario: RequestPort -> Validator (range check) -> Judge -> RequestPort (or output).

using Microsoft.Agents.AI.Workflows;

namespace HumanInTheLoop;

internal static class WorkflowFactory
{
    internal static Workflow BuildWorkflow()
    {
        RequestPort<NumberSignal, int> numberRequestPort = RequestPort.Create<NumberSignal, int>("GuessNumber");
        ValidatorExecutor validatorExecutor = new(min: 1, max: 100);
        JudgeExecutor judgeExecutor = new(42);

        return new WorkflowBuilder(numberRequestPort)
            .AddEdge(numberRequestPort, validatorExecutor)
            .AddEdge(validatorExecutor, judgeExecutor)
            .AddEdge(judgeExecutor, numberRequestPort)
            .WithOutputFrom(judgeExecutor)
            .Build();
    }
}

internal enum NumberSignal { Init, Above, Below, InvalidRange }

internal readonly record struct ValidatedGuess(int Value, bool IsValid);

/// <summary>Validates guess is within range; sends ValidatedGuess to Judge (invalid sends IsValid=false so Judge can prompt again).</summary>
internal sealed class ValidatorExecutor(int min, int max) : Executor<int>("Validator")
{
    protected override RouteBuilder ConfigureRoutes(RouteBuilder routeBuilder) => routeBuilder;

    public override async ValueTask HandleAsync(int message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        bool valid = message >= min && message <= max;
        await context.SendMessageAsync(new ValidatedGuess(message, valid), cancellationToken: cancellationToken);
    }
}

internal sealed class JudgeExecutor(int targetNumber) : Executor<ValidatedGuess>("Judge")
{
    private int _tries;

    protected override RouteBuilder ConfigureRoutes(RouteBuilder routeBuilder) => routeBuilder;

    public override async ValueTask HandleAsync(ValidatedGuess message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        if (!message.IsValid)
        {
            await context.SendMessageAsync(NumberSignal.InvalidRange, cancellationToken: cancellationToken);
            return;
        }

        _tries++;
        int value = message.Value;

        if (value == targetNumber)
            await context.YieldOutputAsync($"{targetNumber} found in {_tries} tries!", cancellationToken);
        else if (value < targetNumber)
            await context.SendMessageAsync(NumberSignal.Below, cancellationToken: cancellationToken);
        else
            await context.SendMessageAsync(NumberSignal.Above, cancellationToken: cancellationToken);
    }
}
