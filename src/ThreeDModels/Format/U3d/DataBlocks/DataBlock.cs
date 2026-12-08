using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public abstract class DataBlock
{
    public UInt32 BlockType { get; internal set; }
    public UInt32 Priority { get; internal set; }
    public List<MetadataPair> Metadata { get; internal set; } = [];
}

public interface INamedBlock
{
    public string Name { get; set; }
}

public interface INodeBlock
{
    public List<NodeReference> ParentNodeData { get; set; }
}

public sealed class MetadataPair
{
    public required UInt32 Attributes { get; set; }
    public required string Key { get; set; }
    public required string? Value { get; set; }
    public required byte[]? BinaryValue { get; set; }
}
