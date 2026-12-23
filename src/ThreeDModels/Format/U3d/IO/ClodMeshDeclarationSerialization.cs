using System.Numerics;
using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class ClodMeshDeclarationSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var attributes = u3dReader.ReadU32();
        var faceCount = u3dReader.ReadU32();
        var positionCount = u3dReader.ReadU32();
        var normalCount = u3dReader.ReadU32();
        var diffuseColorCount = u3dReader.ReadU32();
        var specularColorCount = u3dReader.ReadU32();
        var textureCoordinateCount = u3dReader.ReadU32();
        var shadingCount = u3dReader.ReadU32();
        var shadingDescriptions = new List<ShadingDescription>((int)shadingCount);

        for (int i = 0; i < shadingCount; i++)
        {
            var shadingAttributes = u3dReader.ReadU32();
            var textureLayerCount = u3dReader.ReadU32();
            var textureCoordinateDimensions = new uint[textureLayerCount];
            for (int j = 0; j < textureLayerCount; j++)
            {
                textureCoordinateDimensions[j] = u3dReader.ReadU32();
            }
            var originalShadingID = u3dReader.ReadU32();
            shadingDescriptions.Add(new ShadingDescription()
            {
                Attributes = shadingAttributes,
                TextureCoordinateDimensions = textureCoordinateDimensions,
                OriginalShadingID = originalShadingID,
            });
        }
        var maxMeshDescription = new MeshDescription()
        {
            Attributes = attributes,
            FaceCount = faceCount,
            PositionCount = positionCount,
            NormalCount = normalCount,
            DiffuseColorCount = diffuseColorCount,
            SpecularColorCount = specularColorCount,
            TextureCoordinateCount = textureCoordinateCount,
            ShadingDescriptions = shadingDescriptions,
        };
        var description = new ClodDescription()
        {
            MinimumResolution = u3dReader.ReadU32(),
            FinalMaximumResolution = u3dReader.ReadU32(),
        };
        var resourceDescription = new ResourceDescription()
        {
            QualityFactors = new QualityFactors()
            {
                Position = u3dReader.ReadU32(),
                Normal = u3dReader.ReadU32(),
                TextureCoordinate = u3dReader.ReadU32(),
            },
            InverseQuantization = new InverseQuantization()
            {
                Position = u3dReader.ReadF32(),
                Normal = u3dReader.ReadF32(),
                TextureCoordinate = u3dReader.ReadF32(),
                DiffuseColor = u3dReader.ReadF32(),
                SpecularColor = u3dReader.ReadF32(),
            },
            ResourceParameters = new ResourceParameters()
            {
                NormalCrease = u3dReader.ReadF32(),
                NormalUpdate = u3dReader.ReadF32(),
                NormalTolerance = u3dReader.ReadF32(),
            },
        };
        var boneCount = u3dReader.ReadU32();
        var bones = new List<Bone>((int)boneCount);
        for (int i = 0; i < boneCount; i++)
        {
            var boneName = u3dReader.ReadString();
            var parentBoneName = u3dReader.ReadString();
            var boneAttributes = u3dReader.ReadU32();
            var length = u3dReader.ReadF32();
            var displacement = new Vector3()
            {
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32(),
            };
            var orientation = new Quaternion()
            {
                W = u3dReader.ReadF32(),
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32(),
            };
            uint linkCount = 0;
            float linkLength = 0;
            Joint? startJoint = null;
            Joint? endJoint = null;
            if ((boneAttributes & BoneAttributes.IsBoneLinkCountAndLinkLengthPresent) == BoneAttributes.IsBoneLinkCountAndLinkLengthPresent)
            {
                linkCount = u3dReader.ReadU32();
                linkLength = u3dReader.ReadF32();
            }

            if ((boneAttributes & BoneAttributes.IsBoneStartJointAndEndJointPresent) == BoneAttributes.IsBoneStartJointAndEndJointPresent)
            {
                startJoint = new Joint()
                {
                    CenterU = u3dReader.ReadF32(),
                    CenterV = u3dReader.ReadF32(),
                    ScaleU = u3dReader.ReadF32(),
                    ScaleV = u3dReader.ReadF32()
                };
                endJoint = new Joint()
                {
                    CenterU = u3dReader.ReadF32(),
                    CenterV = u3dReader.ReadF32(),
                    ScaleU = u3dReader.ReadF32(),
                    ScaleV = u3dReader.ReadF32()
                };
            }

            var rotationConstraints = new Constraint()
            {
                XMax = u3dReader.ReadF32(),
                XMin = u3dReader.ReadF32(),
                YMax = u3dReader.ReadF32(),
                YMin = u3dReader.ReadF32(),
                ZMax = u3dReader.ReadF32(),
                ZMin = u3dReader.ReadF32()
            };

            bones.Add(new Bone()
            {
                Name = boneName,
                ParentBoneName = parentBoneName,
                Attributes = boneAttributes,
                Length = length,
                Displacement = displacement,
                Orientation = orientation,
                LinkCount = linkCount,
                LinkLength = linkLength,
                StartJoint = startJoint,
                EndJoint = endJoint,
                RotationConstraints = rotationConstraints,
            });
        }

        return new ClodMeshDeclaration()
        {
            Name = name,
            ChainIndex = chainIndex,
            MaxMeshDescription = maxMeshDescription,
            Description = description,
            ResourceDescription = resourceDescription,
            SkeletonDescription = bones,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not ClodMeshDeclaration clodMeshDeclaration)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(ClodMeshDeclaration)}");
        }
        u3dWriter.WriteString(clodMeshDeclaration.Name);
        u3dWriter.WriteU32(clodMeshDeclaration.ChainIndex);
        u3dWriter.WriteU32(clodMeshDeclaration.MaxMeshDescription.Attributes);
        u3dWriter.WriteU32(clodMeshDeclaration.MaxMeshDescription.FaceCount);
        u3dWriter.WriteU32(clodMeshDeclaration.MaxMeshDescription.PositionCount);
        u3dWriter.WriteU32(clodMeshDeclaration.MaxMeshDescription.NormalCount);
        u3dWriter.WriteU32(clodMeshDeclaration.MaxMeshDescription.DiffuseColorCount);
        u3dWriter.WriteU32(clodMeshDeclaration.MaxMeshDescription.SpecularColorCount);
        u3dWriter.WriteU32(clodMeshDeclaration.MaxMeshDescription.TextureCoordinateCount);
        u3dWriter.WriteU32((UInt32)clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions.Count);
        foreach (var shadingDescription in clodMeshDeclaration.MaxMeshDescription.ShadingDescriptions)
        {
            u3dWriter.WriteU32(shadingDescription.Attributes);
            u3dWriter.WriteU32((UInt32)shadingDescription.TextureCoordinateDimensions.Length);
            foreach (var textureCoordinateDimension in shadingDescription.TextureCoordinateDimensions)
            {
                u3dWriter.WriteU32(textureCoordinateDimension);
            }
            u3dWriter.WriteU32(shadingDescription.OriginalShadingID);
        }
        u3dWriter.WriteU32(clodMeshDeclaration.Description.MinimumResolution);
        u3dWriter.WriteU32(clodMeshDeclaration.Description.FinalMaximumResolution);
        u3dWriter.WriteU32(clodMeshDeclaration.ResourceDescription.QualityFactors.Position);
        u3dWriter.WriteU32(clodMeshDeclaration.ResourceDescription.QualityFactors.Normal);
        u3dWriter.WriteU32(clodMeshDeclaration.ResourceDescription.QualityFactors.TextureCoordinate);
        u3dWriter.WriteF32(clodMeshDeclaration.ResourceDescription.InverseQuantization.Position);
        u3dWriter.WriteF32(clodMeshDeclaration.ResourceDescription.InverseQuantization.Normal);
        u3dWriter.WriteF32(clodMeshDeclaration.ResourceDescription.InverseQuantization.TextureCoordinate);
        u3dWriter.WriteF32(clodMeshDeclaration.ResourceDescription.InverseQuantization.DiffuseColor);
        u3dWriter.WriteF32(clodMeshDeclaration.ResourceDescription.InverseQuantization.SpecularColor);
        u3dWriter.WriteF32(clodMeshDeclaration.ResourceDescription.ResourceParameters.NormalCrease);
        u3dWriter.WriteF32(clodMeshDeclaration.ResourceDescription.ResourceParameters.NormalUpdate);
        u3dWriter.WriteF32(clodMeshDeclaration.ResourceDescription.ResourceParameters.NormalTolerance);
        u3dWriter.WriteU32((UInt32)clodMeshDeclaration.SkeletonDescription.Count);
        foreach (var skeletonDescription in clodMeshDeclaration.SkeletonDescription)
        {
            u3dWriter.WriteString(skeletonDescription.Name);
            u3dWriter.WriteString(skeletonDescription.ParentBoneName);
            u3dWriter.WriteU32(skeletonDescription.Attributes);
            u3dWriter.WriteF32(skeletonDescription.Length);
            u3dWriter.WriteF32(skeletonDescription.Displacement.X);
            u3dWriter.WriteF32(skeletonDescription.Displacement.Y);
            u3dWriter.WriteF32(skeletonDescription.Displacement.Z);
            u3dWriter.WriteF32(skeletonDescription.Orientation.W);
            u3dWriter.WriteF32(skeletonDescription.Orientation.X);
            u3dWriter.WriteF32(skeletonDescription.Orientation.Y);
            u3dWriter.WriteF32(skeletonDescription.Orientation.Z);
            if ((skeletonDescription.Attributes & BoneAttributes.IsBoneLinkCountAndLinkLengthPresent) == BoneAttributes.IsBoneLinkCountAndLinkLengthPresent)
            {
                u3dWriter.WriteU32(skeletonDescription.LinkCount);
                u3dWriter.WriteF32(skeletonDescription.LinkLength);
            }
            if ((skeletonDescription.Attributes & BoneAttributes.IsBoneStartJointAndEndJointPresent) == BoneAttributes.IsBoneStartJointAndEndJointPresent)
            {
                u3dWriter.WriteF32(skeletonDescription.StartJoint!.CenterU);
                u3dWriter.WriteF32(skeletonDescription.StartJoint.CenterV);
                u3dWriter.WriteF32(skeletonDescription.StartJoint.ScaleU);
                u3dWriter.WriteF32(skeletonDescription.StartJoint.ScaleV);
                u3dWriter.WriteF32(skeletonDescription.EndJoint!.CenterU);
                u3dWriter.WriteF32(skeletonDescription.EndJoint.CenterV);
                u3dWriter.WriteF32(skeletonDescription.EndJoint.ScaleU);
                u3dWriter.WriteF32(skeletonDescription.EndJoint.ScaleV);
            }
            u3dWriter.WriteF32(skeletonDescription.RotationConstraints.XMax);
            u3dWriter.WriteF32(skeletonDescription.RotationConstraints.XMin);
            u3dWriter.WriteF32(skeletonDescription.RotationConstraints.YMax);
            u3dWriter.WriteF32(skeletonDescription.RotationConstraints.YMin);
            u3dWriter.WriteF32(skeletonDescription.RotationConstraints.ZMax);
            u3dWriter.WriteF32(skeletonDescription.RotationConstraints.ZMin);
        }
    }
}
