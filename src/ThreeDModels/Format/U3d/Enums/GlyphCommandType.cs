namespace ThreeDModels.Format.U3d.Enums;

public enum GlyphCommandType : uint
{
    StartGlyphString,
    StartGlyph,
    StartPath,
    MoveTo,
    LineTo,
    CurveTo,
    EndPath,
    EndGlyph,
    EndGlyphString,
}
