namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class CornerInfo
{
    public required UInt32 PositionIndex { get; set; }
    public required UInt32 NormalIndex { get; set; }
    public required UInt32 DiffuseColorIndex { get; set; }
    public required UInt32 SpecularColorIndex { get; set; }
    public required UInt32[] TextureCoordinateIndices { get; set; }
}
