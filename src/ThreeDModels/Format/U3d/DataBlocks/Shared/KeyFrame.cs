namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class KeyFrame
{
    public required float Time { get; set; }
    public required float[] Displacement { get; set; }
    public required float[] Rotation { get; set; }
    public required float[] Scale { get; set; }
}
