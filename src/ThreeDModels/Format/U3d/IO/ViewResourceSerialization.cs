using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;

namespace ThreeDModels.Format.U3d.IO;

public class ViewResourceSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        uint passCount = u3dReader.ReadU32();
        var passes = new List<Pass>((int)passCount);

        for (int i = 0; i < passCount; i++)
        {
            var rootNodeName = u3dReader.ReadString();
            var renderAttributes = u3dReader.ReadU32();
            var fog = new Fog()
            {
                Mode = u3dReader.ReadU32(),
                Color = u3dReader.ReadF32s(4),
                NearValue = u3dReader.ReadF32(),
                FarValue = u3dReader.ReadF32()
            };

            passes.Add(new Pass()
            {
                RootNodeName = rootNodeName,
                RenderAttributes = renderAttributes,
                Fog = fog,
            });
        }
        return new ViewResource()
        {
            Name = name,
            Passes = passes,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not ViewResource viewResource)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(ViewResource)}");
        }
        u3dWriter.WriteString(viewResource.Name);
        u3dWriter.WriteU32((UInt32)viewResource.Passes.Count);
        foreach (var pass in viewResource.Passes)
        {
            u3dWriter.WriteString(pass.RootNodeName);
            u3dWriter.WriteU32(pass.RenderAttributes);
            u3dWriter.WriteU32(pass.Fog.Mode);
            u3dWriter.WriteF32s(pass.Fog.Color);
            u3dWriter.WriteF32(pass.Fog.NearValue);
            u3dWriter.WriteF32(pass.Fog.FarValue);
        }
    }
}
