using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public class SubdivisionModifierSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var attributes = u3dReader.ReadU32();
        var depth = u3dReader.ReadU32();
        var tension = u3dReader.ReadF32();
        var error = u3dReader.ReadF32();

        return new SubdivisionModifier()
        {
            Name = name,
            ChainIndex = chainIndex,
            Attributes = attributes,
            Depth = depth,
            Tension = tension,
            Error = error,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not SubdivisionModifier subdivisionModifier)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(SubdivisionModifier)}");
        }
        u3dWriter.WriteString(subdivisionModifier.Name);
        u3dWriter.WriteU32(subdivisionModifier.ChainIndex);
        u3dWriter.WriteU32(subdivisionModifier.Attributes);
        u3dWriter.WriteU32(subdivisionModifier.Depth);
        u3dWriter.WriteF32(subdivisionModifier.Tension);
        u3dWriter.WriteF32(subdivisionModifier.Error);
    }
}
