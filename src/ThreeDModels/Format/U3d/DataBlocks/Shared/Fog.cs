namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class Fog
{
    public required uint Mode { get; set; }
    public required float[] Color { get; set; }
    public required float NearValue { get; set; }
    public required float FarValue { get; set; }
}
