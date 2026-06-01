namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class ResolutionUpdate
{
    public required UInt32 SplitPositionIndex { get; set; }
    public List<Color<float>> DiffuseColors { get; set; } = [];
    public List<Color<float>> SpecularColors { get; set; } = [];
    public List<TextureCoordinate<float>> TextureCoordinates { get; set; } = [];
    public List<FacePosition> FacePositions { get; set; } = [];
    public List<byte> StayOrMove { get; set; } = [];
    public List<MoveFace> MoveFaces { get; set; } = [];
    public List<NewFace> NewFaces { get; set; } = [];
    public required Vector3D<float> PositionInfo { get; set; }
    public List<Vector3D<float>> NeighborhoodNormals { get; set; } = [];
    public List<NewNormal> NewNormals { get; set; } = [];
}
