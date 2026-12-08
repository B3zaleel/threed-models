namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class MeshData
{
    public required List<Point3D> Positions { get; set; }
    public required List<Point3D> Normals { get; set; }
    public required List<Color<float>> DiffuseColors { get; set; }
    public required List<Color<float>> SpecularColors { get; set; }
    public required List<TextureCoordinate<float>> TextureCoordinates { get; set; }
    public required List<Face> Faces { get; set; }
}
