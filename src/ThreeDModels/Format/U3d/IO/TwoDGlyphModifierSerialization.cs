using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class TwoDGlyphModifierSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var glyphAttributes = u3dReader.ReadU32();
        var glyphCommandCount = u3dReader.ReadU32();
        var glyphCommands = new List<GlyphCommand>((int)glyphCommandCount);

        for (int i = 0; i < glyphCommandCount; i++)
        {
            var commandType = (GlyphCommandType)u3dReader.ReadU32();
            var pointsCount = 0;

            switch (commandType)
            {
                case GlyphCommandType.EndGlyph:
                case GlyphCommandType.MoveTo:
                case GlyphCommandType.LineTo:
                    {
                        pointsCount = 1;
                        break;
                    }
                case GlyphCommandType.CurveTo:
                    {
                        pointsCount = 3;
                        break;
                    }
                default:
                    break;
            }
            var points = pointsCount > 0 ? new Point[pointsCount] : Array.Empty<Point>();
            for (int j = 0; j < pointsCount; j++)
            {
                points[j] = new()
                {
                    X = u3dReader.ReadF32(),
                    Y = u3dReader.ReadF32(),
                };
            }
            glyphCommands.Add(new GlyphCommand()
            {
                CommandType = commandType,
                Points = points,
            });
        }

        var glyphTransformation = u3dReader.ReadMatrix();
        return new TwoDGlyphModifier()
        {
            Name = name,
            ChainIndex = chainIndex,
            GlyphAttributes = glyphAttributes,
            GlyphCommands = glyphCommands,
            GlyphTransformation = glyphTransformation,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not TwoDGlyphModifier twoDGlyphModifier)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(TwoDGlyphModifier)}");
        }
        u3dWriter.WriteString(twoDGlyphModifier.Name);
        u3dWriter.WriteU32(twoDGlyphModifier.ChainIndex);
        u3dWriter.WriteU32(twoDGlyphModifier.GlyphAttributes);
        u3dWriter.WriteU32((UInt32)twoDGlyphModifier.GlyphCommands.Count);

        foreach (var glyphCommand in twoDGlyphModifier.GlyphCommands)
        {
            u3dWriter.WriteU32((UInt32)glyphCommand.CommandType);
            var pointsCount = 0;

            switch (glyphCommand.CommandType)
            {
                case GlyphCommandType.EndGlyph:
                case GlyphCommandType.MoveTo:
                case GlyphCommandType.LineTo:
                    {
                        pointsCount = 1;
                        break;
                    }
                case GlyphCommandType.CurveTo:
                    {
                        pointsCount = 3;
                        break;
                    }
                default:
                    break;
            }
            for (int i = 0; i < pointsCount; i++)
            {
                u3dWriter.WriteF32(glyphCommand.Points[i].X);
                u3dWriter.WriteF32(glyphCommand.Points[i].Y);
            }
        }
        u3dWriter.WriteMatrix(twoDGlyphModifier.GlyphTransformation);
    }
}
