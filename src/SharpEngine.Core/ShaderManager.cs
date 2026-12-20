using SharpEngine.Core.Handlers;
using SharpEngine.Core.Shaders;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

namespace SharpEngine.Core;

/// <summary>
///     Manages the shaders used by the engine.
/// </summary>
public class ShaderManager : EngineHandler
{
    private List<Shader> _shaders = [];

    /// <summary>
    ///     Initializes a new instance of the <see cref="ShaderManager"/> service.
    /// </summary>
    /// <param name="logger"></param>
    public ShaderManager(ILogger<ShaderManager> logger) : base(logger)
    {
    }

    /// <summary>
    ///     Uses all available shaders, loading them from the shader service when needed.
    /// </summary>
    public virtual void UseShaders()
    {
        if (ShaderService.Instance.HasShadersToLoad)
            _shaders = ShaderService.Instance.GetAll();

        _shaders.ForEach(shader => shader.Use());
    }

    /// <inheritdoc />
    protected override Task ExecuteAsync(CancellationToken token) => Task.CompletedTask;
}
