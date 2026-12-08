using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class ViewNode : DataBlock, INamedBlock, INodeBlock
{
    public required string Name { get; set; }
    public required List<NodeReference> ParentNodeData { get; set; }
    public required string ResourceName { get; set; }
    public required uint Attributes { get; set; }
    public required Clipping Clipping { get; set; }
    public required Projection Projection { get; set; }
    public required Viewport Viewport { get; set; }
    public required List<TextureResource> BackdropProperties { get; set; }
    public required List<TextureResource> OverlayProperties { get; set; }
}
