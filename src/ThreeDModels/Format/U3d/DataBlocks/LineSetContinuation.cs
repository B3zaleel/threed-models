using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class LineSetContinuation : DataBlock
{
    public required string Name { get; set; }
    public required UInt32 ChainIndex { get; set; }
    public required ResolutionRange LineResolutionRange { get; set; }
    public required List<LineDescription> Descriptions { get; set; }
}
