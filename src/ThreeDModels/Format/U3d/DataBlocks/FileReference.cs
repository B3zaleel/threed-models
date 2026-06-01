using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class FileReference : DataBlock
{
    public required string ScopeName { get; set; }
    public required uint Attributes { get; set; }
    public required BoundingSphere? BoundingSphere { get; set; }
    public required BoundingBox? AxisAlignedBoundingBox { get; set; }
    public required List<string> Urls { get; set; }
    public required List<Filter> Filters { get; set; }
    public required NameCollisionPolicy NameCollisionPolicy { get; set; }
    public required string WorldAliasName { get; set; }
}
