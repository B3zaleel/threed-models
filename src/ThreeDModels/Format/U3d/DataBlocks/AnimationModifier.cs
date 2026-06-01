using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class AnimationModifier : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required uint ChainIndex { get; set; }
    public required uint Attributes { get; set; }
    public required float TimeScale { get; set; }
    public required List<Motion> MotionInformation { get; set; }
    public required float BlendTime { get; set; }
}
