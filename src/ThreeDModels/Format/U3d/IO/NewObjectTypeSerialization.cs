using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public class NewObjectTypeSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var modifierType = u3dReader.ReadU32();
        var extensionIDA = u3dReader.ReadU32();
        var extensionIDB = u3dReader.ReadU16();
        var extensionIDC = u3dReader.ReadU16();
        var extensionIDD = new[]
        {
            u3dReader.ReadU8(),
            u3dReader.ReadU8(),
            u3dReader.ReadU8(),
            u3dReader.ReadU8(),
            u3dReader.ReadU8(),
            u3dReader.ReadU8(),
            u3dReader.ReadU8(),
            u3dReader.ReadU8(),
        };
        var newDeclarationBlockType = u3dReader.ReadU32();
        var newContinuationBlockTypeCount = u3dReader.ReadU32();
        var newContinuationBlockTypes = new uint[newContinuationBlockTypeCount];

        for (int i = 0; i < newContinuationBlockTypeCount; i++)
        {
            newContinuationBlockTypes[i] = u3dReader.ReadU32();
        }
        var extensionVendorName = u3dReader.ReadString();
        var extensionURLsCount = u3dReader.ReadU32();
        var extensionInformationURLs = new string[extensionURLsCount];

        for (int i = 0; i < extensionURLsCount; i++)
        {
            extensionInformationURLs[i] = u3dReader.ReadString();
        }
        var extensionInformation = u3dReader.ReadString();

        return new NewObjectType()
        {
            Name = name,
            ModifierType = modifierType,
            ExtensionIDA = extensionIDA,
            ExtensionIDB = extensionIDB,
            ExtensionIDC = extensionIDC,
            ExtensionIDD = extensionIDD,
            NewDeclarationBlockType = newDeclarationBlockType,
            NewContinuationBlockTypes = newContinuationBlockTypes,
            ExtensionVendorName = extensionVendorName,
            ExtensionInformationURLs = extensionInformationURLs,
            ExtensionInformation = extensionInformation,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not NewObjectType newObjectType)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(NewObjectType)}");
        }
        u3dWriter.WriteString(newObjectType.Name);
        u3dWriter.WriteU32(newObjectType.ModifierType);
        u3dWriter.WriteU32(newObjectType.ExtensionIDA);
        u3dWriter.WriteU32(newObjectType.ExtensionIDB);
        u3dWriter.WriteU32(newObjectType.ExtensionIDC);
        u3dWriter.WriteU8s(newObjectType.ExtensionIDD);
        u3dWriter.WriteU32(newObjectType.NewDeclarationBlockType);
        u3dWriter.WriteU32((UInt32)newObjectType.NewContinuationBlockTypes.Length);
        foreach (var newContinuationBlockType in newObjectType.NewContinuationBlockTypes)
        {
            u3dWriter.WriteU32(newContinuationBlockType);
        }
        u3dWriter.WriteString(newObjectType.ExtensionVendorName);
        u3dWriter.WriteU32((UInt32)newObjectType.ExtensionInformationURLs.Length);
        foreach (var extensionUrl in newObjectType.ExtensionInformationURLs)
        {
            u3dWriter.WriteString(extensionUrl);
        }
        u3dWriter.WriteString(newObjectType.ExtensionInformation);
    }
}
