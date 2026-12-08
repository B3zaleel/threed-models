namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class Color<TNumber> where TNumber : struct
{
    public required TNumber Red { get; set; }
    public required TNumber Green { get; set; }
    public required TNumber Blue { get; set; }
    public required TNumber Alpha { get; set; }
}
