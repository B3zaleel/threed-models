using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.IO;

public class AnimationModifierSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var chainIndex = u3dReader.ReadU32();
        var attributes = u3dReader.ReadU32();
        var timeScale = u3dReader.ReadF32();
        uint motionCount = u3dReader.ReadU32();
        var motionInformation = new List<Motion>((int)motionCount);

        for (int i = 0; i < motionCount; i++)
        {
            var motion = new Motion()
            {
                Name = u3dReader.ReadString(),
                Attributes = u3dReader.ReadU32(),
                TimeOffset = u3dReader.ReadF32(),
                TimeScale = u3dReader.ReadF32()
            };
            motionInformation.Add(motion);
        }
        var blendTime = u3dReader.ReadF32();

        return new AnimationModifier()
        {
            Name = name,
            ChainIndex = chainIndex,
            Attributes = attributes,
            TimeScale = timeScale,
            MotionInformation = motionInformation,
            BlendTime = blendTime,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not AnimationModifier animationModifier)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(AnimationModifier)}");
        }
        u3dWriter.WriteString(animationModifier.Name);
        u3dWriter.WriteU32(animationModifier.ChainIndex);
        u3dWriter.WriteU32(animationModifier.Attributes);
        u3dWriter.WriteF32(animationModifier.TimeScale);
        u3dWriter.WriteU32((UInt32)animationModifier.MotionInformation.Count);
        foreach (var motion in animationModifier.MotionInformation)
        {
            u3dWriter.WriteString(motion.Name);
            u3dWriter.WriteU32(motion.Attributes);
            u3dWriter.WriteF32(motion.TimeOffset);
            u3dWriter.WriteF32(motion.TimeScale);
        }
        u3dWriter.WriteF32(animationModifier.BlendTime);
    }
}
