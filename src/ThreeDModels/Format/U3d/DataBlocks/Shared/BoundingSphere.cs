namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public sealed class BoundingSphere
{
    public required Point3D Center { get; set; }
    public required float Radius { get; set; }
}
