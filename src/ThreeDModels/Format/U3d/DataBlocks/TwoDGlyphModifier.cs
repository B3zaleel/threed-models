using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class TwoDGlyphModifier : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required UInt32 ChainIndex { get; set; }
    public required UInt32 GlyphAttributes { get; set; }
    public required List<GlyphCommand> GlyphCommands { get; set; }
    public required float[,] GlyphTransformation { get; set; }
}
