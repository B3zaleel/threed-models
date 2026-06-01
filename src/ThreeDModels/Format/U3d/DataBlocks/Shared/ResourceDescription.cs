namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class ResourceDescription
{
    public required QualityFactors QualityFactors { get; set; }
    public required InverseQuantization InverseQuantization { get; set; }
    public required ResourceParameters ResourceParameters { get; set; }
}
