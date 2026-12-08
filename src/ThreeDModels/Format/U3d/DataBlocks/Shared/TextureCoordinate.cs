namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class TextureCoordinate<TNumber> where TNumber : struct
{
    public required TNumber U { get; set; }
    public required TNumber V { get; set; }
    public required TNumber S { get; set; }
    public required TNumber T { get; set; }
}
