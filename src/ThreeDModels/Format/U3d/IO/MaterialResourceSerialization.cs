using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public class MaterialResourceSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var attributes = u3dReader.ReadU32();
        var ambientColor = u3dReader.ReadF32s(3);
        var diffuseColor = u3dReader.ReadF32s(3);
        var specularColor = u3dReader.ReadF32s(3);
        var emissiveColor = u3dReader.ReadF32s(3);
        var reflectivity = u3dReader.ReadF32();
        var opacity = u3dReader.ReadF32();

        return new MaterialResource()
        {
            Name = name,
            Attributes = attributes,
            AmbientColor = ambientColor,
            DiffuseColor = diffuseColor,
            SpecularColor = specularColor,
            EmissiveColor = emissiveColor,
            Reflectivity = reflectivity,
            Opacity = opacity,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not MaterialResource materialResource)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(MaterialResource)}");
        }
        u3dWriter.WriteString(materialResource.Name);
        u3dWriter.WriteU32(materialResource.Attributes);
        u3dWriter.WriteF32s(materialResource.AmbientColor);
        u3dWriter.WriteF32s(materialResource.DiffuseColor);
        u3dWriter.WriteF32s(materialResource.SpecularColor);
        u3dWriter.WriteF32s(materialResource.EmissiveColor);
        u3dWriter.WriteF32(materialResource.Reflectivity);
        u3dWriter.WriteF32(materialResource.Opacity);
    }
}
