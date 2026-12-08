namespace ThreeDModels.Format.U3d.Enums;

public static class BlockTypes
{
    //File structure blocks
    /// <summary>
    /// 4469589
    /// </summary>
    public const uint FileHeader = 0x00443355;
    /// <summary>
    /// 4294967058
    /// </summary>
    public const uint FileReference = 0xFFFFFF12;
    /// <summary>
    /// 4294967060
    /// </summary>
    public const uint ModifierChain = 0xFFFFFF14;
    /// <summary>
    /// 4294967061
    /// </summary>
    public const uint PriorityUpdate = 0xFFFFFF15;
    /// <summary>
    /// 4294967062
    /// </summary>
    public const uint NewObjectType = 0xFFFFFF16;
    /// <summary>
    /// 4294967073
    /// </summary>
    public const uint GroupNode = 0xFFFFFF21;
    /// <summary>
    /// 4294967074
    /// </summary>
    public const uint ModelNode = 0xFFFFFF22;
    /// <summary>
    /// 4294967075
    /// </summary>
    public const uint LightNode = 0xFFFFFF23;
    /// <summary>
    /// 4294967076
    /// </summary>
    public const uint ViewNode = 0xFFFFFF24;
    #region Geometry generator blocks
    /// <summary>
    /// 4294967089
    /// </summary>
    public const uint ClodMeshDeclaration = 0xFFFFFF31;
    /// <summary>
    /// 4294967099
    /// </summary>
    public const uint ClodBaseMeshContinuation = 0xFFFFFF3B;
    /// <summary>
    /// 4294967100
    /// </summary>
    public const uint ClodProgressiveMeshContinuation = 0xFFFFFF3C;
    #endregion
    /// <summary>
    /// 4294967094
    /// </summary>
    public const uint PointSetDeclaration = 0xFFFFFF36;
    /// <summary>
    /// 4294967102
    /// </summary>
    public const uint PointSetContinuation = 0xFFFFFF3E;
    /// <summary>
    /// 4294967095
    /// </summary>
    public const uint LineSetDeclaration = 0xFFFFFF37;
    /// <summary>
    /// 4294967103
    /// </summary>
    public const uint LineSetContinuation = 0xFFFFFF3F;
    //Modifier blocks
    /// <summary>
    /// 4294967105
    /// </summary>
    public const uint TwoDGlyphModifier = 0xFFFFFF41;
    /// <summary>
    /// 4294967106
    /// </summary>
    public const uint SubdivisionModifier = 0xFFFFFF42;
    /// <summary>
    /// 4294967107
    /// </summary>
    public const uint AnimationModifier = 0xFFFFFF43;
    /// <summary>
    /// 4294967108
    /// </summary>
    public const uint BoneWeightModifier = 0xFFFFFF44;
    /// <summary>
    /// 4294967109
    /// </summary>
    public const uint ShadingModifier = 0xFFFFFF45;
    /// <summary>
    /// 4294967110
    /// </summary>
    public const uint ClodModifier = 0xFFFFFF46;
    //Resource blocks
    /// <summary>
    /// 4294967121
    /// </summary>
    public const uint LightResource = 0xFFFFFF51;
    /// <summary>
    /// 4294967122
    /// </summary>
    public const uint ViewResource = 0xFFFFFF52;
    /// <summary>
    /// 4294967123
    /// </summary>
    public const uint LitTextureShader = 0xFFFFFF53;
    /// <summary>
    /// 4294967124
    /// </summary>
    public const uint MaterialResource = 0xFFFFFF54;
    /// <summary>
    /// 4294967125
    /// </summary>
    public const uint TextureDeclaration = 0xFFFFFF55;
    /// <summary>
    /// 4294967132
    /// </summary>
    public const uint TextureContinuation = 0xFFFFFF5C;
    /// <summary>
    /// 4294967126
    /// </summary>
    public const uint MotionResource = 0xFFFFFF56;
}
