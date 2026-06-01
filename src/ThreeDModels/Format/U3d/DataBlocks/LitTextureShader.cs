using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class LitTextureShader : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required UInt32 Attributes { get; set; }
    public required float AlphaTestReferences { get; set; }
    public required UInt32 AlphaTestFunction { get; set; }
    public required UInt32 ColorBlendFunction { get; set; }
    public required UInt32 RenderPassEnabledFlags { get; set; }
    public required UInt32 ShaderChannels { get; set; }
    public required UInt32 AlphaTextureChannels { get; set; }
    public required string MaterialName { get; set; }
    public required List<Texture> TextureInformation { get; set; }
}
