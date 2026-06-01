using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class ModifierChain : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required ModifierChainType Type { get; set; }
    public required UInt32 Attributes { get; set; }
    public required BoundingSphere? BoundingSphere { get; set; }
    public required BoundingBox? AxisAlignedBoundingBox { get; set; }
    public required List<DataBlock> ModifierDeclarationBlocks { get; set; }
}
