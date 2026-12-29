using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public class LightResourceSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var attributes = u3dReader.ReadU32();
        var type = u3dReader.ReadU8();
        var color = u3dReader.ReadF32s(4);
        var attenuation = u3dReader.ReadF32s(3);
        var spotAngle = u3dReader.ReadF32();
        var intensity = u3dReader.ReadF32();

        return new LightResource()
        {
            Name = name,
            Attributes = attributes,
            Type = type,
            Color = color,
            Attenuation = attenuation,
            SpotAngle = spotAngle,
            Intensity = intensity,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not LightResource lightResource)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(LightResource)}");
        }
        u3dWriter.WriteString(lightResource.Name);
        u3dWriter.WriteU32(lightResource.Attributes);
        u3dWriter.WriteU32(lightResource.Type);
        u3dWriter.WriteF32s(lightResource.Color);
        u3dWriter.WriteF32s(lightResource.Attenuation);
        u3dWriter.WriteF32(lightResource.SpotAngle);
        u3dWriter.WriteF32(lightResource.Intensity);
    }
}
