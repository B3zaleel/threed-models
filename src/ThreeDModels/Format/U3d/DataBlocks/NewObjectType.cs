namespace ThreeDModels.Format.U3d.DataBlocks;

/// <summary>
///
/// </summary>
/// <remarks>
/// Pg 41
/// </remarks>
public class NewObjectType : DataBlock, INamedBlock
{
    public required string Name { get; set; }
    public required UInt32 ModifierType { get; set; }
    public required UInt32 ExtensionIDA { get; set; }
    public required UInt16 ExtensionIDB { get; set; }
    public required UInt16 ExtensionIDC { get; set; }
    public required Byte[] ExtensionIDD { get; set; }
    public required UInt32 NewDeclarationBlockType { get; set; }
    public required UInt32[] NewContinuationBlockTypes { get; set; }
    public required string ExtensionVendorName { get; set; }
    public required string[] ExtensionInformationURLs { get; set; }
    public required string ExtensionInformation { get; set; }
}
