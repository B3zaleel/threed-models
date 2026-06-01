namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class NewNormal
{
    public List<Vector3D> Normals { get; set; } = [];
    public List<UInt32> NormalIndices { get; set; } = [];
}
