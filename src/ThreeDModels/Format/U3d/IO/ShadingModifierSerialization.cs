using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public class ShadingModifierSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var attributes = u3dReader.ReadU32();
        uint shaderListCount = u3dReader.ReadU32();
        var shaderList = new List<string[]>((int)shaderListCount);

        for (int i = 0; i < shaderListCount; i++)
        {
            var shaderCount = u3dReader.ReadU32();
            var shaders = new string[shaderCount];

            for (int j = 0; j < shaderCount; j++)
            {
                shaders[j] = u3dReader.ReadString();
            }
            shaderList.Add(shaders);
        }

        return new ShadingModifier()
        {
            Name = name,
            ChainIndex = chainIndex,
            Attributes = attributes,
            ShaderList = shaderList,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not ShadingModifier shadingModifier)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(ShadingModifier)}");
        }
        u3dWriter.WriteString(shadingModifier.Name);
        u3dWriter.WriteU32(shadingModifier.ChainIndex);
        u3dWriter.WriteU32(shadingModifier.Attributes);
        u3dWriter.WriteU32((uint)shadingModifier.ShaderList.Count);
        foreach (var shaders in shadingModifier.ShaderList)
        {
            u3dWriter.WriteU32((uint)shaders.Length);
            foreach (var shader in shaders)
            {
                u3dWriter.WriteString(shader);
            }
        }
    }
}
