namespace ThreeDModels.Format.U3d.IO;

internal static class Constants
{
    public const UInt32 MaxPriority = 0x7FFFFFFF;
    public const byte Bits_To_Byte_Factor = 8;
    public const uint Max_Symbol = 0xFFFF;
    public const UInt32 MinNewBlockType = 0x00000100;
    public const UInt32 MaxNewBlockType = 0x00FFFFFF;

    /// <summary>
    /// The value of the escape symbol.
    /// </summary>
    public const uint Escape_Symbol = 0;

    /// <summary>
    /// 16382
    /// </summary>
    public const uint MAX_RANGE = 0x3FFE;
    public const uint MAX_Symbol_Count = 0x1FFF;
    #region arithmetic compression constants
    /// <summary>
    /// The context for uncompressed U8
    /// </summary>
    public const UInt32 Context8 = 0;

    public const UInt32 MaxStaticR = 0x3FFE - 1;

    /// <summary>
    /// contexts >= StaticFull are static contexts.
    /// </summary>
    public const UInt32 StaticFull = 0x00000400;

    /// <summary>
    /// The largest allowable static context. values written to contexts > MaxRange are written as uncompressed.
    /// </summary>
    public const UInt32 MaxRange = StaticFull + 0x00003FFF;

    /// <summary>
    /// A default buffer size for U3d
    /// </summary>
    public const UInt32 SizeBuff = 1024;

    /// <summary>
    /// The initial size allocated for buffers.
    /// </summary>
    public const UInt32 DataSizeInitial = 0x00000010;

    // Bit masks for reading and writing symbols.
    /// <summary>
    /// Masks all but the most significant bit
    /// </summary>
    public const UInt32 HalfMask = 0x00008000;

    /// <summary>
    /// Masks the most significant bit
    /// </summary>
    public const UInt32 NotHalfMask = 0x00007FFF;

    /// <summary>
    /// Masks all but the 2nd most significant bit
    /// </summary>
    public const UInt32 QuarterMask = 0x00004000;

    /// <summary>
    /// Masks the 2 most significant bits
    /// </summary>
    public const UInt32 NotThreeQuarterMask = 0x00003FFF;

    /// <summary>
    /// Used to swap 8 bits in place
    /// </summary>
    public static readonly UInt32[] Swap8 = { 0, 8, 4, 12, 2, 10, 6, 14, 1, 9, 5, 13, 3, 11, 7, 15 };

    #endregion

    /// <summary>
    /// Reverses the order of the bits of an 8-bit value. <para/>
    /// E.g. abcdefgh -> hgfedcba
    /// </summary>
    public static UInt32 SwapBits8(UInt32 value)
    {
        return (Swap8[(value) & 0xf] << 4) | Swap8[(value) >> 4];
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="prediction">The predicted value</param>
    /// <param name="sign">The sign of the prediction difference</param>
    /// <param name="difference">The prediction difference</param>
    /// <param name="factor">The inverse quantization factor</param>
    /// <returns></returns>
    public static float InverseQuant(float prediction, int sign, uint difference, float factor)
    {
        return prediction + (1 - 2 * sign) * difference * factor;
    }

    public static uint Quantize(float prediction, float value, float factor, byte sign = 0)
    {
        return (uint)(Math.Abs(value - prediction) * factor + 0.5f);
    }
}
