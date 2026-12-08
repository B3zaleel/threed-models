using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class GlyphCommand
{
    public required GlyphCommandType CommandType { get; set; }
    public Point[] Points { get; set; } = Array.Empty<Point>();
}
