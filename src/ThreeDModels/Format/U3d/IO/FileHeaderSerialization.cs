using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class FileHeaderSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var majorVersion = u3dReader.ReadI16();
        var minorVersion = u3dReader.ReadI16();
        var profileIdentifier = u3dReader.ReadU32();
        var declarationSize = u3dReader.ReadU32();
        var fileSize = u3dReader.ReadU64();
        var characterEncoding = u3dReader.ReadU32();
        double unitsScalingFactor = 1D;

        if ((profileIdentifier & ProfileIdentifiers.DefinedUnits) == ProfileIdentifiers.DefinedUnits)
        {
            unitsScalingFactor = u3dReader.ReadF64();
        }

        return new FileHeader()
        {
            MajorVersion = majorVersion,
            MinorVersion = minorVersion,
            ProfileIdentifier = profileIdentifier,
            DeclarationSize = declarationSize,
            FileSize = fileSize,
            CharacterEncoding = characterEncoding,
            UnitsScalingFactor = unitsScalingFactor,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not FileHeader fileHeader)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(FileHeader)}");
        }
        u3dWriter.WriteI16(fileHeader.MajorVersion);
        u3dWriter.WriteI16(fileHeader.MinorVersion);
        u3dWriter.WriteU32(fileHeader.ProfileIdentifier);
        u3dWriter.WriteU32(fileHeader.DeclarationSize);
        u3dWriter.WriteU64(fileHeader.FileSize);
        u3dWriter.WriteU32(fileHeader.CharacterEncoding);

        if ((fileHeader.ProfileIdentifier & ProfileIdentifiers.DefinedUnits) == ProfileIdentifiers.DefinedUnits)
        {
            u3dWriter.WriteF64(fileHeader.UnitsScalingFactor);
        }
    }
}
