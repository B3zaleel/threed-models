namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class NewPoint
{
    public required UInt32 NormalLocalIndex { get; set; }
    public Color<float>? DiffuseColorCoordinates { get; set; }
    public Color<float>? SpecularColorCoordinates { get; set; }
    public List<TextureCoordinate<float>>? TextureCoordinates { get; set; }
}
