using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class PointSetContinuationSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var startResolution = u3dReader.ReadU32();
        var endResolution = u3dReader.ReadU32();
        var descriptions = new List<PointDescription>();

        if (u3dContext.GetNamedBlock(name, chainIndex) is PointSetDeclaration pointSetDeclaration)
        {
            for (uint i = startResolution; i < endResolution; i++)
            {
                var splitPositionIndex = u3dReader.ReadCompressedU32(i > 1 ? i : 1);
                var positionDifferenceSigns = u3dReader.ReadCompressedU8(Context.PositionDiffSigns, false);
                var positionDifferenceX = u3dReader.ReadCompressedU32(Context.PositionDiffMagX, false);
                var positionDifferenceY = u3dReader.ReadCompressedU32(Context.PositionDiffMagY, false);
                var positionDifferenceZ = u3dReader.ReadCompressedU32(Context.PositionDiffMagZ, false);
                var predictedPositionX = 0.0f;
                var predictedPositionY = 0.0f;
                var predictedPositionZ = 0.0f;
                if (i > 0)
                {
                    predictedPositionX = descriptions[(int)splitPositionIndex].NewPositionInfo.X;
                    predictedPositionY = descriptions[(int)splitPositionIndex].NewPositionInfo.Y;
                    predictedPositionZ = descriptions[(int)splitPositionIndex].NewPositionInfo.Z;
                }
                var positionX = Constants.InverseQuant(
                    prediction: predictedPositionX,
                    sign: positionDifferenceSigns & 0x01,
                    difference: positionDifferenceX,
                    factor: pointSetDeclaration.ResourceDescription.InverseQuantization.Position
                );
                var positionY = Constants.InverseQuant(
                    prediction: predictedPositionY,
                    sign: (positionDifferenceSigns & 0x02) >> 1,
                    difference: positionDifferenceY,
                    factor: pointSetDeclaration.ResourceDescription.InverseQuantization.Position
                );
                var positionZ = Constants.InverseQuant(
                    prediction: predictedPositionZ,
                    sign: (positionDifferenceSigns & 0x04) >> 2,
                    difference: positionDifferenceZ,
                    factor: pointSetDeclaration.ResourceDescription.InverseQuantization.Position
                );
                var newPosition = new Vector3D<float>()
                {
                    X = positionX,
                    Y = positionY,
                    Z = positionZ,
                };
                var newNormalCount = u3dReader.ReadCompressedU32(Context.NumLocalNormals, false);
                var newNormalInfos = new List<Vector3D<float>>((int)newNormalCount);
                if (newNormalCount > 0)
                {
                    for (int j = 0; j < newNormalCount; j++)
                    {
                        var predictedNormalX = 0.0f;
                        var predictedNormalY = 0.0f;
                        var predictedNormalZ = 0.0f;
                        if (i > 0 && pointSetDeclaration.Description.PositionCount > 0 && pointSetDeclaration.Description.PointCount > 0)
                        {
                            predictedNormalX = descriptions[(int)splitPositionIndex].NewNormalInfos[j].X;
                            predictedNormalY = descriptions[(int)splitPositionIndex].NewNormalInfos[j].Y;
                            predictedNormalZ = descriptions[(int)splitPositionIndex].NewNormalInfos[j].Z;
                        }
                        var normalDifferenceSigns = u3dReader.ReadCompressedU8(Context.NormalDiffSigns, false);
                        var normalDifferenceX = u3dReader.ReadCompressedU32(Context.NormalDiffMagX, false);
                        var normalDifferenceY = u3dReader.ReadCompressedU32(Context.NormalDiffMagY, false);
                        var normalDifferenceZ = u3dReader.ReadCompressedU32(Context.NormalDiffMagZ, false);
                        var normalX = Constants.InverseQuant(
                            prediction: predictedNormalX,
                            sign: normalDifferenceSigns & 0x01,
                            difference: normalDifferenceX,
                            factor: pointSetDeclaration.ResourceDescription.InverseQuantization.Normal
                        );
                        var normalY = Constants.InverseQuant(
                            prediction: predictedNormalY,
                            sign: (normalDifferenceSigns & 0x02) >> 1,
                            difference: normalDifferenceY,
                            factor: pointSetDeclaration.ResourceDescription.InverseQuantization.Normal
                        );
                        var normalZ = Constants.InverseQuant(
                            prediction: predictedNormalZ,
                            sign: (normalDifferenceSigns & 0x04) >> 2,
                            difference: normalDifferenceZ,
                            factor: pointSetDeclaration.ResourceDescription.InverseQuantization.Normal
                        );
                        newNormalInfos.Add(new Vector3D<float>()
                        {
                            X = normalX,
                            Y = normalY,
                            Z = normalZ,
                        });
                    }
                }
                var newPointCount = u3dReader.ReadCompressedU32(Context.NumNewFaces, false);
                var newPointInfos = new List<NewPoint>((int)newPointCount);
                var predictedDiffuseColorRed = 0.0f;
                var predictedDiffuseColorGreen = 0.0f;
                var predictedDiffuseColorBlue = 0.0f;
                var predictedDiffuseColorAlpha = 0.0f;
                var predictedSpecularColorRed = 0.0f;
                var predictedSpecularColorGreen = 0.0f;
                var predictedSpecularColorBlue = 0.0f;
                var predictedSpecularColorAlpha = 0.0f;
                var predictedTextureCoordU = 0.0f;
                var predictedTextureCoordV = 0.0f;
                var predictedTextureCoordS = 0.0f;
                var predictedTextureCoordT = 0.0f;

                for (int j = 0; j < newPointCount; j++)
                {
                    var shadingId = u3dReader.ReadCompressedU32(Context.PointShadingID, false);
                    var shadingDescription = pointSetDeclaration.Description.ShadingDescriptions[(int)shadingId];
                    var shaderDescrAttr = shadingDescription.Attributes;
                    var normalLocalIndex = u3dReader.ReadCompressedU32(Context.NormalLocalIndex, false);
                    var newPoint = new NewPoint()
                    {
                        NormalLocalIndex = normalLocalIndex,
                    };

                    if ((shaderDescrAttr & (UInt32)ShadingAttributes.DiffuseColors) == (UInt32)ShadingAttributes.DiffuseColors)
                    {
                        var diffuseDuplicateFlag = u3dReader.ReadCompressedU8(Context.VertColorDupType, false);
                        if ((diffuseDuplicateFlag & 0x02) == 0x02)
                        {
                            // reuse the recent diffuse color
                            var previousDiffuseColor = newPointInfos.LastOrDefault()?.DiffuseColorCoordinates ?? throw new InvalidOperationException("No previous diffuse color found to duplicate.");
                            newPoint.DiffuseColorCoordinates = new Color<float>()
                            {
                                Red = previousDiffuseColor.Red,
                                Green = previousDiffuseColor.Green,
                                Blue = previousDiffuseColor.Blue,
                                Alpha = previousDiffuseColor.Alpha,
                            };
                        }
                        else
                        {
                            if (i > 0)
                            {
                                predictedDiffuseColorRed = descriptions[(int)splitPositionIndex].NewPointInfos[j].DiffuseColorCoordinates!.Red;
                                predictedDiffuseColorGreen = descriptions[(int)splitPositionIndex].NewPointInfos[j].DiffuseColorCoordinates!.Green;
                                predictedDiffuseColorBlue = descriptions[(int)splitPositionIndex].NewPointInfos[j].DiffuseColorCoordinates!.Blue;
                                predictedDiffuseColorAlpha = descriptions[(int)splitPositionIndex].NewPointInfos[j].DiffuseColorCoordinates!.Alpha;
                            }
                            var diffuseColorDiffSigns = u3dReader.ReadCompressedU8(Context.NormalDiffSigns, false);
                            var diffuseColorDiffRed = u3dReader.ReadCompressedU32(Context.VertexColorDiffMagR, false);
                            var diffuseColorDiffGreen = u3dReader.ReadCompressedU32(Context.VertexColorDiffMagG, false);
                            var diffuseColorDiffBlue = u3dReader.ReadCompressedU32(Context.VertexColorDiffMagB, false);
                            var diffuseColorDiffAlpha = u3dReader.ReadCompressedU32(Context.VertexColorDiffMagA, false);
                            var diffuseColorRed = Constants.InverseQuant(
                                prediction: predictedDiffuseColorRed,
                                sign: diffuseColorDiffSigns & 0x01,
                                difference: diffuseColorDiffRed,
                                factor: pointSetDeclaration.ResourceDescription.InverseQuantization.DiffuseColor
                            );
                            var diffuseColorGreen = Constants.InverseQuant(
                                prediction: predictedDiffuseColorGreen,
                                sign: (diffuseColorDiffSigns & 0x02) >> 1,
                                difference: diffuseColorDiffGreen,
                                factor: pointSetDeclaration.ResourceDescription.InverseQuantization.DiffuseColor
                            );
                            var diffuseColorBlue = Constants.InverseQuant(
                                prediction: predictedDiffuseColorBlue,
                                sign: (diffuseColorDiffSigns & 0x04) >> 2,
                                difference: diffuseColorDiffBlue,
                                factor: pointSetDeclaration.ResourceDescription.InverseQuantization.DiffuseColor
                            );
                            var diffuseColorAlpha = Constants.InverseQuant(
                                prediction: predictedDiffuseColorAlpha,
                                sign: (diffuseColorDiffSigns & 0x08) >> 3,
                                difference: diffuseColorDiffAlpha,
                                factor: pointSetDeclaration.ResourceDescription.InverseQuantization.DiffuseColor
                            );
                            newPoint.DiffuseColorCoordinates = new Color<float>()
                            {
                                Red = diffuseColorRed,
                                Green = diffuseColorGreen,
                                Blue = diffuseColorBlue,
                                Alpha = diffuseColorAlpha,
                            };
                        }
                    }
                    if ((shaderDescrAttr & (UInt32)ShadingAttributes.SpecularColors) == (UInt32)ShadingAttributes.SpecularColors)
                    {
                        var specularDuplicateFlag = u3dReader.ReadCompressedU8(Context.VertColorDupType, false);
                        if ((specularDuplicateFlag & 0x02) == 0x02)
                        {
                            // reuse the recent specular color
                            var previousSpecularColor = newPointInfos.LastOrDefault()?.SpecularColorCoordinates ?? throw new InvalidOperationException("No previous specular color found to duplicate.");
                            newPoint.SpecularColorCoordinates = new Color<float>()
                            {
                                Red = previousSpecularColor.Red,
                                Green = previousSpecularColor.Green,
                                Blue = previousSpecularColor.Blue,
                                Alpha = previousSpecularColor.Alpha,
                            };
                        }
                        else
                        {
                            if (i > 0)
                            {
                                predictedSpecularColorRed = descriptions[(int)splitPositionIndex].NewPointInfos[j].SpecularColorCoordinates!.Red;
                                predictedSpecularColorGreen = descriptions[(int)splitPositionIndex].NewPointInfos[j].SpecularColorCoordinates!.Green;
                                predictedSpecularColorBlue = descriptions[(int)splitPositionIndex].NewPointInfos[j].SpecularColorCoordinates!.Blue;
                                predictedSpecularColorAlpha = descriptions[(int)splitPositionIndex].NewPointInfos[j].SpecularColorCoordinates!.Alpha;
                            }
                            var specularColorDiffSigns = u3dReader.ReadCompressedU8(Context.NormalDiffSigns, false);
                            var specularColorDiffRed = u3dReader.ReadCompressedU32(Context.VertexColorDiffMagR, false);
                            var specularColorDiffGreen = u3dReader.ReadCompressedU32(Context.VertexColorDiffMagG, false);
                            var specularColorDiffBlue = u3dReader.ReadCompressedU32(Context.VertexColorDiffMagB, false);
                            var specularColorDiffAlpha = u3dReader.ReadCompressedU32(Context.VertexColorDiffMagA, false);
                            var specularColorRed = Constants.InverseQuant(
                                prediction: predictedSpecularColorRed,
                                sign: specularColorDiffSigns & 0x01,
                                difference: specularColorDiffRed,
                                factor: pointSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                            );
                            var specularColorGreen = Constants.InverseQuant(
                                prediction: predictedSpecularColorGreen,
                                sign: (specularColorDiffSigns & 0x02) >> 1,
                                difference: specularColorDiffGreen,
                                factor: pointSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                            );
                            var specularColorBlue = Constants.InverseQuant(
                                prediction: predictedSpecularColorBlue,
                                sign: (specularColorDiffSigns & 0x04) >> 2,
                                difference: specularColorDiffBlue,
                                factor: pointSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                            );
                            var specularColorAlpha = Constants.InverseQuant(
                                prediction: predictedSpecularColorAlpha,
                                sign: (specularColorDiffSigns & 0x08) >> 3,
                                difference: specularColorDiffAlpha,
                                factor: pointSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                            );
                            newPoint.SpecularColorCoordinates = new Color<float>()
                            {
                                Red = specularColorRed,
                                Green = specularColorGreen,
                                Blue = specularColorBlue,
                                Alpha = specularColorAlpha,
                            };
                        }
                    }
                    if (pointSetDeclaration.Description.TextureCoordinateCount > 0)
                    {
                        newPoint.TextureCoordinates = new List<TextureCoordinate<float>>();
                        for (int k = 0; k < shadingDescription.TextureCoordinateDimensions.Length; k++)
                        {
                            if (i > 0)
                            {
                                predictedTextureCoordU = descriptions[(int)splitPositionIndex].NewPointInfos[j].TextureCoordinates![k].U;
                                predictedTextureCoordV = descriptions[(int)splitPositionIndex].NewPointInfos[j].TextureCoordinates![k].S;
                                predictedTextureCoordS = descriptions[(int)splitPositionIndex].NewPointInfos[j].TextureCoordinates![k].S;
                                predictedTextureCoordT = descriptions[(int)splitPositionIndex].NewPointInfos[j].TextureCoordinates![k].T;
                            }
                            var texCoordDuplicateFlag = u3dReader.ReadCompressedU8(Context.TexCoordDupType, false);
                            if ((texCoordDuplicateFlag & 0x02) == 0x02)
                            {
                                // reuse the recent tex coord
                                var previousTexCoord = newPointInfos.LastOrDefault()?.TextureCoordinates?.LastOrDefault()
                                ?? newPoint.TextureCoordinates.LastOrDefault()
                                ?? throw new InvalidOperationException("No previous texture coordinate found to duplicate.");
                                newPoint.TextureCoordinates.Add(new TextureCoordinate<float>()
                                {
                                    U = previousTexCoord.U,
                                    V = previousTexCoord.V,
                                    S = previousTexCoord.S,
                                    T = previousTexCoord.T,
                                });
                            }
                            else
                            {
                                var textureCoordDiffSigns = u3dReader.ReadCompressedU8(Context.NormalDiffSigns, false);
                                var textureCoordDiffU = u3dReader.ReadCompressedU32(Context.TexCoordDiffMagU, false);
                                var textureCoordDiffV = u3dReader.ReadCompressedU32(Context.TexCoordDiffMagV, false);
                                var textureCoordDiffS = u3dReader.ReadCompressedU32(Context.TexCoordDiffMagS, false);
                                var textureCoordDiffT = u3dReader.ReadCompressedU32(Context.TexCoordDiffMagT, false);
                                var textureCoordU = Constants.InverseQuant(
                                    prediction: predictedTextureCoordU,
                                    sign: textureCoordDiffSigns & 0x01,
                                    difference: textureCoordDiffU,
                                    factor: pointSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var textureCoordV = Constants.InverseQuant(
                                    prediction: predictedTextureCoordV,
                                    sign: (textureCoordDiffSigns & 0x02) >> 1,
                                    difference: textureCoordDiffV,
                                    factor: pointSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var textureCoordS = Constants.InverseQuant(
                                    prediction: predictedTextureCoordS,
                                    sign: (textureCoordDiffSigns & 0x04) >> 2,
                                    difference: textureCoordDiffS,
                                    factor: pointSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var textureCoordT = Constants.InverseQuant(
                                    prediction: predictedTextureCoordT,
                                    sign: (textureCoordDiffSigns & 0x08) >> 3,
                                    difference: textureCoordDiffT,
                                    factor: pointSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                newPoint.TextureCoordinates.Add(new TextureCoordinate<float>()
                                {
                                    U = textureCoordU,
                                    V = textureCoordV,
                                    S = textureCoordS,
                                    T = textureCoordT,
                                });
                            }
                        }
                    }

                    newPointInfos.Add(newPoint);
                }

                var description = new PointDescription()
                {
                    SplitPositionIndex = splitPositionIndex,
                    NewPositionInfo = newPosition,
                    NewNormalInfos = newNormalInfos,
                    NewPointInfos = newPointInfos
                };
                descriptions.Add(description);
            }
        }
        else
        {
            throw new InvalidOperationException($"Could not find PointSetDeclaration for name={name} and chainIndex={chainIndex}");
        }
        return new PointSetContinuation()
        {
            PointSetName = name,
            ChainIndex = chainIndex,
            LineResolutionRange = new ResolutionRange()
            {
                Start = startResolution,
                End = endResolution
            },
            Descriptions = descriptions
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        // TODO: implement write functionality
        if (dataBlock is not PointSetContinuation pointSetContinuation)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(PointSetContinuation)}");
        }
    }
}
