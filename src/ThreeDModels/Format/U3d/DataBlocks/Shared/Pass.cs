namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class Pass
{
    public required string RootNodeName { get; set; }
    public required uint RenderAttributes { get; set; }
    public required Fog Fog { get; set; }
}
