using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.IO;

public class TextureDeclarationSerialization
{
    const ushort _aT_DEFAULT = 0x0000;
    const ushort _aT_EXTERNAL_CONT_IMAGE_FILE_REF = 0x0001;

    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var textureImage = new TextureImageFormat()
        {
            Height = u3dReader.ReadU32(),
            Width = u3dReader.ReadU32(),
            Type = u3dReader.ReadU8()
        };
        var continuationImageCount = u3dReader.ReadU32();
        var continuationImages = new List<ContinuationImageFormat>((int)continuationImageCount);

        for (int i = 0; i < continuationImageCount; i++)
        {
            var compressionType = u3dReader.ReadU8();
            var textureImageChannels = u3dReader.ReadU8();
            var attributes = u3dReader.ReadU16();
            uint imageDataByteCount = 0;
            var imageUrls = Array.Empty<string>();

            if (attributes == _aT_DEFAULT)
            {
                imageDataByteCount = u3dReader.ReadU32();
            }
            else if (attributes == _aT_EXTERNAL_CONT_IMAGE_FILE_REF)
            {
                uint imageURLsCount = u3dReader.ReadU32();
                imageUrls = new string[imageURLsCount];
                for (int j = 0; j < imageURLsCount; j++)
                {
                    imageUrls[j] = u3dReader.ReadString();
                }
            }

            continuationImages.Add(new ContinuationImageFormat()
            {
                CompressionType = compressionType,
                TextureImageChannels = textureImageChannels,
                Attributes = attributes,
                ImageDataByteCount = imageDataByteCount,
                ImageUrls = imageUrls,
            });
        }

        return new TextureDeclaration()
        {
            Name = name,
            TextureImage = textureImage,
            ContinuationImages = continuationImages,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not TextureDeclaration textureDeclaration)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(TextureDeclaration)}");
        }
        u3dWriter.WriteString(textureDeclaration.Name);
        u3dWriter.WriteU32(textureDeclaration.TextureImage.Height);
        u3dWriter.WriteU32(textureDeclaration.TextureImage.Width);
        u3dWriter.WriteU8(textureDeclaration.TextureImage.Type);
        u3dWriter.WriteU32((UInt32)textureDeclaration.ContinuationImages.Count);

        foreach (var continuationImage in textureDeclaration.ContinuationImages)
        {
            u3dWriter.WriteU8(continuationImage.CompressionType);
            u3dWriter.WriteU8(continuationImage.TextureImageChannels);
            u3dWriter.WriteU16(continuationImage.Attributes);

            if (continuationImage.Attributes == _aT_DEFAULT)
            {
                u3dWriter.WriteU32(continuationImage.ImageDataByteCount);
            }
            else if (continuationImage.Attributes == _aT_EXTERNAL_CONT_IMAGE_FILE_REF)
            {
                u3dWriter.WriteU32((UInt32)continuationImage.ImageUrls.Length);
                foreach (var imageUrl in continuationImage.ImageUrls)
                {
                    u3dWriter.WriteString(imageUrl);
                }
            }
        }
    }
}
