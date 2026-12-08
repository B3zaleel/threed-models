namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public sealed class PointSetDescription
{
    public required UInt32 Reserved { get; set; }
    public required UInt32 PointCount { get; set; }
    public required UInt32 PositionCount { get; set; }
    public required UInt32 NormalCount { get; set; }
    public required UInt32 DiffuseColorCount { get; set; }
    public required UInt32 SpecularColorCount { get; set; }
    public required UInt32 TextureCoordinateCount { get; set; }
    public required List<ShadingDescription> ShadingDescriptions { get; set; }
}
