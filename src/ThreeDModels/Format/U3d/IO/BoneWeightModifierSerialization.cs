using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class BoneWeightModifierSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var attributes = u3dReader.ReadU32();
        var boneWeightInverseQuant = u3dReader.ReadF32();
        var positionCount = u3dReader.ReadU32();
        var positionBoneWeights = new List<PositionBoneWeight>((int)positionCount);

        for (int i = 0; i < positionCount; i++)
        {
            var boneWeightCount = u3dReader.ReadCompressedU32(Context.BoneWeightCount, false);
            if (boneWeightCount == 0)
            {
                continue;
            }
            var boneIndexes = new List<UInt32>((int)boneWeightCount);
            var quantizedBoneWeightCount = boneWeightCount > 1 ? boneWeightCount : 0;
            var boneWeights = new List<float>((int)quantizedBoneWeightCount);

            for (int j = 0; j < boneWeightCount; j++)
            {
                boneIndexes.Add(u3dReader.ReadCompressedU32(Context.BoneWeightBoneIndex, false));
            }
            var boneWeightsSum = 0f;
            for (int j = 0; j < (boneWeightCount - 1); j++)
            {
                var boneWeight = u3dReader.ReadCompressedU32(Context.BoneWeightBoneWeight, false) * boneWeightInverseQuant;
                boneWeights.Add(boneWeight);
                boneWeightsSum += boneWeight;
            }
            boneWeights.Add(1f - boneWeightsSum);

            positionBoneWeights.Add(new PositionBoneWeight()
            {
                BoneIndexes = boneIndexes,
                BoneWeights = boneWeights,
            });
        }

        return new BoneWeightModifier()
        {
            Name = name,
            ChainIndex = chainIndex,
            Attributes = attributes,
            BoneWeightInverseQuant = boneWeightInverseQuant,
            PositionBoneWeights = positionBoneWeights,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not BoneWeightModifier boneWeightModifier)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(BoneWeightModifier)}");
        }
        u3dWriter.WriteString(boneWeightModifier.Name);
        u3dWriter.WriteU32(boneWeightModifier.ChainIndex);
        u3dWriter.WriteU32(boneWeightModifier.Attributes);
        u3dWriter.WriteF32(boneWeightModifier.BoneWeightInverseQuant);
        u3dWriter.WriteU32((UInt32)boneWeightModifier.PositionBoneWeights.Count);
        foreach (var positionBoneWeight in boneWeightModifier.PositionBoneWeights)
        {
            u3dWriter.WriteCompressedU32((UInt32)positionBoneWeight.BoneWeights.Count, Context.BoneWeightCount, false);
            if (positionBoneWeight.BoneWeights.Count == 0)
            {
                continue;
            }
            for (int j = 0; j < positionBoneWeight.BoneWeights.Count; j++)
            {
                u3dWriter.WriteCompressedU32(positionBoneWeight.BoneIndexes[j], Context.BoneWeightBoneIndex, false);
            }
            for (int j = 0; j < (positionBoneWeight.BoneWeights.Count - 1); j++)
            {
                u3dWriter.WriteCompressedU32((UInt32)(positionBoneWeight.BoneWeights[j] / boneWeightModifier.BoneWeightInverseQuant), Context.BoneWeightBoneWeight, false);
            }
        }
    }
}
