using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.IO;

public class ModelNodeSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var parentNodeCount = u3dReader.ReadU32();
        var parentNodeData = new List<NodeReference>((int)parentNodeCount);

        for (int i = 0; i < parentNodeCount; i++)
        {
            string nodeName = u3dReader.ReadString();
            float[,] nodeTransformation = u3dReader.ReadMatrix();

            parentNodeData.Add(new NodeReference()
            {
                Name = nodeName,
                Transformation = nodeTransformation,
            });
        }
        var resourceName = u3dReader.ReadString();
        var visibility = u3dReader.ReadU32();

        return new ModelNode()
        {
            Name = name,
            ParentNodeData = parentNodeData,
            ModelResourceName = resourceName,
            Visibility = visibility,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not ModelNode modelNode)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(ModelNode)}");
        }
        u3dWriter.WriteString(modelNode.Name);
        u3dWriter.WriteU32((uint)modelNode.ParentNodeData.Count);
        foreach (var parentNode in modelNode.ParentNodeData)
        {
            u3dWriter.WriteString(parentNode.Name);
            u3dWriter.WriteMatrix(parentNode.Transformation);
        }
        u3dWriter.WriteString(modelNode.ModelResourceName);
        u3dWriter.WriteU32(modelNode.Visibility);
    }
}
