namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class FacePosition
{
    public required UInt32 ShadingId { get; set; }
    public required byte FaceOrientation { get; set; }
    public required byte ThirdPositionType { get; set; }
    public required UInt32 ThirdPositionIndex { get; set; }
}
