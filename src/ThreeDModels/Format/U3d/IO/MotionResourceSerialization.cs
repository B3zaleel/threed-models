using System.Numerics;
using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class MotionResourceSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var trackCount = u3dReader.ReadU32();
        var timeInverseQuant = u3dReader.ReadF32();
        var rotationInverseQuant = u3dReader.ReadF32();
        var motionTracks = new List<MotionTrack>((int)trackCount);

        for (int i = 0; i < trackCount; i++)
        {
            var trackName = u3dReader.ReadString();
            var keyframesCount = u3dReader.ReadU32();
            var displacementInverseQuant = u3dReader.ReadF32();
            var scaleInverseQuant = u3dReader.ReadF32();
            var keyframes = new List<KeyFrame>((int)keyframesCount);
            var predictedKeyFrame = new KeyFrame()
            {
                Time = 0,
                Displacement = [0, 0, 0],
                Rotation = [0, 0, 0, 0],
                Scale = [1, 1, 1],
            };

            for (int j = 0; j < keyframesCount; j++)
            {
                float time;
                float[] displacement = new float[3];
                float[] rotation = new float[4];
                float[] scale = new float[3];

                if (j == 0 || j == keyframesCount - 1)
                {
                    // read unquantized values
                    time = u3dReader.ReadF32() + predictedKeyFrame.Time;
                    displacement[0] = u3dReader.ReadF32() + predictedKeyFrame.Displacement[0];
                    displacement[1] = u3dReader.ReadF32() + predictedKeyFrame.Displacement[1];
                    displacement[2] = u3dReader.ReadF32() + predictedKeyFrame.Displacement[2];
                    rotation[0] = u3dReader.ReadF32();
                    rotation[1] = u3dReader.ReadF32();
                    rotation[2] = u3dReader.ReadF32();
                    rotation[3] = u3dReader.ReadF32();
                    scale[0] = u3dReader.ReadF32() + predictedKeyFrame.Scale[0];
                    scale[1] = u3dReader.ReadF32() + predictedKeyFrame.Scale[1];
                    scale[2] = u3dReader.ReadF32() + predictedKeyFrame.Scale[2];
                }
                else
                {
                    var timeSign = u3dReader.ReadCompressedU8(Context.MotionSignTime, false);
                    var timeDifferential = u3dReader.ReadCompressedU32(Context.MotionDiffTime, false);
                    time = Constants.InverseQuant(
                        prediction: predictedKeyFrame.Time,
                        sign: timeSign & 0x01,
                        difference: timeDifferential,
                        factor: timeInverseQuant
                    );
                    var displacementSign = u3dReader.ReadCompressedU8(Context.MotionSignDisplacement, false);
                    var displacementDifferentials = new uint[3] {
                        u3dReader.ReadCompressedU32(Context.MotionDiffDisplacement, false),
                        u3dReader.ReadCompressedU32(Context.MotionDiffDisplacement, false),
                        u3dReader.ReadCompressedU32(Context.MotionDiffDisplacement, false),
                    };
                    displacement[0] = Constants.InverseQuant(
                        prediction: predictedKeyFrame.Displacement[0],
                        sign: displacementSign & 0x01,
                        difference: displacementDifferentials[0],
                        factor: displacementInverseQuant
                    );
                    displacement[1] = Constants.InverseQuant(
                        prediction: predictedKeyFrame.Displacement[1],
                        sign: (displacementSign & 0x02) >> 1,
                        difference: displacementDifferentials[1],
                        factor: displacementInverseQuant
                    );
                    displacement[2] = Constants.InverseQuant(
                        prediction: predictedKeyFrame.Displacement[2],
                        sign: (displacementSign & 0x04) >> 2,
                        difference: displacementDifferentials[2],
                        factor: displacementInverseQuant
                    );
                    var rotationDifferenceSigns = u3dReader.ReadCompressedU8(Context.MotionSignRotation, false);
                    var rotationDifferentials = new uint[3] {
                        u3dReader.ReadCompressedU32(Context.MotionDiffRotation, false),
                        u3dReader.ReadCompressedU32(Context.MotionDiffRotation, false),
                        u3dReader.ReadCompressedU32(Context.MotionDiffRotation, false),
                    };
                    rotation[1] = Constants.InverseQuant(
                        prediction: 0,
                        sign: (rotationDifferenceSigns & 0x02) >> 1,
                        difference: rotationDifferentials[0],
                        factor: rotationInverseQuant
                    );
                    rotation[2] = Constants.InverseQuant(
                        prediction: 0,
                        sign: (rotationDifferenceSigns & 0x04) >> 2,
                        difference: rotationDifferentials[1],
                        factor: rotationInverseQuant
                    );
                    rotation[3] = Constants.InverseQuant(
                        prediction: 0,
                        sign: (rotationDifferenceSigns & 0x08) >> 3,
                        difference: rotationDifferentials[2],
                        factor: rotationInverseQuant
                    );
                    rotation[0] = (1 - 2 * (rotationDifferenceSigns & 0x01)) * (float)Math.Sqrt(Math.Abs(1 - ((rotation[1] * rotation[1]) + (rotation[2] * rotation[2]) + (rotation[3] * rotation[3]))));
                    var differenceQuart = new Quaternion(new Vector3(rotation[1], rotation[2], rotation[3]), rotation[0]);
                    var predictedQuart = new Quaternion(new Vector3(predictedKeyFrame.Rotation[1], predictedKeyFrame.Rotation[2], predictedKeyFrame.Rotation[3]), predictedKeyFrame.Rotation[0]);
                    var rotationQuart = predictedQuart * differenceQuart;
                    rotation[0] = rotationQuart.W;
                    rotation[1] = rotationQuart.X;
                    rotation[2] = rotationQuart.Y;
                    rotation[3] = rotationQuart.Z;
                    var scaleDifferenceSigns = u3dReader.ReadCompressedU8(Context.MotionSignScale, false);
                    var scaleDifferentials = new uint[3] {
                        u3dReader.ReadCompressedU32(Context.MotionDiffScale, false),
                        u3dReader.ReadCompressedU32(Context.MotionDiffScale, false),
                        u3dReader.ReadCompressedU32(Context.MotionDiffScale, false),
                    };
                    scale[0] = Constants.InverseQuant(
                        prediction: predictedKeyFrame.Scale[0],
                        sign: scaleDifferenceSigns & 0x01,
                        difference: scaleDifferentials[0],
                        factor: scaleInverseQuant
                    );
                    scale[1] = Constants.InverseQuant(
                        prediction: predictedKeyFrame.Scale[1],
                        sign: (scaleDifferenceSigns & 0x02) >> 1,
                        difference: scaleDifferentials[1],
                        factor: scaleInverseQuant
                    );
                    scale[2] = Constants.InverseQuant(
                        prediction: predictedKeyFrame.Scale[2],
                        sign: (scaleDifferenceSigns & 0x04) >> 2,
                        difference: scaleDifferentials[2],
                        factor: scaleInverseQuant
                    );
                }
                keyframes.Add(new KeyFrame()
                {
                    Time = time,
                    Displacement = displacement,
                    Rotation = rotation,
                    Scale = scale,
                });
                predictedKeyFrame = keyframes[j];
            }

            motionTracks.Add(new MotionTrack()
            {
                Name = trackName,
                DisplacementInverseQuant = displacementInverseQuant,
                ScaleInverseQuant = scaleInverseQuant,
                KeyFrames = keyframes,
            });
        }
        return new MotionResource()
        {
            Name = name,
            TimeInverseQuant = timeInverseQuant,
            RotationInverseQuant = rotationInverseQuant,
            MotionTracks = motionTracks,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not MotionResource motionResource)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(MotionResource)}");
        }
        u3dWriter.WriteString(motionResource.Name);
        u3dWriter.WriteU32((uint)motionResource.MotionTracks.Count);
        u3dWriter.WriteF32(motionResource.TimeInverseQuant);
        u3dWriter.WriteF32(motionResource.RotationInverseQuant);
        foreach (var motionTrack in motionResource.MotionTracks)
        {
            u3dWriter.WriteString(motionTrack.Name);
            u3dWriter.WriteU32((uint)motionTrack.KeyFrames.Count);
            u3dWriter.WriteF32(motionTrack.DisplacementInverseQuant);
            u3dWriter.WriteF32(motionTrack.ScaleInverseQuant);
            var predictedKeyFrame = new KeyFrame()
            {
                Time = 0,
                Displacement = [0, 0, 0],
                Rotation = [0, 0, 0, 0],
                Scale = [1, 1, 1],
            };

            for (int i = 0; i < motionTrack.KeyFrames.Count; i++)
            {
                if (i == 0 || i == motionTrack.KeyFrames.Count - 1)
                {
                    // write unquantized values
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Time - predictedKeyFrame.Time);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Displacement[0] - predictedKeyFrame.Displacement[0]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Displacement[1] - predictedKeyFrame.Displacement[1]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Displacement[2] - predictedKeyFrame.Displacement[2]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Rotation[0]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Rotation[1]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Rotation[2]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Rotation[3]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Scale[0] - predictedKeyFrame.Scale[0]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Scale[1] - predictedKeyFrame.Scale[1]);
                    u3dWriter.WriteF32(motionTrack.KeyFrames[i].Scale[2] - predictedKeyFrame.Scale[2]);
                }
                else
                {
                    var timeDifferential = Constants.Quantize(
                        prediction: predictedKeyFrame.Time,
                        value: motionTrack.KeyFrames[i].Time,
                        factor: motionResource.TimeInverseQuant
                    );
                    u3dWriter.WriteCompressedU8(Context.MotionSignTime, (byte)(motionTrack.KeyFrames[i].Time > 0 ? 0 : 0b1u), false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffTime, timeDifferential, false);
                    // displacement
                    var displacementXDifferential = Constants.Quantize(
                        prediction: predictedKeyFrame.Displacement[0],
                        value: motionTrack.KeyFrames[i].Displacement[0],
                        factor: motionTrack.DisplacementInverseQuant
                    );
                    var displacementYDifferential = Constants.Quantize(
                        prediction: predictedKeyFrame.Displacement[1],
                        value: motionTrack.KeyFrames[i].Displacement[1],
                        factor: motionTrack.DisplacementInverseQuant
                    );
                    var displacementZDifferential = Constants.Quantize(
                        prediction: predictedKeyFrame.Displacement[2],
                        value: motionTrack.KeyFrames[i].Displacement[2],
                        factor: motionTrack.DisplacementInverseQuant
                    );
                    u3dWriter.WriteCompressedU8(Context.MotionSignDisplacement,
                        (byte)((motionTrack.KeyFrames[i].Displacement[0] > 0 ? 0u : 0b1u) |
                        (motionTrack.KeyFrames[i].Displacement[1] > 0 ? 0u : 0b10u) |
                        (motionTrack.KeyFrames[i].Displacement[2] > 0 ? 0u : 0b100u)), false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffDisplacement, displacementXDifferential, false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffDisplacement, displacementYDifferential, false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffDisplacement, displacementZDifferential, false);
                    // rotation
                    var rotationQuart = new Quaternion(new Vector3(motionTrack.KeyFrames[i].Rotation[1], motionTrack.KeyFrames[i].Rotation[2], motionTrack.KeyFrames[i].Rotation[3]), motionTrack.KeyFrames[i].Rotation[0]);
                    var predictedQuart = new Quaternion(new Vector3(predictedKeyFrame.Rotation[1], predictedKeyFrame.Rotation[2], predictedKeyFrame.Rotation[3]), predictedKeyFrame.Rotation[0]);
                    var differenceQuart = rotationQuart / predictedQuart;
                    var rotationXDifferential = Constants.Quantize(
                        prediction: 0,
                        value: differenceQuart.X,
                        factor: motionResource.RotationInverseQuant
                    );
                    var rotationYDifferential = Constants.Quantize(
                        prediction: 0,
                        value: differenceQuart.Y,
                        factor: motionResource.RotationInverseQuant
                    );
                    var rotationZDifferential = Constants.Quantize(
                        prediction: 0,
                        value: differenceQuart.Z,
                        factor: motionResource.RotationInverseQuant
                    );
                    u3dWriter.WriteCompressedU8(Context.MotionSignRotation,
                        (byte)((motionTrack.KeyFrames[i].Rotation[1] > 0 ? 0u : 0b1u) |
                        (motionTrack.KeyFrames[i].Rotation[2] > 0 ? 0u : 0b10u) |
                        (motionTrack.KeyFrames[i].Rotation[3] > 0 ? 0u : 0b100u)), false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffRotation, rotationXDifferential, false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffRotation, rotationYDifferential, false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffRotation, rotationZDifferential, false);
                    // scale
                    var scaleXDifferential = Constants.Quantize(
                        prediction: predictedKeyFrame.Scale[0],
                        value: motionTrack.KeyFrames[i].Scale[0],
                        factor: motionTrack.ScaleInverseQuant
                    );
                    var scaleYDifferential = Constants.Quantize(
                        prediction: predictedKeyFrame.Scale[1],
                        value: motionTrack.KeyFrames[i].Scale[1],
                        factor: motionTrack.ScaleInverseQuant
                    );
                    var scaleZDifferential = Constants.Quantize(
                        prediction: predictedKeyFrame.Scale[2],
                        value: motionTrack.KeyFrames[i].Scale[2],
                        factor: motionTrack.ScaleInverseQuant
                    );
                    u3dWriter.WriteCompressedU8(Context.MotionSignDisplacement,
                        (byte)((motionTrack.KeyFrames[i].Scale[0] > 0 ? 0u : 0b1u) |
                        (motionTrack.KeyFrames[i].Scale[1] > 0 ? 0u : 0b10u) |
                        (motionTrack.KeyFrames[i].Scale[2] > 0 ? 0u : 0b100u)), false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffScale, scaleXDifferential, false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffScale, scaleYDifferential, false);
                    u3dWriter.WriteCompressedU32(Context.MotionDiffScale, scaleZDifferential, false);
                }
                predictedKeyFrame = motionTrack.KeyFrames[i];
            }
        }
    }
}
