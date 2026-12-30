using System;
using System.Threading;
using System.Threading.Tasks;

namespace SharpEngine.Core.Timing;

/// <summary>
///     Runs recurring background work, usually for an <see cref="Handlers.EngineHandler"/>.
/// </summary>
/// <example>
///     A handler that does something every minute until the engine stops:
///     <code>
///     protected override Task ExecuteAsync(CancellationToken token)
///         => _timerService.RunPeriodicallyAsync(TimeSpan.FromMinutes(1), DoWorkAsync, token);
///     </code>
///     Use <see cref="Task.WhenAll(Task[])"/> to run several timers in the same handler.
/// </example>
public interface ITimerService
{
    /// <summary>
    ///     Runs the given <paramref name="callback"/> once per <paramref name="interval"/> until cancelled.
    /// </summary>
    /// <remarks>
    ///     <list type="bullet">
    ///         <item>The first run happens after one full interval.</item>
    ///         <item>Runs never overlap. Ticks missed during a long run are combined into one.</item>
    ///         <item>An exception thrown by the callback is logged and doesn't stop the timer.</item>
    ///         <item>The callback isn't executed on the render thread, so it must not use OpenGL or modify the scene.</item>
    ///     </list>
    /// </remarks>
    /// <param name="interval">The time between the runs.</param>
    /// <param name="callback">The work to execute. The token it is given is <paramref name="cancellationToken"/>.</param>
    /// <param name="cancellationToken">Stops the timer.</param>
    /// <returns>A <see cref="Task"/> that runs until it is cancelled.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the interval is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the timer is cancelled.</exception>
    Task RunPeriodicallyAsync(TimeSpan interval, Func<CancellationToken, Task> callback, CancellationToken cancellationToken);
}
