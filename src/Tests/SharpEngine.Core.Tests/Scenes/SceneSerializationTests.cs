using FluentAssertions;
using Xunit;
using SharpEngine.Core.Numerics;
using SharpEngine.Core.Scenes;
using SharpEngine.Core.Components.Properties;
using SharpEngine.Shared.Projects;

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

    [Fact]
    public async Task Load_SceneCreatedByTheSharedService_IsEmptyAndPrimary()
    {
        await SceneFile.CreateAsync(_sceneFile, isPrimary: true, TestContext.Current.CancellationToken);

        var loaded = Scene.Load(_sceneFile)!;

        loaded.IsPrimary.Should().BeTrue();
        loaded.Root.Children.Should().BeEmpty();
        loaded.GetFileFullPath().Should().Be(_sceneFile);
    }

    [Fact]
    public async Task SaveAsync_WritesWhatTheSharedServiceReads()
    {
        await new Scene(_sceneFile) { IsPrimary = true }.SaveAsync();

        SceneFile.ReadIsPrimary(_sceneFile).Should().BeTrue();
        SceneFile.Extension.Should().Be(Scene.SceneFileExtension);
        SceneFile.CurrentFormatVersion.Should().Be(Scene.CurrentFormatVersion);
    }

    [Fact]
    public void Load_WithNewerFormat_Throws()
    {
        File.WriteAllText(_sceneFile, """{"FormatVersion":2}""");

        var load = () => Scene.Load(_sceneFile);

        load.Should().Throw<System.Text.Json.JsonException>().WithMessage("*Update SharpEngine*");
    }

    [Fact]
    public void Constructor_WithMissingFile_KeepsThePath()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.sharpscene");

        new Scene(path).GetFileFullPath().Should().Be(path);
        File.Exists(path).Should().BeFalse();
    }
}
