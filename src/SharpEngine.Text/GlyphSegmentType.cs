namespace SharpEngine.Core.UI.Text;

/// <summary>
///     Determines the type of a segment in a glyph outline.
/// </summary>
public enum GlyphSegmentType
{
    /// <summary>The current segment of the glyph is a straight line.</summary>
    Line,
    
    /// <summary>The current segment of the glyph is a quadratic Bézier curve.</summary>
    Quadratic,

    /// <summary>The current segment of the glyph is a cubic Bézier curve.</summary>
    Cubic
}
