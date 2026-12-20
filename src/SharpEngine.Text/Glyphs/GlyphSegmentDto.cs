using System;
using System.Numerics;

namespace SharpEngine.Core.UI.Text.Glyphs;

/// <summary>
/// A segment within a glyph contour.
/// </summary>
public class GlyphSegmentDto
{
    /// <summary>
    ///     Gets the segment type.
    /// </summary>
    public GlyphSegmentType Type { get; }

    /// <summary>
    ///     Gets the points that define the segment.
    /// </summary>
    /// <remarks>
    ///     Points are stored in order: for Line => [p0,p1], Quadratic => [p0,p1,p2], Cubic => [p0,p1,p2,p3]
    /// </remarks>
    public Vector2[] Points { get; }

    /// <summary>
    ///     Initializes a glyph segment.
    /// </summary>
    /// <param name="type">The type of the glyph segment.</param>
    /// <param name="points">The points that define the glyph segment.</param>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public GlyphSegmentDto(GlyphSegmentType type, params Vector2[] points)
    {
        Type = type;
        Points = points ?? throw new ArgumentNullException(nameof(points));
    }
}
