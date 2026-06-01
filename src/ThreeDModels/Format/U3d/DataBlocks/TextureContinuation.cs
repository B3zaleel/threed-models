namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class TextureContinuation : DataBlock
{
    public required string TextureName { get; set; }
    public required uint ImageIndex { get; set; }
    public required byte[] ImageData { get; set; }
}
