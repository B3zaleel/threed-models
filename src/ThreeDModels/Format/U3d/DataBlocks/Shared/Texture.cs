namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class Texture
{
    public required string Name { get; set; }
    public required float Intensity { get; set; }
    public required Byte BlendFunction { get; set; }
    public required Byte BlendSource { get; set; }
    public required float BlendConstant { get; set; }
    public required Byte Mode { get; set; }
    public required float[,] Transformation { get; set; }
    public required float[,] WrapTransformation { get; set; }
    public required Byte TextureRepeat { get; set; }
}
