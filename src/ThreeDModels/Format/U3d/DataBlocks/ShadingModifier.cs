namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class ShadingModifier : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required uint ChainIndex { get; set; }
    public required uint Attributes { get; set; }
    public required List<string[]> ShaderList { get; set; }
}
