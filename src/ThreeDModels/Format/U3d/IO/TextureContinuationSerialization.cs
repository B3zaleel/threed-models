using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public class TextureContinuationSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var textureName = u3dReader.ReadString();
        var imageIndex = u3dReader.ReadU32();
        var remainingBytesCount = (uint)u3dReader.GetPosition() - u3dReader.GetBlockLength();
        var imageData = u3dReader.ReadU8s(remainingBytesCount);

        return new TextureContinuation()
        {
            TextureName = textureName,
            ImageIndex = imageIndex,
            ImageData = imageData,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not TextureContinuation textureContinuation)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(TextureContinuation)}");
        }
        u3dWriter.WriteString(textureContinuation.TextureName);
        u3dWriter.WriteU32(textureContinuation.ImageIndex);
        u3dWriter.WriteU8s(textureContinuation.ImageData);
    }
}
