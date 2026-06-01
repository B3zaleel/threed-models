namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class PositionBoneWeight
{
    public required List<UInt32> BoneIndexes { get; set; }
    public required List<float> BoneWeights { get; set; }
}
