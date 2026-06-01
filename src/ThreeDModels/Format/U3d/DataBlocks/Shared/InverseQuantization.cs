namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public sealed class InverseQuantization
{
    public required float Position { get; set; }
    public required float Normal { get; set; }
    public required float TextureCoordinate { get; set; }
    public required float DiffuseColor { get; set; }
    public required float SpecularColor { get; set; }
}
