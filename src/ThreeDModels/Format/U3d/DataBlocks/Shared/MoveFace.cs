namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class MoveFace
{
    public ColorUpdate? DiffuseColor { get; set; }
    public ColorUpdate? SpecularColor { get; set; }
    public List<ColorUpdate> TextureCoordinates { get; set; } = [];
}
