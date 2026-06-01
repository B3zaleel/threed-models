namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class NewPoint
{
    public required UInt32 NormalLocalIndex { get; set; }
    public Color? DiffuseColorCoordinates { get; set; }
    public Color? SpecularColorCoordinates { get; set; }
    public Color? TextureCoordinates { get; set; }
}
