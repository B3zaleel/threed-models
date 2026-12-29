using System.Collections.ObjectModel;
using ThreeDModels.Format.U3d.DataBlocks;

namespace ThreeDModels.Format.U3d.IO;

public readonly struct U3dContext
{
    public U3dContext(IReadOnlyCollection<DataBlock> dataBlocks)
    {
        DataBlocks = dataBlocks;
    }

    public IReadOnlyCollection<DataBlock> DataBlocks { get; }

    public DataBlock? GetNamedBlock(string name, UInt32 chainIndex)
    {
        var block = DataBlocks.ToList().Find(block => block is INamedBlock namedBlock && namedBlock.Name == name);
        return block is ModifierChain modifierChain // && modifierChain.ModifierDeclarationBlocks.Count > chainIndex
            ? modifierChain.ModifierDeclarationBlocks[(int)chainIndex]
            : block;
    }

    public U3dContext WithDataBlock(DataBlock dataBlock)
    {
        var dataBlocks = new List<DataBlock>(DataBlocks)
        {
            dataBlock
        };
        return new U3dContext(new ReadOnlyCollection<DataBlock>(dataBlocks));
    }
}
