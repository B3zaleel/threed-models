namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class TextureResource
{
    public required string Name { get; set; }
    public required float Blend { get; set; }
    public required float Rotation { get; set; }
    public required float LocationX { get; set; }
    public required float LocationY { get; set; }
    public required int RegistrationPointX { get; set; }
    public required int RegistrationPointY { get; set; }
    public required float ScaleX { get; set; }
    public required float ScaleY { get; set; }
}
