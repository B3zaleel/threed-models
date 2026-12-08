namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class ContinuationImageFormat
{
    public required byte CompressionType { get; set; }
    public required byte TextureImageChannels { get; set; }
    public required UInt16 Attributes { get; set; }
    public required uint ImageDataByteCount { get; set; }
    public required string[] ImageUrls { get; set; }
}
