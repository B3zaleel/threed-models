using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class ClodBaseMeshContinuationSerialization
{
    public const int FaceVerticesNum = 3;

    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var meshName = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        // base mesh description
        var faceCount = u3dReader.ReadU32();
        var positionCount = u3dReader.ReadU32();
        var normalCount = u3dReader.ReadU32();
        var diffuseColorCount = u3dReader.ReadU32();
        var specularColorCount = u3dReader.ReadU32();
        var textureCoordinateCount = u3dReader.ReadU32();
        // base mesh data
        var positions = new List<Point3D>((int)positionCount);
        var normals = new List<Point3D>((int)normalCount);
        var diffuseColors = new List<Color<float>>((int)diffuseColorCount);
        var specularColors = new List<Color<float>>((int)specularColorCount);
        var textureCoordinates = new List<TextureCoordinate<float>>((int)textureCoordinateCount);
        var faces = new List<Face>((int)faceCount);

        for (int i = 0; i < positionCount; i++)
        {
            var position = new Point3D()
            {
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32(),
            };
            positions.Add(position);
        }

        for (int i = 0; i < normalCount; i++)
        {
            var normal = new Point3D()
            {
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32(),
            };
            normals.Add(normal);
        }

        for (int i = 0; i < diffuseColorCount; i++)
        {
            var diffuseColor = new Color<float>()
            {
                Red = u3dReader.ReadF32(),
                Green = u3dReader.ReadF32(),
                Blue = u3dReader.ReadF32(),
                Alpha = u3dReader.ReadF32(),
            };
            diffuseColors.Add(diffuseColor);
        }

        for (int i = 0; i < specularColorCount; i++)
        {
            var specularColor = new Color<float>()
            {
                Red = u3dReader.ReadF32(),
                Green = u3dReader.ReadF32(),
                Blue = u3dReader.ReadF32(),
                Alpha = u3dReader.ReadF32(),
            };
            specularColors.Add(specularColor);
        }

        for (int i = 0; i < textureCoordinateCount; i++)
        {
            var textureCoordinate = new TextureCoordinate<float>()
            {
                U = u3dReader.ReadF32(),
                V = u3dReader.ReadF32(),
                S = u3dReader.ReadF32(),
                T = u3dReader.ReadF32(),
            };
            textureCoordinates.Add(textureCoordinate);
        }

        if (u3dContext.GetNamedBlock(meshName, chainIndex) is ClodMeshDeclaration clodMeshDeclaration)
        {
            UInt32 cShading = (uint)clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions.Count;

            for (int i = 0; i < faceCount; i++)
            {
                UInt32 shadingId = u3dReader.ReadCompressedU32(cShading, false);
                int textureLayersCount = clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions[(int)shadingId].TextureCoordinateDimensions.Length;
                CornerInfo[] cornersInfo = new CornerInfo[FaceVerticesNum];
                var shaderDescrAttr = clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions[(int)shadingId].Attributes;
                bool hasNormalIndex = (clodMeshDeclaration.MaxMeshDescription.Attributes & (UInt32)MeshAttributes.ExcludeNormals) != (UInt32)MeshAttributes.ExcludeNormals;
                bool hasDiffuseColorIndex = (shaderDescrAttr & (UInt32)ShadingAttributes.DiffuseColors) == (UInt32)ShadingAttributes.DiffuseColors;
                bool hasSpecularColorIndex = (shaderDescrAttr & (UInt32)ShadingAttributes.SpecularColors) == (UInt32)ShadingAttributes.SpecularColors;

                for (int j = 0; j < FaceVerticesNum; j++)
                {
                    UInt32 positionIndex = u3dReader.ReadCompressedU32(positionCount);
                    UInt32 normalIndex = 0;
                    UInt32 diffuseColorIndex = 0;
                    UInt32 specularColorIndex = 0;
                    var texCoordinateIndices = new uint[textureLayersCount];

                    if (hasNormalIndex)
                    {
                        normalIndex = u3dReader.ReadCompressedU32(normalCount);
                    }
                    if (hasDiffuseColorIndex)
                    {
                        diffuseColorIndex = u3dReader.ReadCompressedU32(diffuseColorCount);
                    }
                    if (hasSpecularColorIndex)
                    {
                        specularColorIndex = u3dReader.ReadCompressedU32(specularColorCount);
                    }
                    for (int k = 0; k < textureLayersCount; k++)
                    {
                        texCoordinateIndices[k] = u3dReader.ReadCompressedU32(textureCoordinateCount);
                    }
                    cornersInfo[j] = new CornerInfo()
                    {
                        PositionIndex = positionIndex,
                        NormalIndex = normalIndex,
                        DiffuseColorIndex = diffuseColorIndex,
                        SpecularColorIndex = specularColorIndex,
                        TextureCoordinateIndices = texCoordinateIndices
                    };
                }
                faces.Add(new Face()
                {
                    ShadingId = shadingId,
                    CornerInfo = cornersInfo,
                });
            }
        }
        else
        {
            throw new InvalidOperationException($"Could not find ClodMeshDeclaration for meshName={meshName} and chainIndex={chainIndex}");
        }

        return new ClodBaseMeshContinuation()
        {
            MeshName = meshName,
            ChainIndex = chainIndex,
            BaseMeshDescription = new BaseMeshDescription()
            {
                FaceCount = faceCount,
                PositionCount = positionCount,
                NormalCount = normalCount,
                DiffuseColorCount = diffuseColorCount,
                SpecularColorCount = specularColorCount,
                TextureCoordinateCount = textureCoordinateCount,
            },
            BaseMeshData = new MeshData()
            {
                Positions = positions,
                Normals = normals,
                DiffuseColors = diffuseColors,
                SpecularColors = specularColors,
                TextureCoordinates = textureCoordinates,
                Faces = faces,
            },
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not ClodBaseMeshContinuation clodBaseMeshContinuation)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(ClodBaseMeshContinuation)}");
        }
        u3dWriter.WriteString(clodBaseMeshContinuation.MeshName);
        u3dWriter.WriteU32(clodBaseMeshContinuation.ChainIndex);
        u3dWriter.WriteU32(clodBaseMeshContinuation.BaseMeshDescription.FaceCount);
        u3dWriter.WriteU32(clodBaseMeshContinuation.BaseMeshDescription.PositionCount);
        u3dWriter.WriteU32(clodBaseMeshContinuation.BaseMeshDescription.NormalCount);
        u3dWriter.WriteU32(clodBaseMeshContinuation.BaseMeshDescription.DiffuseColorCount);
        u3dWriter.WriteU32(clodBaseMeshContinuation.BaseMeshDescription.SpecularColorCount);
        u3dWriter.WriteU32(clodBaseMeshContinuation.BaseMeshDescription.TextureCoordinateCount);
        foreach (var position in clodBaseMeshContinuation.BaseMeshData.Positions)
        {
            u3dWriter.WriteF32(position.X);
            u3dWriter.WriteF32(position.Y);
            u3dWriter.WriteF32(position.Z);
        }
        foreach (var normal in clodBaseMeshContinuation.BaseMeshData.Normals)
        {
            u3dWriter.WriteF32(normal.X);
            u3dWriter.WriteF32(normal.Y);
            u3dWriter.WriteF32(normal.Z);
        }
        foreach (var diffuseColor in clodBaseMeshContinuation.BaseMeshData.DiffuseColors)
        {
            u3dWriter.WriteF32(diffuseColor.Red);
            u3dWriter.WriteF32(diffuseColor.Green);
            u3dWriter.WriteF32(diffuseColor.Blue);
            u3dWriter.WriteF32(diffuseColor.Alpha);
        }
        foreach (var specularColor in clodBaseMeshContinuation.BaseMeshData.SpecularColors)
        {
            u3dWriter.WriteF32(specularColor.Red);
            u3dWriter.WriteF32(specularColor.Green);
            u3dWriter.WriteF32(specularColor.Blue);
            u3dWriter.WriteF32(specularColor.Alpha);
        }
        foreach (var textureCoordinate in clodBaseMeshContinuation.BaseMeshData.TextureCoordinates)
        {
            u3dWriter.WriteF32(textureCoordinate.U);
            u3dWriter.WriteF32(textureCoordinate.V);
            u3dWriter.WriteF32(textureCoordinate.S);
            u3dWriter.WriteF32(textureCoordinate.T);
        }
        if (u3dWriter.GetNamedBlock(clodBaseMeshContinuation.MeshName, clodBaseMeshContinuation.ChainIndex) is ClodMeshDeclaration clodMeshDeclaration)
        {
            for (int i = 0; i < clodBaseMeshContinuation.BaseMeshDescription.FaceCount; i++)
            {
                u3dWriter.WriteCompressedU32(clodBaseMeshContinuation.BaseMeshData.Faces[i].ShadingId, (uint)clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions.Count, false);
                for (int j = 0; j < FaceVerticesNum; j++)
                {
                    u3dWriter.WriteCompressedU32(clodBaseMeshContinuation.BaseMeshData.Faces[i].CornerInfo[j].PositionIndex, clodBaseMeshContinuation.BaseMeshDescription.PositionCount);
                    if ((clodMeshDeclaration.MaxMeshDescription.Attributes & (UInt32)MeshAttributes.ExcludeNormals) != (UInt32)MeshAttributes.ExcludeNormals)
                    {
                        u3dWriter.WriteCompressedU32(clodBaseMeshContinuation.BaseMeshData.Faces[i].CornerInfo[j].NormalIndex, clodBaseMeshContinuation.BaseMeshDescription.NormalCount);
                    }
                    if ((clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions[(int)clodBaseMeshContinuation.BaseMeshData.Faces[i].ShadingId].Attributes & (UInt32)ShadingAttributes.DiffuseColors) == (UInt32)ShadingAttributes.DiffuseColors)
                    {
                        u3dWriter.WriteCompressedU32(clodBaseMeshContinuation.BaseMeshData.Faces[i].CornerInfo[j].DiffuseColorIndex, clodBaseMeshContinuation.BaseMeshDescription.DiffuseColorCount);
                    }
                    if ((clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions[(int)clodBaseMeshContinuation.BaseMeshData.Faces[i].ShadingId].Attributes & (UInt32)ShadingAttributes.SpecularColors) == (UInt32)ShadingAttributes.SpecularColors)
                    {
                        u3dWriter.WriteCompressedU32(clodBaseMeshContinuation.BaseMeshData.Faces[i].CornerInfo[j].SpecularColorIndex, clodBaseMeshContinuation.BaseMeshDescription.SpecularColorCount);
                    }
                    for (int k = 0; k < clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions[(int)clodBaseMeshContinuation.BaseMeshData.Faces[i].ShadingId].TextureCoordinateDimensions.Length; k++)
                    {
                        u3dWriter.WriteCompressedU32(clodBaseMeshContinuation.BaseMeshData.Faces[i].CornerInfo[j].TextureCoordinateIndices[k], clodBaseMeshContinuation.BaseMeshDescription.TextureCoordinateCount);
                    }
                }
            }
        }
        else
        {
            throw new InvalidOperationException($"Could not find ClodMeshDeclaration for meshName={clodBaseMeshContinuation.MeshName} and chainIndex={clodBaseMeshContinuation.ChainIndex}");
        }
    }
}
