using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class ModifierChainSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var type = (ModifierChainType)u3dReader.ReadU32();
        var attributes = u3dReader.ReadU32();
        BoundingSphere? boundingSphere = null;
        BoundingBox? axisAlignedBoundingBox = null;

        if ((attributes & Enums.Attributes.BoundingSphere) == Enums.Attributes.BoundingSphere)
        {
            var center = new Point3D()
            {
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32()
            };
            var radius = u3dReader.ReadF32();
            boundingSphere = new BoundingSphere()
            {
                Center = center,
                Radius = radius,
            };
        }
        if ((attributes & Enums.Attributes.AxisAlignedBoundingBox) == Enums.Attributes.AxisAlignedBoundingBox)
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
        u3dReader.SkipPadding();
        uint modifierCount = u3dReader.ReadU32();
        var modifierDeclarationBlocks = new List<DataBlock>((int)modifierCount);

        for (int i = 0; i < modifierCount; i++)
        {
            var modifierContext = u3dContext.WithDataBlock(new ModifierChain
            {
                Name = name,
                Type = type,
                Attributes = attributes,
                BoundingSphere = boundingSphere,
                AxisAlignedBoundingBox = axisAlignedBoundingBox,
                ModifierDeclarationBlocks = modifierDeclarationBlocks
            });
            var modifierDeclarationBlock = u3dReader.ReadBlock(modifierContext);
            if (modifierDeclarationBlock is not null)
            {
                modifierDeclarationBlocks.Add(modifierDeclarationBlock);
            }
        }

        var modifierChain = new ModifierChain
        {
            Name = name,
            Type = type,
            Attributes = attributes,
            BoundingSphere = boundingSphere,
            AxisAlignedBoundingBox = axisAlignedBoundingBox,
            ModifierDeclarationBlocks = modifierDeclarationBlocks
        };
        return modifierChain;
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not ModifierChain modifierChain)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(ModifierChain)}");
        }
        u3dWriter.WriteString(modifierChain.Name);
        u3dWriter.WriteU32((uint)modifierChain.Type);
        u3dWriter.WriteU32(modifierChain.Attributes);

        if ((modifierChain.Attributes & Enums.Attributes.BoundingSphere) == Enums.Attributes.BoundingSphere)
        {
            u3dWriter.WriteF32(modifierChain.BoundingSphere!.Center.X);
            u3dWriter.WriteF32(modifierChain.BoundingSphere.Center.Y);
            u3dWriter.WriteF32(modifierChain.BoundingSphere.Center.Z);
            u3dWriter.WriteF32(modifierChain.BoundingSphere.Radius);
        }
        if ((modifierChain.Attributes & Enums.Attributes.AxisAlignedBoundingBox) == Enums.Attributes.AxisAlignedBoundingBox)
        {
            u3dWriter.WriteF32(modifierChain.AxisAlignedBoundingBox!.Min.X);
            u3dWriter.WriteF32(modifierChain.AxisAlignedBoundingBox.Min.Y);
            u3dWriter.WriteF32(modifierChain.AxisAlignedBoundingBox.Min.Z);
            u3dWriter.WriteF32(modifierChain.AxisAlignedBoundingBox.Max.X);
            u3dWriter.WriteF32(modifierChain.AxisAlignedBoundingBox.Max.Y);
            u3dWriter.WriteF32(modifierChain.AxisAlignedBoundingBox.Max.Z);
        }
        u3dWriter.InsertPadding();
        u3dWriter.WriteU32((uint)modifierChain.ModifierDeclarationBlocks.Count);
        foreach (var modifierDeclarationBlock in modifierChain.ModifierDeclarationBlocks)
        {
            u3dWriter.WriteBlock(modifierDeclarationBlock);
        }
    }
}
