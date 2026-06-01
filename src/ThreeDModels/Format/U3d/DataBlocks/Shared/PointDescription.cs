namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class PointDescription
{
    public required UInt32 SplitPositionIndex { get; set; }
    public required Vector3D<float> NewPositionInfo { get; set; }
    public required List<Vector3D<float>> NewNormalInfos { get; set; } = [];
    public required List<NewPoint> NewPointInfos { get; set; } = [];
}
