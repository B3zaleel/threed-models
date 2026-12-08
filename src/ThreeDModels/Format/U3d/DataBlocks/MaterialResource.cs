namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class MaterialResource : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required UInt32 Attributes { get; set; }
    public required float[] AmbientColor { get; set; }
    public required float[] DiffuseColor { get; set; }
    public required float[] SpecularColor { get; set; }
    public required float[] EmissiveColor { get; set; }
    public required float Reflectivity { get; set; }
    public required float Opacity { get; set; }
}
