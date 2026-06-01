namespace ThreeDModels.Format.U3d.Enums;

public static class BoneAttributes
{
    public const uint IsBoneLinkCountAndLinkLengthPresent = 0x00000001;
    public const uint IsBoneStartJointAndEndJointPresent = 0x00000002;
    public const uint IsXRotationConstraintActive = 0x00000004;
    public const uint IsXRotationConstraintLimited = 0x00000008;
    public const uint IsYRotationConstraintActive = 0x00000010;
    public const uint IsYRotationConstraintLimited = 0x00000020;
    public const uint IsZRotationConstraintActive = 0x00000040;
    public const uint IsZRotationConstraintLimited = 0x00000080;
}
