using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.IO;

public class LightNodeSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var parentNodeData = new List<NodeReference>();
        var parentNodeCount = u3dReader.ReadU32();

        for (int i = 0; i < parentNodeCount; i++)
        {
            var nodeName = u3dReader.ReadString();
            var transformation = u3dReader.ReadMatrix();

            parentNodeData.Add(new NodeReference()
            {
                Name = nodeName,
                Transformation = transformation,
            });
        }
        var lightResourceName = u3dReader.ReadString();

        return new LightNode()
        {
            Name = name,
            ParentNodeData = parentNodeData,
            LightResourceName = lightResourceName,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not LightNode lightNode)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(LightNode)}");
        }
        u3dWriter.WriteString(lightNode.Name);
        u3dWriter.WriteU32((UInt32)lightNode.ParentNodeData.Count);
        foreach (var parentNode in lightNode.ParentNodeData)
        {
            u3dWriter.WriteString(parentNode.Name);
            u3dWriter.WriteMatrix(parentNode.Transformation);
        }
        u3dWriter.WriteString(lightNode.LightResourceName);
    }
}
