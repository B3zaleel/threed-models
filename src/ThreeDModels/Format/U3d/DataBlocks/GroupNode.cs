using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class GroupNode : DataBlock, INamedBlock, INodeBlock
{
    public required string Name { get; set; }
    public required List<NodeReference> ParentNodeData { get; set; }
}
