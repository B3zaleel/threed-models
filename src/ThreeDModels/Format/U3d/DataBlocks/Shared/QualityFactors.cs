namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public sealed class QualityFactors
{
    /// <summary>
    /// The quality factor associated with quantization of positions.
    /// </summary>
    public required UInt32 Position { get; set; }
    /// <summary>
    /// The quality factor associated with quantization of normal vectors.
    /// </summary>
    public required UInt32 Normal { get; set; }
    /// <summary>
    /// The quality factor associated with quantization of texture coordinates.
    /// </summary>
    public required UInt32 TextureCoordinate { get; set; }
}
