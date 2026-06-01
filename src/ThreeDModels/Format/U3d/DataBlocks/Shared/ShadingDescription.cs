namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class ShadingDescription
{
    public required UInt32 Attributes { get; set; }
    public required UInt32[] TextureCoordinateDimensions { get; set; }
    public required UInt32 OriginalShadingID { get; set; }
}
