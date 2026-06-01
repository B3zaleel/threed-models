namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class LightResource : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required uint Attributes { get; set; }
    public required Byte Type { get; set; }
    public required float[] Color { get; set; }
    public required float[] Attenuation { get; set; }
    public required float SpotAngle { get; set; }
    public required float Intensity { get; set; }
}
