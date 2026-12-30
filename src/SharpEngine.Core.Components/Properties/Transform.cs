using SharpEngine.Core.Attributes;
using SharpEngine.Core.Numerics;
using Matrix4x4 = System.Numerics.Matrix4x4;

namespace SharpEngine.Core.Components.Properties;

/// <summary>
///     Represents a game object transformation in 3D space.
/// </summary>
public class Transform : ITransform<Vector3>
{
    /// <summary>
    ///     Initializes a new instance of <see cref="Transform" />.
    /// </summary>
    public Transform() { }

    /// <summary>
    ///     Initializes a new instance of <see cref="Transform" />.
    /// </summary>
    /// <param name="position">The initial position of the game object.</param>
    public Transform(Vector3 position) 
    {
        Position = position;
    }

    /// <summary>
    ///     Gets or sets the position of the game object.
    /// </summary>
    [InspectorField]
    public Vector3 Position { get; set; }

    /// <summary>
    ///     Gets or sets the scale of the game object.
    /// </summary>
    [InspectorField]
    public Vector3 Scale { get; set; } = new(1, 1, 1);

    /// <summary>
    ///     Gets or sets the rotation of the game object.
    /// </summary>
    [InspectorField]
    public Quaternion Rotation { get; set; } = new();

    /// <summary>
    ///     Gets the transformation of the game object as a model matrix.
    /// </summary>
    public Matrix4x4 ModelMatrix => Matrix4x4.CreateScale(new System.Numerics.Vector3(Scale.X, Scale.Y, Scale.Z)) *
                                  Matrix4x4.CreateFromAxisAngle(Rotation.Axis, Math.DegreesToRadians(Rotation.Angle)) *
                                  Matrix4x4.CreateTranslation(new System.Numerics.Vector3(Position.X, Position.Y, Position.Z));
}
