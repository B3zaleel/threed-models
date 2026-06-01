namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class MeshData
{
    public required List<Point3D> Positions { get; set; }
    public required List<Point3D> Normals { get; set; }
    public required List<float[]> DiffuseColors { get; set; }
    public required List<float[]> SpecularColors { get; set; }
    public required List<float[]> TexCoordinates { get; set; }
    public required List<Face> Faces { get; set; }
}
