namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class NodeReference
{
    public required string Name { get; set; }
    public required float[,] Transformation { get; set; }
}
