using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class ViewResource : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required List<Pass> Passes { get; set; }
}
