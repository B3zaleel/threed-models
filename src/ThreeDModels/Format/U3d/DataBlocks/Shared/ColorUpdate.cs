using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class ColorUpdate
{
    public byte KeepChange { get; set; }
    public ChangeType ChangeType { get; set; }
    public UInt32 ChangeIndex { get; set; }
}
