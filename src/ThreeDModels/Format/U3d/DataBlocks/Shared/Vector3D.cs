namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class Vector3D<T> where T : struct
{
    public required T X { get; set; }
    public required T Y { get; set; }
    public required T Z { get; set; }
}
