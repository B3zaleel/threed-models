using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public class PriorityUpdateSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var newPriority = u3dReader.ReadU32();

        return new PriorityUpdate()
        {
            NewPriority = newPriority,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not PriorityUpdate priorityUpdate)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(PriorityUpdate)}");
        }
        u3dWriter.WriteU32(priorityUpdate.NewPriority);
    }
}
