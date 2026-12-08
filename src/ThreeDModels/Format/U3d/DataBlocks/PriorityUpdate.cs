namespace ThreeDModels.Format.U3d.DataBlocks;

public sealed class PriorityUpdate : DataBlock
{
    public required UInt32 NewPriority { get; set; }
}
