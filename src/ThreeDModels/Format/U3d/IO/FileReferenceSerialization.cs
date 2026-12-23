using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class FileReferenceSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var scopeName = u3dReader.ReadString();
        var attributes = u3dReader.ReadU32();
        BoundingSphere? boundingSphere = null;
        BoundingBox? axisAlignedBoundingBox = null;

        if ((attributes & (uint)Attributes.BoundingSphere) == (uint)Attributes.BoundingSphere)
        {
            var center = new Point3D()
            {
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32(),
            };
            var radius = u3dReader.ReadF32();
            boundingSphere = new BoundingSphere()
            {
                Center = center,
                Radius = radius,
            };
        }
        if ((attributes & (uint)Attributes.AxisAlignedBoundingBox) == (uint)Attributes.AxisAlignedBoundingBox)
        {
            var min = new Point3D()
            {
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32(),
            };
            var max = new Point3D()
            {
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32(),
            };
            axisAlignedBoundingBox = new BoundingBox()
            {
                Min = min,
                Max = max,
            };
        }

        var urlCount = u3dReader.ReadU32();
        var urls = new List<string>((int)urlCount);
        for (int i = 0; i < urlCount; i++)
        {
            urls.Add(u3dReader.ReadString());
        }

        var filterCount = u3dReader.ReadU32();
        var filters = new List<Filter>((int)filterCount);
        for (int i = 0; i < filterCount; i++)
        {
            var filterType = u3dReader.ReadU8();
            string objectName = string.Empty;
            uint objectType = 0;

            if ((filterType & (byte)FilterType.ObjectName) == (byte)FilterType.ObjectName)
            {
                objectName = u3dReader.ReadString();
            }
            if ((filterType & (byte)FilterType.ObjectType) == (byte)FilterType.ObjectType)
            {
                objectType = u3dReader.ReadU32();
            }
            filters.Add(new Filter()
            {
                Type = (FilterType)filterType,
                ObjectName = objectName,
                ObjectType = objectType,
            });
        }
        var nameCollisionPolicy = (NameCollisionPolicy)u3dReader.ReadU8();
        var worldAliasName = u3dReader.ReadString();

        return new FileReference()
        {
            ScopeName = scopeName,
            Attributes = attributes,
            BoundingSphere = boundingSphere,
            AxisAlignedBoundingBox = axisAlignedBoundingBox,
            Urls = urls,
            Filters = filters,
            NameCollisionPolicy = nameCollisionPolicy,
            WorldAliasName = worldAliasName,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not FileReference fileReference)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(FileReference)}");
        }
        u3dWriter.WriteString(fileReference.ScopeName);
        u3dWriter.WriteU32(fileReference.Attributes);
        if ((fileReference.Attributes & (uint)Attributes.BoundingSphere) == (uint)Attributes.BoundingSphere)
        {
            u3dWriter.WriteF32(fileReference.BoundingSphere!.Center.X);
            u3dWriter.WriteF32(fileReference.BoundingSphere.Center.Y);
            u3dWriter.WriteF32(fileReference.BoundingSphere.Center.Z);
            u3dWriter.WriteF32(fileReference.BoundingSphere.Radius);
        }
        if ((fileReference.Attributes & (uint)Attributes.AxisAlignedBoundingBox) == (uint)Attributes.AxisAlignedBoundingBox)
        {
            u3dWriter.WriteF32(fileReference.AxisAlignedBoundingBox!.Min.X);
            u3dWriter.WriteF32(fileReference.AxisAlignedBoundingBox.Min.Y);
            u3dWriter.WriteF32(fileReference.AxisAlignedBoundingBox.Min.Z);
            u3dWriter.WriteF32(fileReference.AxisAlignedBoundingBox.Max.X);
            u3dWriter.WriteF32(fileReference.AxisAlignedBoundingBox.Max.Y);
            u3dWriter.WriteF32(fileReference.AxisAlignedBoundingBox.Max.Z);
        }
        u3dWriter.WriteU32((uint)fileReference.Urls.Count);
        foreach (var url in fileReference.Urls)
        {
            u3dWriter.WriteString(url);
        }
        u3dWriter.WriteU32((uint)fileReference.Filters.Count);
        foreach (var filter in fileReference.Filters)
        {
            u3dWriter.WriteU8((byte)filter.Type);
            if (((byte)filter.Type & (byte)FilterType.ObjectName) == (byte)FilterType.ObjectName)
            {
                u3dWriter.WriteString(filter.ObjectName);
            }
            if (((byte)filter.Type & (byte)FilterType.ObjectType) == (byte)FilterType.ObjectType)
            {
                u3dWriter.WriteU8((byte)filter.ObjectType);
            }
        }
        u3dWriter.WriteU8((byte)fileReference.NameCollisionPolicy);
        u3dWriter.WriteString(fileReference.WorldAliasName);
    }
}
