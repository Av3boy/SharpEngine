using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace SharpEngine.Core.Scenes;

/// <summary>
///     Converts a <see cref="SceneNode"/> hierarchy to and from JSON.
/// </summary>
/// <remarks>
///     Only the type, name, transform and children of a node are persisted. <br />
///     Runtime state, such as models, shaders and other GPU resources, is not persisted.
/// </remarks>
internal sealed partial class SceneNodeJsonConverter : JsonConverter<SceneNode>
{
    private const string TypeProperty = "Type";
    private const string TransformProperty = nameof(EmptyNode<,>.Transform);

    private static readonly JsonSerializerOptions _transformOptions = new()
    {
        // The vector types expose their components as fields.
        IncludeFields = true,

        // Skips calculated values such as the model matrix.
        IgnoreReadOnlyProperties = true,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
    };

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, SceneNode value, JsonSerializerOptions options)
    {
        var type = value.GetType();

        writer.WriteStartObject();
        writer.WriteString(TypeProperty, AssemblyDetails().Replace(type.AssemblyQualifiedName!, string.Empty));
        writer.WriteString(nameof(SceneNode.Name), value.Name);

        var transform = type.GetProperty(TransformProperty)?.GetValue(value);
        if (transform is not null)
        {
            writer.WritePropertyName(TransformProperty);
            JsonSerializer.Serialize(writer, transform, transform.GetType(), _transformOptions);
        }

        writer.WriteStartArray(nameof(SceneNode.Children));
        foreach (var child in value.Children)
            Write(writer, child, options);

        writer.WriteEndArray();
        writer.WriteEndObject();
    }

    /// <inheritdoc />
    public override SceneNode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        return ReadNode(document.RootElement);
    }

    private static SceneNode ReadNode(JsonElement element)
    {
        var typeName = element.GetProperty(TypeProperty).GetString()!;
        var type = Type.GetType(typeName);
        if (type is null || type.IsAbstract || !type.IsAssignableTo(typeof(SceneNode)))
            throw new JsonException($"'{typeName}' is not a known scene node type.");

        var name = element.GetProperty(nameof(SceneNode.Name)).GetString() ?? string.Empty;
        var node = (SceneNode)(type.GetConstructor(Type.EmptyTypes) is not null
            ? Activator.CreateInstance(type)!
            : Activator.CreateInstance(type, name)!);

        node.Name = name;

        var transformProperty = type.GetProperty(TransformProperty);
        if (transformProperty is not null && element.TryGetProperty(TransformProperty, out var transform))
            transformProperty.SetValue(node, transform.Deserialize(transformProperty.PropertyType, _transformOptions));

        // Children created by the node's constructor are also in the file.
        node.Children.Clear();
        foreach (var child in element.GetProperty(nameof(SceneNode.Children)).EnumerateArray())
            node.AddChild(ReadNode(child));

        return node;
    }

    /// <summary>Matches the assembly details that would tie a scene file to a specific engine version.</summary>
    [GeneratedRegex(@", Version=[^,\]]+, Culture=[^,\]]+, PublicKeyToken=[^,\]]+")]
    private static partial Regex AssemblyDetails();
}
