using FluentAssertions;

using SharpEngine.Core.Abstractions;
using SharpEngine.Core.Entities.Views;
using SharpEngine.Core.Entities.Views.Settings;
using SharpEngine.Core.Scenes;
using SharpEngine.Core.Windowing;

using Xunit;

namespace SharpEngine.Core.Tests.Scenes;

public sealed class SceneManagerTests : IDisposable
{
    private readonly string _sceneFile = Path.GetTempFileName();
    private readonly Scene _first = new("first.sharpscene");
    private readonly Scene _second = new("second.sharpscene");

    public void Dispose() => File.Delete(_sceneFile);

    [Fact]
    public void Load_WhenNotShown_SwitchesImmediately()
    {
        var manager = new SceneManager(_first);

        manager.Load(_second);

        manager.ActiveScene.Should().BeSameAs(_second);
    }

    [Fact]
    public void Load_WhileShown_SwitchesToTheLastSceneOnTheNextFrame()
    {
        var manager = new SceneManager(_first) { IsShown = true };
        var loaded = new List<Scene>();
        manager.SceneLoaded += loaded.Add;

        manager.Load(new Scene("skipped.sharpscene"));
        manager.Load(_second);
        manager.ActiveScene.Should().BeSameAs(_first);

        manager.ApplyPendingScene();
        manager.ApplyPendingScene();

        manager.ActiveScene.Should().BeSameAs(_second);
        loaded.Should().Equal(_second);
    }

    [Fact]
    public void Load_RaisesTheEventsAroundTheSwitch()
    {
        var manager = new SceneManager(_first);
        var events = new List<(string Event, Scene Scene, Scene ActiveScene)>();
        manager.SceneUnloading += scene => events.Add(("unloading", scene, manager.ActiveScene));
        manager.SceneLoaded += scene => events.Add(("loaded", scene, manager.ActiveScene));

        manager.Load(_second);
        manager.Load(_second);

        events.Should().Equal(("unloading", _first, _first), ("loaded", _second, _second));
    }

    [Fact]
    public async Task Load_File_ReturnsTheLoadedScene()
    {
        await new Scene(_sceneFile) { IsPrimary = true }.SaveAsync();
        var manager = new SceneManager(_first);

        var scene = manager.Load(_sceneFile);

        manager.ActiveScene.Should().BeSameAs(scene);
        scene.IsPrimary.Should().BeTrue();
        scene.GetFileFullPath().Should().Be(_sceneFile);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{ not json")]
    public void Load_InvalidFile_KeepsTheActiveScene(string contents)
    {
        File.WriteAllText(_sceneFile, contents);
        var manager = new SceneManager(_first);

        var load = () => manager.Load(_sceneFile);

        load.Should().Throw<Exception>();
        manager.ActiveScene.Should().BeSameAs(_first);
    }

    [Fact]
    public void GameAndWindow_FollowTheActiveScene()
    {
        var game = new TestGame(_first);
        using var window = new Window(game);

        game.SceneManager.Load(_second);

        game.Scene.Should().BeSameAs(_second);
        window.SceneManager.Should().BeSameAs(game.SceneManager);
    }

    private sealed class TestGame(Scene scene) : Game(scene);
}
