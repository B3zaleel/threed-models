using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class BoneWeightModifier : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required UInt32 ChainIndex { get; set; }
    public required UInt32 Attributes { get; set; }
    public required float BoneWeightInverseQuant { get; set; }
    public required List<PositionBoneWeight> PositionBoneWeights { get; set; }
}
