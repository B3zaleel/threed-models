namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class SubdivisionModifier : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required uint ChainIndex { get; set; }
    public required uint Attributes { get; set; }
    public required uint Depth { get; set; }
    public required float Tension { get; set; }
    public required float Error { get; set; }
}
