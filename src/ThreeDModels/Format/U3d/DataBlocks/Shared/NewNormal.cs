namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class NewNormal
{
    public required Vector3D<float> Coordinate { get; set; }
    public UInt32 LocalIndex { get; set; }
}
