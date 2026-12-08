using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class ModelNode : DataBlock, INamedBlock, INodeBlock
{
    public required string Name { get; set; }
    public required List<NodeReference> ParentNodeData { get; set; }
    public required string ModelResourceName { get; set; }
    public required UInt32 Visibility { get; set; }
}
