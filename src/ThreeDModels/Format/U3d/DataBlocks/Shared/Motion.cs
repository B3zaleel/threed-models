namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class Motion
{
    public required string Name { get; set; }
    public required uint Attributes { get; set; }
    public required float TimeOffset { get; set; }
    public required float TimeScale { get; set; }
}
