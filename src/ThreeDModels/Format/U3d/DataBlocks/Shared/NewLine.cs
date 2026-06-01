namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class NewLine
{
    public required UInt32 ShadingId { get; set; }
    public required UInt32 FirstPositionIndex { get; set; }
    public required List<NewPoint> Ends { get; set; }
}
