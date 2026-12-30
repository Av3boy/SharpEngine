using FluentAssertions;

using Microsoft.Extensions.Logging.Abstractions;

using SharpEngine.Core.Timing;

using Xunit;

namespace SharpEngine.Core.Tests.Timing;

public sealed class TimerServiceTests
{
    private static readonly TimeSpan _interval = TimeSpan.FromMilliseconds(5);

    private readonly TimerService _timerService = new(NullLogger<TimerService>.Instance);

    [Fact]
    public async Task RunPeriodicallyAsync_RunsUntilCancelled()
    {
        using var cancellation = new CancellationTokenSource();
        var runs = 0;

        var run = () => _timerService.RunPeriodicallyAsync(_interval, _ =>
        {
            if (++runs == 3)
                cancellation.Cancel();

            return Task.CompletedTask;
        }, cancellation.Token).WaitAsync(TimeSpan.FromSeconds(10));

        await run.Should().ThrowAsync<OperationCanceledException>();
        runs.Should().Be(3);
    }

    [Fact]
    public async Task RunPeriodicallyAsync_ContinuesAfterCallbackThrows()
    {
        using var cancellation = new CancellationTokenSource();
        var runs = 0;

        var run = () => _timerService.RunPeriodicallyAsync(_interval, _ =>
        {
            if (++runs == 2)
                cancellation.Cancel();

            throw new InvalidOperationException();
        }, cancellation.Token).WaitAsync(TimeSpan.FromSeconds(10));

        // The last failure happens after the cancellation, so either exception may end the timer.
        await run.Should().ThrowAsync<Exception>();
        runs.Should().Be(2);
    }

    [Fact]
    public async Task RunPeriodicallyAsync_DoesNotOverlapRuns()
    {
        using var cancellation = new CancellationTokenSource();
        int runs = 0, active = 0, maxActive = 0;

        var run = () => _timerService.RunPeriodicallyAsync(_interval, async _ =>
        {
            maxActive = System.Math.Max(maxActive, Interlocked.Increment(ref active));
            await Task.Delay(_interval * 5);
            Interlocked.Decrement(ref active);

            if (++runs == 3)
                cancellation.Cancel();
        }, cancellation.Token).WaitAsync(TimeSpan.FromSeconds(10));

        await run.Should().ThrowAsync<OperationCanceledException>();
        maxActive.Should().Be(1);
    }

    [Fact]
    public async Task RunPeriodicallyAsync_WithInvalidInterval_Throws()
    {
        var run = () => _timerService.RunPeriodicallyAsync(TimeSpan.Zero, _ => Task.CompletedTask, CancellationToken.None);

        await run.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }
}
