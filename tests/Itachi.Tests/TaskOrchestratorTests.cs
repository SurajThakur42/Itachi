using Itachi.Core.Planning;

namespace Itachi.Tests;

public class TaskOrchestratorTests
{
    static OrchestratedAction Action(int i, Func<CancellationToken, Task<ActionExecutionResult>>? execute = null, IReadOnlyCollection<string>? dependencies = null) =>
        new($"a{i}", $"Action {i}", execute ?? (_ => Task.FromResult(new ActionExecutionResult(true))), dependencies);

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(10)]
    [InlineData(50)]
    [InlineData(100)]
    public async Task Executes_requested_action_counts(int count)
    {
        var ran = 0;
        var actions = Enumerable.Range(1, count).Select(i => Action(i, async _ => { ran++; await Task.Yield(); return new(true); })).ToList();
        var report = await new TaskOrchestrator().ExecuteAsync(actions);
        Assert.Equal(count, ran);
        Assert.Equal(count, report.Completed);
        Assert.All(report.Statuses.Values, status => Assert.Equal(ExecutionActionStatus.Completed, status));
    }

    [Fact]
    public async Task Failure_does_not_execute_dependent_action()
    {
        var actions = new[]
        {
            Action(1, _ => Task.FromResult(new ActionExecutionResult(false, false, "failed"))),
            Action(2, _ => Task.FromResult(new ActionExecutionResult(true)), ["a1"])
        };
        var report = await new TaskOrchestrator().ExecuteAsync(actions);
        Assert.Equal(ExecutionActionStatus.Failed, report.Statuses["a1"]);
        Assert.Equal(ExecutionActionStatus.Skipped, report.Statuses["a2"]);
    }

    [Fact]
    public async Task Independent_actions_continue_after_failure()
    {
        var actions = new[]
        {
            Action(1, _ => Task.FromResult(new ActionExecutionResult(false))),
            Action(2)
        };
        var report = await new TaskOrchestrator().ExecuteAsync(actions);
        Assert.Equal(ExecutionActionStatus.Failed, report.Statuses["a1"]);
        Assert.Equal(ExecutionActionStatus.Completed, report.Statuses["a2"]);
    }

    [Fact]
    public async Task Slow_action_times_out_and_is_not_completed()
    {
        var action = new OrchestratedAction("slow", "Slow", async c => { await Task.Delay(TimeSpan.FromSeconds(5), c); return new(true); }, timeout: TimeSpan.FromMilliseconds(20));
        var report = await new TaskOrchestrator().ExecuteAsync([action]);
        Assert.Equal(ExecutionActionStatus.Failed, report.Statuses["slow"]);
    }

    [Fact]
    public async Task Retries_slow_or_failed_action()
    {
        var calls = 0;
        var action = new OrchestratedAction("retry", "Retry", _ =>
        {
            calls++;
            return Task.FromResult(calls == 2 ? new ActionExecutionResult(true) : new ActionExecutionResult(false));
        }, retries: 1);
        var report = await new TaskOrchestrator().ExecuteAsync([action]);
        Assert.Equal(2, calls);
        Assert.Equal(ExecutionActionStatus.Completed, report.Statuses["retry"]);
    }

    [Fact]
    public async Task Unverified_action_is_not_reported_complete()
    {
        var action = Action(1, _ => Task.FromResult(new ActionExecutionResult(true, false)));
        var report = await new TaskOrchestrator().ExecuteAsync([action]);
        Assert.Equal(ExecutionActionStatus.Failed, report.Statuses["a1"]);
    }

    [Fact]
    public async Task Cancellation_marks_remaining_actions_cancelled()
    {
        using var cts = new CancellationTokenSource();
        var actions = new[]
        {
            Action(1, async c => { cts.Cancel(); await Task.CompletedTask; return new(true); }),
            Action(2)
        };
        var report = await new TaskOrchestrator().ExecuteAsync(actions, cancellationToken: cts.Token);
        Assert.Contains(report.Statuses["a1"], new[] { ExecutionActionStatus.Completed, ExecutionActionStatus.Cancelled });
        Assert.Equal(ExecutionActionStatus.Cancelled, report.Statuses["a2"]);
    }

    [Fact]
    public async Task Duplicate_ids_are_rejected()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => new TaskOrchestrator().ExecuteAsync([Action(1), Action(1)]));
    }

    [Fact]
    public async Task Large_plan_can_be_executed_across_chunks()
    {
        var ran = 0;
        var all = Enumerable.Range(1, 100).Select(i => Action(i, _ => { ran++; return Task.FromResult(new ActionExecutionResult(true)); })).ToList();
        var orchestrator = new TaskOrchestrator();
        for (var offset = 0; offset < all.Count; offset += 25)
            await orchestrator.ExecuteAsync(all.Skip(offset).Take(25).ToList());
        Assert.Equal(100, ran);
    }
}
