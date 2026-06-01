using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

/// <summary>
///
/// </summary>
/// <remarks>
/// Pg 67, 73
/// </remarks>
public sealed class ClodBaseMeshContinuation : DataBlock
{
    public required string MeshName { get; set; }
    public required UInt32 ChainIndex { get; set; }
    public required BaseMeshDescription BaseMeshDescription { get; set; }
    public required MeshData BaseMeshData { get; set; }
}
