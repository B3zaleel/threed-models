namespace ThreeDModels.Format.U3d.DataBlocks;

public class ClodModifier : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required uint ChainIndex { get; set; }
    public required uint Attributes { get; set; }
    public required float AutomaticLodBias { get; set; }
    public required float Level { get; set; }
}
