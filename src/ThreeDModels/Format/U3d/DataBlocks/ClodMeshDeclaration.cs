using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class ClodMeshDeclaration : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required UInt32 ChainIndex { get; set; }
    public required MeshDescription MaxMeshDescription { get; set; }
    public required ClodDescription Description { get; set; }
    public required ResourceDescription ResourceDescription { get; set; }
    public required List<Bone> SkeletonDescription { get; set; }
}
