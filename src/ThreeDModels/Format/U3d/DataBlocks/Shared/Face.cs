namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public sealed class Face
{
    public required UInt32 ShadingId { get; set; }
    public required CornerInfo[] CornerInfo { get; set; }
}
