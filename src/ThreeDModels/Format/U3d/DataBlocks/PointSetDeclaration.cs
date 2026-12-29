using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class PointSetDeclaration : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required UInt32 ChainIndex { get; set; }
    public required PointSetDescription Description { get; set; }
    public required PointSetResourceDescription ResourceDescription { get; set; }
    public required List<Bone> SkeletonDescription { get; set; }
}
