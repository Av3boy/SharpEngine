using SharpEngine.Core.Entities.Views;
using SharpEngine.Core.Interfaces;
using SharpEngine.Core.Scenes;
using SharpEngine.Core.Windowing;
using SharpEngine.Core.UI.Entities;
using SharpEngine.Core.Renderers;
using SharpEngine.Telemetry;

using Microsoft.Extensions.Logging;
using Silk.NET.OpenGL;

namespace SharpEngine.Core.UI.Renderers;

/// <summary>
///     Represents a renderer dedicated to drawing UI elements to the screen.
/// </summary>
public class UIRenderer : RendererBase
{
    private Scene _scene;
    private readonly CameraView _camera;
    private readonly ILogger<UIRenderer> _logger;

    private GL _gl = null!;

    // Caching to avoid expensive per-frame scene traversals
    private List<UIElement> _cachedUIElements = [];
    private readonly HashSet<UIElement> _initializedElements = [];
    private volatile bool _needsRefresh = false;
    private int _frameCounter = 0;
    private const int RefreshIntervalFrames = 30; // refresh cache every N frames

    /// <inheritdoc />
    public override RenderFlags RenderFlag => RenderFlags.UIRenderer;

    /// <summary>
    ///     Initializes a new instance of <see cref="UIRenderer"/>.
    /// </summary>
    public UIRenderer(CameraView camera, ISettings settings, Scene scene)
        : this(camera, settings, scene, LoggingExtensions.CreateLogger<UIRenderer>()) { }

    // Handler reference for subscribing/unsubscribing to scene events
    private Action? _sceneChangedHandler;

    /// <summary>
    ///     Initializes a new instance of <see cref="UIRenderer"/>.
    /// </summary>
    public UIRenderer(CameraView camera, ISettings settings, Scene scene, ILogger<UIRenderer> logger) : base(settings)
    {
        _scene = scene;
        _camera = camera;
        _logger = logger;
    }

    /// <inheritdoc />
    public override void SetScene(Scene scene)
    {
        if (scene == _scene)
            return;

        // There is nothing to move before the window is attached.
        if (_sceneChangedHandler is not null)
        {
            _scene.SceneChanged -= _sceneChangedHandler;
            scene.SceneChanged += _sceneChangedHandler;
        }

        _scene = scene;
        _needsRefresh = true;
    }

    /// <inheritdoc />
    protected override void OnWindowAttached(Window window)
    {
        _gl = window.GetGL();

        // Prime cache immediately so first frames don't pay traversal cost
        RefreshUICache();
        _logger.LogTrace("UIRenderer.OnWindowAttached: cache primed, cachedCount={Count}", _cachedUIElements.Count);

        // Initialize cached elements
        foreach (var node in _cachedUIElements)
        {
            try
            {
                node.OnInitialized(_gl);
                if (!_initializedElements.Add(node))
                {
                    _logger.LogWarning("UI element was already initialized: {Element}", node);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing UI element: {Message}", ex.Message);
            }
        }

        // Subscribe to scene changes to refresh cache on demand. Only mark that a refresh is needed to avoid doing
        // heavy traversals for every scene mutation; the renderer will perform a single refresh per frame when needed.
        _sceneChangedHandler = () => _needsRefresh = true;
        _scene.SceneChanged += _sceneChangedHandler;
    }

    private void RefreshUICache()
    {
        // Discover UI elements from the scene graph root so examples that attach layouts under Root are found.
        var newList = _scene.Root.GetObjectsOfType<UIElement>().ToList();

        // Determine which elements are newly added and which were removed
        var newSet = new HashSet<UIElement>(newList);
        var added = newList.Where(e => !_initializedElements.Contains(e)).ToList();
        var removed = _initializedElements.Where(e => !newSet.Contains(e)).ToList();

        // Update internal caches
        _cachedUIElements = newList;

        // Initialize newly added elements
        foreach (var node in added)
        {
            try
            {
                node.OnInitialized(_gl);

                if (!_initializedElements.Add(node))
                    _logger.LogWarning("UI element was already initialized: {Element}", node);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing newly added UI element: {Message}", ex.Message);
            }
        }

        // Remove references to removed elements
        foreach (var node in removed)
        {
            if (!_initializedElements.Remove(node))
                _logger.LogWarning("UI element was not initialized: {Element}", node);
        }

        try
        {
            _logger.LogTrace("RefreshUICache: found {Count} UI elements, root children={RootChildren}", _cachedUIElements.Count, _scene.Root.Children.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing UI cache: {Message}", ex.Message);
        }
    }

    /// <inheritdoc />
    public override async Task Render()
    {
        try
        {
            // If scene changed since last frame, refresh cache once per frame to coalesce bursty updates.
            if (_needsRefresh)
            {
                _needsRefresh = false;
                RefreshUICache();
            }

            // Use the cached UI elements. Cache is maintained in OnWindowAttached and via the Scene.SceneChanged event.
            _gl.Enable(EnableCap.DepthTest);
            _gl.DepthFunc(DepthFunction.Less);

            // Disable face culling to render both sides of the quad
            _gl.Disable(EnableCap.CullFace);

            _frameCounter++;
            var swTotal = System.Diagnostics.Stopwatch.StartNew();
            var swRender = System.Diagnostics.Stopwatch.StartNew();

            // Render each UI element sequentially on the GL thread. Avoid per-element Task allocations for performance.
            foreach (var elem in _cachedUIElements)
            {
                await elem.Render(_camera, Window);
            }

            swRender.Stop();
            swTotal.Stop();

            // Log sampling: every RefreshIntervalFrames frames log timings to help profiling
            if (_frameCounter % RefreshIntervalFrames == 0)
                _logger.LogTrace("UI render: total={TotalMs}ms, draw={DrawMs}ms, elements={Count}", swTotal.Elapsed.TotalMilliseconds, swRender.Elapsed.TotalMilliseconds, _cachedUIElements.Count);

            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Message}", ex.Message);
            throw;
        }
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        try
        {
            if (disposing)
            {
                if (_sceneChangedHandler != null)
                    _scene.SceneChanged -= _sceneChangedHandler;
            }

            base.Dispose(disposing);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while disposing UI Renderer: {Message}", ex.Message);
        }
    }
}
