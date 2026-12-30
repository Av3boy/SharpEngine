using FluentAssertions;
using Xunit;
using SharpEngine.Core.Numerics;
using SharpEngine.Core.Scenes;
using SharpEngine.Core.Components.Properties;

namespace SharpEngine.Core.Tests.Scenes;

public sealed class SceneSerializationTests : IDisposable
{
    private readonly string _sceneFile = Path.GetTempFileName();

    public void Dispose() => File.Delete(_sceneFile);

    [Fact]
    public async Task SaveAsync_ThenLoad_RestoresHierarchy()
    {
        // Arrange
        var child = new EmptyNode<Transform, Vector3>("child");
        child.Transform.Position = new Vector3(1, 2, 3);
        child.Transform.Rotation.Angle = 45;
        child.AddChild<Transform2D, Vector2>("grandchild");

        var scene = new Scene(_sceneFile);
        scene.Root.AddChild(child);
        scene.ActiveElement = child;

        // Act
        await scene.SaveAsync();
        var loaded = Scene.Load(_sceneFile)!;

        // Assert
        var loadedChild = loaded.Root.Children.Should().ContainSingle().Which.Should().BeOfType<EmptyNode<Transform, Vector3>>().Subject;
        loadedChild.Name.Should().Be("child");
        loadedChild.Transform.Position.Should().Be(new Vector3(1, 2, 3));
        loadedChild.Transform.Rotation.Angle.Should().Be(45);
        loadedChild.Parent.Should().BeSameAs(loaded.Root);
        loadedChild.Scene.Should().BeSameAs(loaded);
        loadedChild.Children.Should().ContainSingle().Which.Should().BeOfType<EmptyNode<Transform2D, Vector2>>();
    }

    [Fact]
    public void Load_WithTypeThatIsNotASceneNode_Throws()
    {
        File.WriteAllText(_sceneFile, """{"Root":{"Type":"System.Object","Name":"Root","Children":[]}}""");

        var load = () => Scene.Load(_sceneFile);

        load.Should().Throw<System.Text.Json.JsonException>();
    }
}
