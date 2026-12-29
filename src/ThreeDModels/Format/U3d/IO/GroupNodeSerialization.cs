using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.IO;

public class GroupNodeSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var groupNodeName = u3dReader.ReadString();
        var parentNodeCount = u3dReader.ReadU32();
        var parentNodeData = new List<NodeReference>((int)parentNodeCount);

        for (int i = 0; i < parentNodeCount; i++)
        {
            var nodeName = u3dReader.ReadString();
            var transformation = u3dReader.ReadMatrix();

            parentNodeData.Add(new NodeReference()
            {
                Name = nodeName,
                Transformation = transformation
            });
        }

        return new GroupNode()
        {
            Name = groupNodeName,
            ParentNodeData = parentNodeData,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not GroupNode groupNode)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(GroupNode)}");
        }
        u3dWriter.WriteString(groupNode.Name);
        u3dWriter.WriteU32((UInt32)groupNode.ParentNodeData.Count);

        foreach (var parentNode in groupNode.ParentNodeData)
        {
            u3dWriter.WriteString(parentNode.Name);
            u3dWriter.WriteMatrix(parentNode.Transformation);
        }
    }
}
