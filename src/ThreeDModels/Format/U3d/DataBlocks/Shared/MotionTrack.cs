namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class MotionTrack
{
    public required string Name { get; set; }
    public required float DisplacementInverseQuant { get; set; }
    public required float ScaleInverseQuant { get; set; }
    public required List<KeyFrame> KeyFrames { get; set; }
}
