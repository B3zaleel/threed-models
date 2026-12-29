namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class PointSetResourceDescription
{
    public required QualityFactors QualityFactors { get; set; }
    public required InverseQuantization InverseQuantization { get; set; }
    public required uint[] ResourceParameters { get; set; }
}
