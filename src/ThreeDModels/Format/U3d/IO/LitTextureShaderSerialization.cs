using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.IO;

public class LitTextureShaderSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var attributes = u3dReader.ReadU32();
        var alphaTestReferences = u3dReader.ReadF32();
        var alphaTestFunction = u3dReader.ReadU32();
        var colorBlendFunction = u3dReader.ReadU32();
        var renderPassEnabledFlags = u3dReader.ReadU32();
        var shaderChannels = u3dReader.ReadU32();
        var alphaTextureChannels = u3dReader.ReadU32();
        var materialName = u3dReader.ReadString();
        int activeTextureCount = Convert.ToString(shaderChannels, 2).ToCharArray().Count(bitChar => bitChar == '1');
        var textureInformation = new List<Texture>(activeTextureCount);

        for (int i = 0; i < activeTextureCount; i++)
        {
            var texture = new Texture()
            {
                Name = u3dReader.ReadString(),
                Intensity = u3dReader.ReadF32(),
                BlendFunction = u3dReader.ReadU8(),
                BlendSource = u3dReader.ReadU8(),
                BlendConstant = u3dReader.ReadF32(),
                Mode = u3dReader.ReadU8(),
                Transformation = u3dReader.ReadMatrix(),
                WrapTransformation = u3dReader.ReadMatrix(),
                TextureRepeat = u3dReader.ReadU8(),
            };

            textureInformation.Add(texture);
        }

        return new LitTextureShader()
        {
            Name = name,
            Attributes = attributes,
            AlphaTestReferences = alphaTestReferences,
            AlphaTestFunction = alphaTestFunction,
            ColorBlendFunction = colorBlendFunction,
            RenderPassEnabledFlags = renderPassEnabledFlags,
            ShaderChannels = shaderChannels,
            AlphaTextureChannels = alphaTextureChannels,
            MaterialName = materialName,
            TextureInformation = textureInformation,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not LitTextureShader litTextureShader)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(LitTextureShader)}");
        }
        u3dWriter.WriteString(litTextureShader.Name);
        u3dWriter.WriteU32(litTextureShader.Attributes);
        u3dWriter.WriteF32(litTextureShader.AlphaTestReferences);
        u3dWriter.WriteU32(litTextureShader.AlphaTestFunction);
        u3dWriter.WriteU32(litTextureShader.ColorBlendFunction);
        u3dWriter.WriteU32(litTextureShader.RenderPassEnabledFlags);
        u3dWriter.WriteU32(litTextureShader.ShaderChannels);
        u3dWriter.WriteU32(litTextureShader.AlphaTextureChannels);
        u3dWriter.WriteString(litTextureShader.MaterialName);

        foreach (var texture in litTextureShader.TextureInformation)
        {
            u3dWriter.WriteString(texture.Name);
            u3dWriter.WriteF32(texture.Intensity);
            u3dWriter.WriteU8(texture.BlendFunction);
            u3dWriter.WriteU8(texture.BlendSource);
            u3dWriter.WriteF32(texture.BlendConstant);
            u3dWriter.WriteU8(texture.Mode);
            u3dWriter.WriteMatrix(texture.Transformation);
            u3dWriter.WriteMatrix(texture.WrapTransformation);
            u3dWriter.WriteU8(texture.TextureRepeat);
        }
    }
}
