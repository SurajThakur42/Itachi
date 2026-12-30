namespace Itachi.Core.Planning;

public enum ExecutionActionStatus { Pending, Running, Completed, Failed, Skipped, Cancelled }

public sealed record ActionExecutionResult(bool Success, bool Verified = true, string? Message = null);

public sealed class OrchestratedAction(
    string id,
    string name,
    Func<CancellationToken, Task<ActionExecutionResult>> execute,
    IReadOnlyCollection<string>? dependencies = null,
    TimeSpan? timeout = null,
    int retries = 0)
{
    public string Id { get; } = id;
    public string Name { get; } = name;
    public Func<CancellationToken, Task<ActionExecutionResult>> Execute { get; } = execute;
    public IReadOnlyCollection<string> Dependencies { get; } = dependencies ?? [];
    public TimeSpan Timeout { get; } = timeout ?? TimeSpan.FromMinutes(2);
    public int Retries { get; } = Math.Max(0, retries);
    public ExecutionActionStatus Status { get; set; } = ExecutionActionStatus.Pending;
    public string? ResultMessage { get; set; }
    public int Attempts { get; set; }
}

public sealed class TaskExecutionContext
{
    public string? OriginalInstruction { get; init; }
    public string? CurrentApplication { get; set; }
    public readonly Dictionary<string, ActionExecutionResult> Results = new(StringComparer.OrdinalIgnoreCase);
    public readonly Dictionary<string, object?> Values = new(StringComparer.OrdinalIgnoreCase);
}

public sealed record TaskExecutionReport(
    IReadOnlyDictionary<string, ExecutionActionStatus> Statuses,
    IReadOnlyDictionary<string, string?> Messages,
    int Completed,
    int Failed,
    int Skipped,
    int Cancelled);

public sealed class TaskOrchestrator
{
    public async Task<TaskExecutionReport> ExecuteAsync(
        IReadOnlyList<OrchestratedAction> actions,
        TaskExecutionContext? context = null,
        CancellationToken cancellationToken = default,
        TimeSpan? taskTimeout = null)
    {
        context ??= new TaskExecutionContext();
        using var taskCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (taskTimeout is { } timeout)
            taskCts.CancelAfter(timeout);

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var action in actions)
        {
            if (!seen.Add(action.Id))
                throw new ArgumentException($"Duplicate action id '{action.Id}'.", nameof(actions));
        }

        foreach (var action in actions)
        {
            if (taskCts.IsCancellationRequested)
            {
                if (action.Status is ExecutionActionStatus.Pending)
                    action.Status = ExecutionActionStatus.Cancelled;
                continue;
            }

            if (action.Dependencies.Any(id => actions.FirstOrDefault(a => string.Equals(a.Id, id, StringComparison.OrdinalIgnoreCase))?.Status != ExecutionActionStatus.Completed))
            {
                action.Status = ExecutionActionStatus.Skipped;
                action.ResultMessage = "A prerequisite failed, was skipped, or could not be completed.";
                continue;
            }

            action.Status = ExecutionActionStatus.Running;
            ActionExecutionResult? result = null;
            var attemptsAllowed = action.Retries + 1;
            for (var attempt = 1; attempt <= attemptsAllowed; attempt++)
            {
                action.Attempts = attempt;
                using var actionCts = CancellationTokenSource.CreateLinkedTokenSource(taskCts.Token);
                actionCts.CancelAfter(action.Timeout);
                try
                {
                    result = await action.Execute(actionCts.Token);
                    if (result is { Success: true, Verified: true })
                        break;
                    if (attempt < attemptsAllowed)
                        continue;
                }
                catch (OperationCanceledException) when (taskCts.IsCancellationRequested)
                {
                    action.Status = ExecutionActionStatus.Cancelled;
                    action.ResultMessage = "Execution was cancelled.";
                    break;
                }
                catch (OperationCanceledException)
                {
                    result = new(false, false, "Action timed out.");
                }
                catch (Exception e)
                {
                    result = new(false, false, e.Message);
                }
            }

            if (action.Status == ExecutionActionStatus.Cancelled)
                continue;

            if (result is { Success: true, Verified: true })
            {
                action.Status = ExecutionActionStatus.Completed;
                action.ResultMessage = result.Message;
                context.Results[action.Id] = result;
            }
            else
            {
                action.Status = ExecutionActionStatus.Failed;
                action.ResultMessage = result?.Verified == false && result.Success
                    ? "Action finished but its result could not be verified."
                    : result?.Message ?? "Action failed.";
            }
        }

        var statuses = actions.ToDictionary(a => a.Id, a => a.Status, StringComparer.OrdinalIgnoreCase);
        var messages = actions.ToDictionary(a => a.Id, a => a.ResultMessage, StringComparer.OrdinalIgnoreCase);
        return new TaskExecutionReport(statuses, messages,
            actions.Count(a => a.Status == ExecutionActionStatus.Completed),
            actions.Count(a => a.Status == ExecutionActionStatus.Failed),
            actions.Count(a => a.Status == ExecutionActionStatus.Skipped),
            actions.Count(a => a.Status == ExecutionActionStatus.Cancelled));
    }
}
