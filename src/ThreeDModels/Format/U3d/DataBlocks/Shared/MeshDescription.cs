namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class MeshDescription
{
    public required UInt32 Attributes { get; set; }
    public required UInt32 FaceCount { get; set; }
    public required UInt32 PositionCount { get; set; }
    public required UInt32 NormalCount { get; set; }
    public required UInt32 DiffuseColorCount { get; set; }
    public required UInt32 SpecularColorCount { get; set; }
    public required UInt32 TextureCoordinateCount { get; set; }
    public required List<ShadingDescription> ShadingDescriptions { get; set; }
}
