namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public sealed class BoundingBox
{
    public required Point3D Min { get; set; }
    public required Point3D Max { get; set; }
}
