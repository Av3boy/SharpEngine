using FluentAssertions;
using Moq;
using SharpEngine.Core.Abstractions;
using SharpEngine.Core.Windowing;
using Silk.NET.Input;
using Xunit;

namespace SharpEngine.Core.Tests.Windowing;

public class WindowGameTests
{
    [Fact]
    public void Constructor_UsesTheGame()
    {
        var game = new TestGame();

        using var window = new Window(game);

        window.Camera.Should().BeSameAs(game.Camera);
        game.Window.Should().BeSameAs(window);
    }

    [Fact]
    public void AttachGame_SameGameAgain_ExecutesCallbacksOnce()
    {
        var game = new TestGame();
        using var window = new Window(game);

        window.AttachGame(game);
        window.InputManager.OnMouseDown(Mock.Of<IMouse>(), MouseButton.Left);

        game.Clicks.Should().Be(1);
    }

    [Fact]
    public void AttachGame_AnotherGame_Throws()
    {
        using var window = new Window(new TestGame());

        var attach = () => window.AttachGame(new TestGame());

        attach.Should().Throw<InvalidOperationException>();
    }

    private sealed class TestGame : Game
    {
        public int Clicks { get; private set; }

        public override void HandleMouseDown(IMouse mouse, MouseButton button) => Clicks++;
    }
}
