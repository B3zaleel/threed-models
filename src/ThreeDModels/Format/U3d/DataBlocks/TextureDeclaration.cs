using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class TextureDeclaration : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required TextureImageFormat TextureImage { get; set; }
    public required List<ContinuationImageFormat> ContinuationImages { get; set; }
}
