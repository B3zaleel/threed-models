namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class FileHeader : DataBlock
{
    public required Int16 MajorVersion { get; set; }
    public required Int16 MinorVersion { get; set; }
    public required UInt32 ProfileIdentifier { get; set; }
    public required UInt32 DeclarationSize { get; set; }
    public required UInt64 FileSize { get; set; }
    public required UInt32 CharacterEncoding { get; set; }
    public required Double UnitsScalingFactor { get; set; }
}
