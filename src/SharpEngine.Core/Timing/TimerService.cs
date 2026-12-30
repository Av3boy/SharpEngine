using Microsoft.Extensions.Logging;

using SharpEngine.Telemetry;

using System;
using System.Threading;
using System.Threading.Tasks;

namespace SharpEngine.Core.Timing;

/// <inheritdoc cref="ITimerService" />
public sealed class TimerService : ITimerService
{
    private readonly ILogger<TimerService> _logger;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    ///     Initializes a new instance of <see cref="TimerService"/>.
    /// </summary>
    /// <param name="logger">Optional logger instance; if null a default logger will be created.</param>
    /// <param name="timeProvider">The clock used by the timers; if null the system clock is used.</param>
    public TimerService(ILogger<TimerService>? logger = null, TimeProvider? timeProvider = null)
    {
        _logger = logger ?? LoggingExtensions.CreateLogger<TimerService>();
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <inheritdoc />
    public async Task RunPeriodicallyAsync(TimeSpan interval, Func<CancellationToken, Task> callback, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero);
        ArgumentNullException.ThrowIfNull(callback);

        using var timer = new PeriodicTimer(interval, _timeProvider);
        while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
        {
            try
            {
                await callback(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Timer callback '{Callback}' failed. It will run again in {Interval}.", callback.Method.Name, interval);
            }
        }
    }
}
