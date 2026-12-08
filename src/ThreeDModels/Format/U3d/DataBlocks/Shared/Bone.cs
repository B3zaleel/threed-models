using System.Numerics;

namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class Bone
{
    public required string Name { get; set; }
    public required string ParentBoneName { get; set; }
    public required UInt32 Attributes { get; set; }
    public required float Length { get; set; }
    public required Vector3 Displacement { get; set; }
    public required Quaternion Orientation { get; set; }
    public required UInt32 LinkCount { get; set; }
    public required float LinkLength { get; set; }
    public required Joint? StartJoint { get; set; }
    public required Joint? EndJoint { get; set; }
    public required Constraint RotationConstraints { get; set; }
}
