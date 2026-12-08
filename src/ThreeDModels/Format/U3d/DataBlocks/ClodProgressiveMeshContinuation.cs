using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public class ClodProgressiveMeshContinuation : DataBlock
{
    public required string MeshName { get; set; }
    public required uint ChainIndex { get; set; }
    public required ResolutionRange ResolutionUpdateRange { get; set; }
    public List<ResolutionUpdate> ResolutionUpdates { get; set; } = [];
}
