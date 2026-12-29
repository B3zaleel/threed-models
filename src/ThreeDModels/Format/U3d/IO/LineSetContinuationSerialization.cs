using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class LineSetContinuationSerialization
{
    private const byte _numLineEnds = 2;

    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var startResolution = u3dReader.ReadU32();
        var endResolution = u3dReader.ReadU32();
        var descriptions = new List<LineDescription>();

        if (u3dContext.GetNamedBlock(name, chainIndex) is LineSetDeclaration lineSetDeclaration)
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
                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.Position
                );
                var positionY = Constants.InverseQuant(
                    prediction: predictedPositionY,
                    sign: (positionDifferenceSigns & 0x02) >> 1,
                    difference: positionDifferenceY,
                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.Position
                );
                var positionZ = Constants.InverseQuant(
                    prediction: predictedPositionZ,
                    sign: (positionDifferenceSigns & 0x04) >> 2,
                    difference: positionDifferenceZ,
                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.Position
                );
                var newNormalCount = u3dReader.ReadCompressedU32(Context.NumLocalNormals, false);
                var newNormalInfos = new List<Vector3D<float>>();
                for (int j = 0; j < newNormalCount; j++)
                {
                    var predictedNormalX = 0.0f;
                    var predictedNormalY = 0.0f;
                    var predictedNormalZ = 0.0f;
                    if (i > 0 && lineSetDeclaration.Description.PositionCount > 0 && lineSetDeclaration.Description.LineCount > 0)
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
                        sign: positionDifferenceSigns & 0x01,
                        difference: normalDifferenceX,
                        factor: lineSetDeclaration.ResourceDescription.InverseQuantization.Position
                    );
                    var normalY = Constants.InverseQuant(
                        prediction: predictedNormalY,
                        sign: (positionDifferenceSigns & 0x02) >> 1,
                        difference: normalDifferenceY,
                        factor: lineSetDeclaration.ResourceDescription.InverseQuantization.Position
                    );
                    var normalZ = Constants.InverseQuant(
                        prediction: predictedNormalZ,
                        sign: (positionDifferenceSigns & 0x04) >> 2,
                        difference: normalDifferenceZ,
                        factor: lineSetDeclaration.ResourceDescription.InverseQuantization.Position
                    );
                    newNormalInfos.Add(new Vector3D<float>()
                    {
                        X = normalX,
                        Y = normalY,
                        Z = normalZ,
                    });
                }

                var newLineCount = u3dReader.ReadCompressedU32(Context.NumNewFaces, false);
                var newLineInfos = new List<NewLine>();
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
                for (int j = 0; j < newLineCount; j++)
                {
                    var shadingId = u3dReader.ReadCompressedU32(Context.LineShadingID, false);
                    var firstPositionIndex = u3dReader.ReadCompressedU32(i);
                    var shaderDescrAttr = lineSetDeclaration.Description.ShadingDescriptions[(int)shadingId].Attributes;
                    var ends = new List<NewPoint>(_numLineEnds);
                    for (int k = 0; k < _numLineEnds; k++)
                    {
                        var normalLocalIndex = u3dReader.ReadCompressedU32(Context.NormalLocalIndex, false);
                        var lineEnd = new NewPoint()
                        {
                            NormalLocalIndex = normalLocalIndex
                        };
                        if ((shaderDescrAttr & (UInt32)ShadingAttributes.DiffuseColors) == (UInt32)ShadingAttributes.DiffuseColors)
                        {
                            var diffuseDuplicateFlag = u3dReader.ReadCompressedU8(Context.VertColorDupType, false);
                            if ((diffuseDuplicateFlag & 0x02) == 0x02)
                            {
                                // reuse the recent diffuse color
                                var previousDiffuseColor = ends.LastOrDefault()?.DiffuseColorCoordinates ?? throw new InvalidOperationException("No previous diffuse color found to duplicate.");
                                lineEnd.DiffuseColorCoordinates = new Color<float>()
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
                                    predictedDiffuseColorRed = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].DiffuseColorCoordinates!.Red;
                                    predictedDiffuseColorGreen = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].DiffuseColorCoordinates!.Green;
                                    predictedDiffuseColorBlue = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].DiffuseColorCoordinates!.Blue;
                                    predictedDiffuseColorAlpha = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].DiffuseColorCoordinates!.Alpha;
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
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.DiffuseColor
                                );
                                var diffuseColorGreen = Constants.InverseQuant(
                                    prediction: predictedDiffuseColorGreen,
                                    sign: (diffuseColorDiffSigns & 0x02) >> 1,
                                    difference: diffuseColorDiffGreen,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.DiffuseColor
                                );
                                var diffuseColorBlue = Constants.InverseQuant(
                                    prediction: predictedDiffuseColorBlue,
                                    sign: (diffuseColorDiffSigns & 0x04) >> 2,
                                    difference: diffuseColorDiffBlue,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.DiffuseColor
                                );
                                var diffuseColorAlpha = Constants.InverseQuant(
                                    prediction: predictedDiffuseColorAlpha,
                                    sign: (diffuseColorDiffSigns & 0x08) >> 3,
                                    difference: diffuseColorDiffAlpha,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.DiffuseColor
                                );
                                lineEnd.DiffuseColorCoordinates = new Color<float>()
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
                                var previousSpecularColor = ends.LastOrDefault()?.SpecularColorCoordinates ?? throw new InvalidOperationException("No previous specular color found to duplicate.");
                                lineEnd.SpecularColorCoordinates = new Color<float>()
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
                                    predictedSpecularColorRed = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].SpecularColorCoordinates!.Red;
                                    predictedSpecularColorGreen = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].SpecularColorCoordinates!.Green;
                                    predictedSpecularColorBlue = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].SpecularColorCoordinates!.Blue;
                                    predictedSpecularColorAlpha = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].SpecularColorCoordinates!.Alpha;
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
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var specularColorGreen = Constants.InverseQuant(
                                    prediction: predictedSpecularColorGreen,
                                    sign: (specularColorDiffSigns & 0x02) >> 1,
                                    difference: specularColorDiffGreen,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var specularColorBlue = Constants.InverseQuant(
                                    prediction: predictedSpecularColorBlue,
                                    sign: (specularColorDiffSigns & 0x04) >> 2,
                                    difference: specularColorDiffBlue,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var specularColorAlpha = Constants.InverseQuant(
                                    prediction: predictedSpecularColorAlpha,
                                    sign: (specularColorDiffSigns & 0x08) >> 3,
                                    difference: specularColorDiffAlpha,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                lineEnd.SpecularColorCoordinates = new Color<float>()
                                {
                                    Red = specularColorRed,
                                    Green = specularColorGreen,
                                    Blue = specularColorBlue,
                                    Alpha = specularColorAlpha,
                                };
                            }
                        }
                        if (lineSetDeclaration.Description.TextureCoordinateCount > 0)
                        {
                            lineEnd.TextureCoordinates = [];
                        }

                        for (int l = 0; l < lineSetDeclaration.Description.TextureCoordinateCount; l++)
                        {
                            if (i > 0)
                            {
                                predictedTextureCoordU = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].TextureCoordinates![l].U;
                                predictedTextureCoordV = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].TextureCoordinates![l].S;
                                predictedTextureCoordS = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].TextureCoordinates![l].S;
                                predictedTextureCoordT = descriptions[(int)splitPositionIndex].NewLineInfos[j].Ends[k].TextureCoordinates![l].T;
                            }
                            var texCoordDuplicateFlag = u3dReader.ReadCompressedU8(Context.TexCoordDupType, false);
                            if ((texCoordDuplicateFlag & 0x02) == 0x02)
                            {
                                // reuse the recent tex coord
                                var previousTexCoord = ends.LastOrDefault()?.TextureCoordinates?.LastOrDefault()
                                ?? lineEnd.TextureCoordinates!.LastOrDefault()
                                ?? throw new InvalidOperationException("No previous texture coordinate found to duplicate.");
                                lineEnd.TextureCoordinates!.Add(new TextureCoordinate<float>()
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
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var textureCoordV = Constants.InverseQuant(
                                    prediction: predictedTextureCoordV,
                                    sign: (textureCoordDiffSigns & 0x02) >> 1,
                                    difference: textureCoordDiffV,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var textureCoordS = Constants.InverseQuant(
                                    prediction: predictedTextureCoordS,
                                    sign: (textureCoordDiffSigns & 0x04) >> 2,
                                    difference: textureCoordDiffS,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                var textureCoordT = Constants.InverseQuant(
                                    prediction: predictedTextureCoordT,
                                    sign: (textureCoordDiffSigns & 0x08) >> 3,
                                    difference: textureCoordDiffT,
                                    factor: lineSetDeclaration.ResourceDescription.InverseQuantization.SpecularColor
                                );
                                lineEnd.TextureCoordinates!.Add(new TextureCoordinate<float>()
                                {
                                    U = textureCoordU,
                                    V = textureCoordV,
                                    S = textureCoordS,
                                    T = textureCoordT,
                                });
                            }
                        }
                        ends.Add(lineEnd);
                    }
                    newLineInfos.Add(new NewLine()
                    {
                        ShadingId = shadingId,
                        FirstPositionIndex = firstPositionIndex,
                        Ends = ends,
                    });
                }
                descriptions.Add(new LineDescription()
                {
                    SplitPositionIndex = splitPositionIndex,
                    NewPositionInfo = new Vector3D<float>()
                    {
                        X = positionX,
                        Y = positionY,
                        Z = positionZ,
                    },
                    NewNormalInfos = newNormalInfos,
                    NewLineInfos = newLineInfos,
                });
            }
        }
        else
        {
            throw new InvalidOperationException($"Could not find LineSetDeclaration for name={name} and chainIndex={chainIndex}");
        }

        return new LineSetContinuation()
        {
            Name = name,
            ChainIndex = chainIndex,
            LineResolutionRange = new ResolutionRange()
            {
                Start = startResolution,
                End = endResolution,
            },
            Descriptions = descriptions,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        // TODO: implement write functionality
        if (dataBlock is not LineSetContinuation lineSetContinuation)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(LineSetContinuation)}");
        }
    }
}
