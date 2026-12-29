using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public class ClodModifierSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var attributes = u3dReader.ReadU32();
        var automaticLodBias = u3dReader.ReadF32();
        var level = u3dReader.ReadF32();

        return new ClodModifier()
        {
            Name = name,
            ChainIndex = chainIndex,
            Attributes = attributes,
            AutomaticLodBias = automaticLodBias,
            Level = level,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not ClodModifier clodModifier)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(ClodModifier)}");
        }
        u3dWriter.WriteString(clodModifier.Name);
        u3dWriter.WriteU32(clodModifier.ChainIndex);
        u3dWriter.WriteU32(clodModifier.Attributes);
        u3dWriter.WriteF32(clodModifier.AutomaticLodBias);
        u3dWriter.WriteF32(clodModifier.Level);
    }
}
