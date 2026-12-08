using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public sealed class Filter
{
    public required FilterType Type { get; set; }
    public required string ObjectName { get; set; }
    public required uint ObjectType { get; set; }
}
