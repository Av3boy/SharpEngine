using Microsoft.Extensions.Logging;

using SharpEngine.Telemetry;

using System;
using System.Threading;
using System.Threading.Tasks;

namespace SharpEngine.Core.Handlers;

/// <summary>
///     Base class for long-running engine handlers that run asynchronously.
/// </summary>
/// <remarks>
///     Implementations should override <see cref="ExecuteAsync"/> to perform the handler's work. 
///     The handler can be started with <see cref="Start"/> and stopped with <see cref="StopAsync"/>. 
///     
///     Consumers can await <see cref="WaitForCompletionAsync"/> to observe when the handler has finished executing.
/// </remarks>
public abstract class EngineHandler : IAsyncDisposable
{
    /// <summary>
    ///     Provides a shared cancellation signal for engine operations.
    /// </summary>
    protected CancellationTokenSource? _cancellationTokenSource;
    private readonly TaskCompletionSource _completionSource = new();
    
    private DateTime _startTime;
    private Task? _runner;

    /// <summary>
    ///     Logger for recording diagnostic and operational messages for the handler.
    /// </summary>
    /// <remarks>
    ///     Provides structured, category-specific logging for EngineHandler and its derived classes.
    /// </remarks>
    protected readonly ILogger<EngineHandler> Logger;

    /// <summary>
    ///     Initializes a new instance of <see cref="EngineHandler"/>.
    /// </summary>
    /// <param name="logger">A logger for logging handler events.</param>
    protected EngineHandler(ILogger<EngineHandler>? logger = null)
    {
        Logger = logger ?? LoggingExtensions.CreateLogger<EngineHandler>();
    }

    /// <summary>Gets the current lifecycle state of the handler.</summary>
    public EngineHandlerState State { get; private set; } = EngineHandlerState.NotStarted;

    /// <summary>Gets the total execution duration of the handler once it has stopped or faulted.</summary>
    public TimeSpan ExecutionDuration => State is EngineHandlerState.Stopped or EngineHandlerState.Faulted ?
        DateTime.UtcNow - _startTime : 
        TimeSpan.Zero;

    /// <summary>
    ///     Starts the handler and begins executing <see cref="ExecuteAsync"/> on a background task.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the handler has already been started.</exception>
    public void Start(CancellationTokenSource cancellationTokenSource)
    {
        if (State != EngineHandlerState.NotStarted)
            throw new InvalidOperationException("Handler already started.");

        _startTime = DateTime.UtcNow;
        _cancellationTokenSource = cancellationTokenSource;
        _runner = Task.Run(async () => await RunInternalAsync());
    }

    /// <summary>
    ///     Requests cancellation and waits for the handler to stop.
    /// </summary>
    /// <remarks>
    ///     If the handler has not been started or is already stopped, this method returns immediately.
    /// </remarks>
    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (_cancellationTokenSource == null || _runner == null || State == EngineHandlerState.Stopped)
        {
            Logger.LogDebug("[EngineHandler] '{Name}' is not running.", GetType().Name);
            return;
        }

        await _cancellationTokenSource.CancelAsync();

        try
        {
            await _runner.WaitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            Logger.LogDebug("[EngineHandler] '{Name}' was canceled.", GetType().Name);
        }

        await OnStopAsync();
        State = EngineHandlerState.Stopped;

        Logger.LogDebug("[EngineHandler] '{Name}' stopped.", GetType().Name);
    }

    /// <summary>
    ///     Asynchronously waits for the handler to complete execution, either by stopping normally, being cancelled, or faulting.
    /// </summary>
    /// <returns>A <see cref="Task"/> that completes when the handler has finished.</returns>
    public async Task WaitForCompletionAsync() => await _completionSource.Task;

    /// <summary>
    ///     Executes the handler's work. 
    /// </summary>
    /// <remarks>
    ///     Implementations should honor the provided <paramref name="token"/> and return promptly when it signals cancellation.
    /// </remarks>
    /// <param name="token">The cancellation token that is signaled when the handler should stop.</param>
    protected abstract Task ExecuteAsync(CancellationToken token);

    /// <summary>
    ///     Optional override called before the execution of the handler.
    /// </summary>
    protected virtual Task OnInitializedAsync() => Task.CompletedTask;

    /// <summary>
    ///     Optional override called after the handler has stopped or been cancelled.
    /// </summary>
    protected virtual Task OnStopAsync() => Task.CompletedTask;

    private async Task RunInternalAsync()
    {
        if (_cancellationTokenSource == null)
        {
            Logger.LogError("[EngineHandler] '{Name}' cannot run because the cancellation token source is null.", GetType().Name);
            Logger.LogDebug("[EngineHandler] Ensure that the 'Start' method is called with a valid CancellationTokenSource before running the handler.");

            State = EngineHandlerState.Faulted;
            
            return;
        }

        try
        {
            State = EngineHandlerState.Running;

            await OnInitializedAsync();
            await ExecuteAsync(_cancellationTokenSource.Token);

            State = EngineHandlerState.Stopped;
        }
        catch (OperationCanceledException ex)
        {
            State = EngineHandlerState.Stopped;
            Logger.LogDebug(ex, "[EngineHandler] '{Name}' was canceled.", GetType().Name);
        }
        catch (Exception ex)
        {
            State = EngineHandlerState.Faulted;
            Logger.LogError(ex, "[EngineHandler] Unhandled exception in '{Name}': {Exception}", GetType().Name, ex.Message);
        }
        finally
        {
            if (!_completionSource.TrySetResult())
            {
                Logger.LogTrace("[EngineHandler] Completion source for '{Name}' was already set.", GetType().Name);
            }
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Disposes internal resources used by the handler. 
    ///     Implementations that require asynchronous disposal should override this method.
    /// </remarks>
    public virtual ValueTask DisposeAsync()
    {
        _cancellationTokenSource?.Dispose();
        GC.SuppressFinalize(this);

        return ValueTask.CompletedTask;
    }
}
