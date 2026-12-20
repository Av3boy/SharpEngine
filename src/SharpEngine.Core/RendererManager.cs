using SharpEngine.Core.Entities.Views;
using SharpEngine.Core.Handlers;
using SharpEngine.Core.Interfaces;
using SharpEngine.Core.Renderers;
using SharpEngine.Core.Scenes;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SharpEngine.Core;

/// <summary>
///     Manages, creates, and executes registered renderers for the engine.
/// </summary>
public class RendererManager : EngineHandler
{
    private readonly RendererBase[] _registeredRenderers;

    private readonly ISettings _settings;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RendererManager"/>.
    /// </summary>
    /// <param name="settings">The settings to use for the renderer manager.</param>
    /// <param name="renderers">An optional collection of renderers to register.</param>
    public RendererManager(ISettings settings, IEnumerable<RendererBase>? renderers = null) : base(null)
    {
        _settings = settings;
        _registeredRenderers = renderers?.ToArray() ?? [];
    }

    /// <summary>
    ///     Executes all the renderers.
    /// </summary>
    public void Run()
    {
        // TODO: This is copilot slop, needs to be revised.
        // We need to store the active renderes in a field so that we don't need to keep the non active ones around. This is a waste of memory and resources.
        // Also the Render calls should be properly parallelized and not run in a blocking manner. We should be able to run them in parallel and wait for all of them to finish before returning.
        // This means that the CreateRenderers call most likely also needs to be revised.

        var activeRenderers = _registeredRenderers.Where(renderer => _settings.RendererFlags.HasFlag(renderer.RenderFlag))
            .OrderBy(renderer => renderer.RenderFlag)
            .ToList();

        foreach (var renderer in activeRenderers)
            renderer.Render().GetAwaiter().GetResult();
    }
    
    /// <summary>
    ///     Creates renderers for the specified camera and scene.
    /// </summary>
    /// <param name="camera">The camera view to use for the renderers.</param>
    /// <param name="scene">The scene to render.</param>
    /// <returns>An array of created renderers.</returns>
    public RendererBase[] CreateRenderers(CameraView camera, Scene scene)
    {
        // Return the renderers that have been registered
        if (_registeredRenderers.Length > 0)
            return _registeredRenderers;

        // When no renderers have been registered, fall back to use all that are discoverable.
        var rendererTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsSubclassOf(typeof(RendererBase)) && !type.IsAbstract);

        return [.. rendererTypes
            .Select(type =>
            {
                var requiredArguments = new object[] { camera, _settings, scene };
                return (RendererBase)Activator.CreateInstance(type, requiredArguments)!;
            })];
    }

    /// <inheritdoc />
    protected override Task ExecuteAsync(CancellationToken token) => Task.CompletedTask;
}
