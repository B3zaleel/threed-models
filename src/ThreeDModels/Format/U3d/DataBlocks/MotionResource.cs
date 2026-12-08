using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class MotionResource : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required float TimeInverseQuant { get; set; }
    public required float RotationInverseQuant { get; set; }
    public required List<MotionTrack> MotionTracks { get; set; }
}
