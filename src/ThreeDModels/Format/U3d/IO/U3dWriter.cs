using System.Diagnostics;
using System.Text;
using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class U3dWriter
{
    private const Int32 DataSizeIncrement = 0x000023F8;
    /// <summary>
    /// Handles the updates to the histograms for the compression contexts.
    /// </summary>
    private ContextManager _contextManager;
    /// <summary>
    /// The upper limit on the probability.
    /// </summary>
    private UInt32 _high;
    /// <summary>
    /// The lower limit on the probability.
    /// </summary>
    private UInt32 _low;
    /// <summary>
    /// Stores the number of bits of underflow caused by the limited range of high and low.
    /// </summary>
    private UInt32 _underflow;
    /// <summary>
    /// This is true if a compressed value was written. When the datablock is retrieved, a 32 bit 0 is written to reset the values of high, low, and underflow.
    /// </summary>
    private bool _compressed;
    /// <summary>
    /// The data section of the datablock to write.
    /// </summary>
    private UInt32[] _data = [];
    /// <summary>
    /// The position currently to write in the datablock specified in 32 bit increments.
    /// </summary>
    private Int32 _dataPosition;
    /// <summary>
    /// The local value of the data corresponding to dataposition.
    /// </summary>
    private UInt32 _dataLocal;
    /// <summary>
    /// The 32 bits in data after dataLocal.
    /// </summary>
    private UInt32 _dataLocalNext;
    /// <summary>
    /// The offset into dataLocal that the next write will occur.
    /// </summary>
    private Int32 _dataBitOffset;
    private List<DataBlock> DataBlocks { get; set; } = [];

    internal static readonly Dictionary<uint, Action<DataBlock, U3dWriter>> DataBlockWriters = new()
    {
        { BlockTypes.FileHeader, FileHeaderSerialization.Write },
        { BlockTypes.FileReference, FileReferenceSerialization.Write },
        { BlockTypes.ModifierChain, ModifierChainSerialization.Write },
        { BlockTypes.PriorityUpdate, PriorityUpdateSerialization.Write },
        { BlockTypes.NewObjectType, NewObjectTypeSerialization.Write },
        { BlockTypes.GroupNode, GroupNodeSerialization.Write },
        { BlockTypes.ModelNode, ModelNodeSerialization.Write },
        { BlockTypes.LightNode, LightNodeSerialization.Write },
        { BlockTypes.ViewNode, ViewNodeSerialization.Write },
        { BlockTypes.ClodMeshDeclaration, ClodMeshDeclarationSerialization.Write },
        { BlockTypes.ClodBaseMeshContinuation, ClodBaseMeshContinuationSerialization.Write },
        // { BlockTypes.ClodProgressiveMeshContinuation, ClodProgressiveMeshContinuationSerialization.Write },
        { BlockTypes.PointSetDeclaration, PointSetDeclarationSerialization.Write },
        // { BlockTypes.PointSetContinuation, PointSetContinuationSerialization.Write },
        { BlockTypes.LineSetDeclaration, LineSetDeclarationSerialization.Write },
        // { BlockTypes.LineSetContinuation, LineSetContinuationSerialization.Write },
        { BlockTypes.TwoDGlyphModifier, TwoDGlyphModifierSerialization.Write },
        { BlockTypes.SubdivisionModifier, SubdivisionModifierSerialization.Write },
        { BlockTypes.AnimationModifier, AnimationModifierSerialization.Write },
        { BlockTypes.BoneWeightModifier, BoneWeightModifierSerialization.Write },
        { BlockTypes.ShadingModifier, ShadingModifierSerialization.Write },
        { BlockTypes.ClodModifier, ClodModifierSerialization.Write },
        { BlockTypes.LightResource, LightResourceSerialization.Write },
        { BlockTypes.ViewResource, ViewResourceSerialization.Write },
        { BlockTypes.LitTextureShader, LitTextureShaderSerialization.Write },
        { BlockTypes.MaterialResource, MaterialResourceSerialization.Write },
        { BlockTypes.TextureDeclaration, TextureDeclarationSerialization.Write },
        { BlockTypes.TextureContinuation, TextureContinuationSerialization.Write },
        // { BlockTypes.MotionResource, MotionResourceSerialization.Write },
    };

    public void Write(string path, U3d u3d)
    {
        using var fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
        Write(fs, u3d);
    }

    public void Write(Stream stream, U3d u3d)
    {
        // bit encoding initializations
        _contextManager = new ContextManager();
        _high = 0x0000FFFF;
        _low = 0;
        _underflow = 0;
        _data = new UInt32[DataSizeIncrement];
        _compressed = false;
        DataBlocks = u3d.DataBlocks;

        foreach (var dataBlock in u3d.DataBlocks)
        {
            WriteBlock(dataBlock);
        }
        for (int i = 0; i < _dataPosition; i++)
        {
            stream.Write(BitConverter.GetBytes(_data[i]), 0, 4);
        }
    }

    public void WriteBlock(DataBlock dataBlock)
    {
        if (!DataBlockWriters.TryGetValue(dataBlock.BlockType, out Action<DataBlock, U3dWriter>? dataBlockWriter))
        {
#if DEBUG
            Debug.WriteLine($"Encountered a block having a type {dataBlock.BlockType} with an unknown writer.");
#endif
            throw new InvalidOperationException($"No writer found for block type {dataBlock.BlockType}");
        }
        WriteU32(dataBlock.BlockType);
        var sizesStartPosition = _dataPosition;
        WriteU32(0);
        WriteU32(0);
        var dataBlockStartPosition = GetPosition();
        dataBlockWriter.Invoke(dataBlock, this);
        var dataBlockEndPosition = GetPosition();
        // data padding
        InsertPadding();
        var metadataStartPosition = GetPosition();
        WriteMetadata(dataBlock.Metadata);
        var metadataEndPosition = GetPosition();
        // metadata padding
        InsertPadding();
        // write sizes
        _data[sizesStartPosition] = dataBlockEndPosition - dataBlockStartPosition;
        _data[sizesStartPosition + 1] = metadataEndPosition - metadataStartPosition;
    }

    /// <summary>
    /// Writes a symbol to the data block.
    /// </summary>
    /// <param name="value">The value to write to the block's stream</param>
    /// <param name="context"></param>
    /// <param name="isRangeContext">Specifies if the input context is a range context or not</param>
    /// <returns>The symbol that was written</returns>
    private bool WriteSymbol(uint context, uint value, bool isRangeContext = true)
    {
        value++;
        bool escape = false;
        UInt32 totalCumFreq = 0;
        UInt32 symbolCumFreq = 0;
        UInt32 symbolFreq = 0;

        totalCumFreq = _contextManager.GetTotalSymbolFrequency(context, isRangeContext);
        symbolCumFreq = _contextManager.GetCumulativeSymbolFrequency(context, value, isRangeContext);
        symbolFreq = _contextManager.GetSymbolFrequency(context, value, isRangeContext);

        if (symbolFreq == 0)
        {
            // the symbol has not occurred yet.   
            // Write out the escape symbol, 0. 
            value = 0;
            symbolCumFreq = _contextManager.GetCumulativeSymbolFrequency(context, value, isRangeContext);
            symbolFreq = _contextManager.GetSymbolFrequency(context, value, isRangeContext);
        }
        if (value == 0)
        {
            // the symbol is the escape symbol. 
            escape = true;
        }
        UInt32 range = _high + 1 - _low;
        _high = _low - 1 + range * (symbolCumFreq + symbolFreq) / totalCumFreq;
        _low = _low + range * symbolCumFreq / totalCumFreq;

        _contextManager.AddSymbol(context, value, isRangeContext);

        // write bits 
        UInt32 bit = _low >> 15;

        UInt32 highMask = _high & Constants.HalfMask;
        UInt32 lowMask = _low & Constants.HalfMask;

        while ((_high & Constants.HalfMask) == (_low & Constants.HalfMask))
        {
            _high &= ~Constants.HalfMask;
            _high += _high + 1;
            WriteBit(bit);

            while (_underflow > 0)
            {
                _underflow--;
                WriteBit((~bit) & 1);
            }

            _low &= ~Constants.HalfMask;
            _low += _low;
            bit = _low >> 15;
        }
        // check for underflow.
        // Underflow occurs when the values in low and high 
        // approach each other, without leaving the lower resp. upper 
        // half of the scaling interval. The range is not large enough 
        // to code the next symbol.  To avoid this, the interval is 
        // artificially enlarged once the low is larger than the 
        // first quarter and high is lower than the third quarter. 
        while ((0 == (_high & Constants.QuarterMask))
         && (Constants.QuarterMask
          == (_low & Constants.QuarterMask)))
        {
            _high &= ~Constants.HalfMask;
            _high <<= 1;
            _low <<= 1;
            _high |= Constants.HalfMask;
            _high |= 1;
            _low &= ~Constants.HalfMask;
            _underflow++;
        }

        return escape;
    }

    /// <summary>
    /// Updates the values of the datablock stored in dataLocal and dataLocalNext to the next values in the datablock.
    /// </summary>
    private void IncrementPosition()
    {
        _dataPosition++;
        CheckPosition();
        _data[_dataPosition - 1] = _dataLocal;
        _dataLocal = _dataLocalNext;
        _dataLocalNext = _data[_dataPosition + 1];
    }

    /// <summary>
    /// Store the initial 64 bits of the datablock in dataLocal and dataLocalNext.
    /// </summary>
    private void GetLocal()
    {
        CheckPosition();
        _dataLocal = _data[_dataPosition];
        _dataLocalNext = _data[_dataPosition + 1];
    }

    /// <summary>
    /// Stores the local values of the data to the data array.
    /// </summary>
    private void PutLocal()
    {
        _data[_dataPosition] = _dataLocal;
        _data[_dataPosition + 1] = _dataLocalNext;
    }

    /// <summary>
    /// Checks that the array allocated for writing is large enough. Reallocates if necessary.
    /// </summary>
    private void CheckPosition()
    {
        if (_dataPosition + 2 > _data.Length)
        {
            AllocateDataBuffer(_dataPosition + 2 + DataSizeIncrement);
        }
    }

    /// <summary>
    /// Creates a new array for storing the data written.  Copies values of the old array to the new array.
    /// </summary>
    /// <param name="size"></param>
    private void AllocateDataBuffer(Int32 size)
    {
        // Store an old buffer if it exists 
        if (_data != null)
        {
            UInt32[] oldData = _data;
            _data = new UInt32[size];

            for (int i = 0; i < oldData.Length; i++)
            {
                _data[i] = oldData[i];
            }
        }
        else
        {
            _data = new UInt32[size];
        }
    }

    public uint GetPosition()
    {
        return (uint)((_dataPosition * 4) + (_dataBitOffset / 8));
    }

    private uint GetBitCount()
    {
        return (UInt32)((_dataPosition << 5) + _dataBitOffset);
    }

    private void WriteBit(UInt32 bit)
    {
        UInt32 mask = 1;
        bit &= mask;

        _dataLocal &= ~(mask << _dataBitOffset);
        _dataLocal |= (bit << _dataBitOffset);

        _dataBitOffset += 1;
        if (_dataBitOffset >= 32)
        {
            _dataBitOffset -= 32;
            IncrementPosition();
        }
    }

    public void WriteCompressedU8(UInt32 context, byte value, bool isRangeContext = true)
    {
        _compressed = true;
        if ((context != 0) && (context < Constants.MaxRange))
        {
            bool escape = WriteSymbol(context, value, isRangeContext);
            if (escape)
            {
                WriteU8(value);
                _contextManager.AddSymbol(context, value + 1U);
            }
        }
        else
        {
            WriteU8(value);
        }
    }

    public void WriteCompressedU16(UInt32 context, UInt16 value, bool isRangeContext = true)
    {
        _compressed = true;
        if ((context != 0) && (context < Constants.MaxRange))
        {
            bool escape = WriteSymbol(context, value, isRangeContext);
            if (escape)
            {
                WriteU16(value);
                _contextManager.AddSymbol(context, value + 1U);
            }
        }
        else
        {
            WriteU16(value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// <b>Context Prefix Guide</b>: r => range context (static), c => adaptive context (dynamic)
    /// </remarks>
    /// <param name="value"></param>
    /// <param name="context"></param>
    /// <param name="isRangeContext"></param>
    public void WriteCompressedU32(UInt32 context, UInt32 value, bool isRangeContext = true)
    {
        _compressed = true;
        if ((context != 0) && (context < Constants.MaxRange))
        {
            bool escape = WriteSymbol(context, value, isRangeContext);
            if (escape)
            {
                WriteU32(value);
                _contextManager.AddSymbol(context, value + 1U);
            }
        }
        else
        {
            WriteU32(value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>Page 157</remarks>
    /// <param name="value"></param>
    public void WriteU8(byte value)
    {
        UInt32 symbol = (UInt32)value;
        symbol = Constants.SwapBits8(symbol);
        bool escape = WriteSymbol(Constants.Context8, symbol);
    }

    public void WriteU16(UInt16 value)
    {
        WriteU8((Byte)(0x00FF & value));
        WriteU8((Byte)(0x00FF & (value >> 8)));
    }

    public void WriteU32(UInt32 value)
    {
        WriteU16((UInt16)(0x0000FFFF & value));
        WriteU16((UInt16)(0x0000FFFF & (value >> 16)));
    }

    public void WriteU64(UInt64 value)
    {
        WriteU32((UInt32)(0x00000000FFFFFFFF & value));
        WriteU32((UInt32)(0x00000000FFFFFFFF & (value >> 32)));
    }

    public void WriteI16(Int16 value)
    {
        WriteU16((UInt16)value);
    }

    public void WriteI32(Int32 value)
    {
        WriteU32((UInt32)value);
    }

    public void WriteF32(Single value)
    {
        WriteU32(BitConverter.ToUInt32(BitConverter.GetBytes(value), 0));
    }

    public void WriteF64(Double value)
    {
        WriteU64(BitConverter.ToUInt64(BitConverter.GetBytes(value), 0));
    }

    public void WriteU8s(byte[] value)
    {
        for (int i = 0; i < value.Length; i++)
        {
            WriteU8(value[i]);
        }
    }

    public void WriteString(string value)
    {
        WriteU16((UInt16)value.Length);
        WriteU8s(Encoding.UTF8.GetBytes(value));
    }

    public void WriteF32s(float[] floats)
    {
        for (int i = 0; i < floats.Length; i++)
        {
            WriteF32(floats[i]);
        }
    }

    public void WriteMatrix(float[,] matrixElement)
    {
        if (matrixElement.GetLength(0) != 4 || matrixElement.GetLength(1) != 4)
        {
            throw new ArgumentException("Input matrix must be 4x4.");
        }
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                WriteF32(matrixElement[i, j]);
            }
        }
    }

    public void WriteMetadata(List<MetadataPair> metadata)
    {
        WriteU32((uint)metadata.Count);
        foreach (var metadatum in metadata)
        {
            WriteU32(metadatum.Attributes);
            WriteString(metadatum.Key);
            if ((metadatum.Attributes & MetaDataPairAttributes.IsBinary) == MetaDataPairAttributes.IsBinary)
            {
                WriteU32((uint)metadatum.BinaryValue!.Length);
                WriteU8s(metadatum.BinaryValue);
            }
            else
            {
                WriteString(metadatum.Value!);
            }
        }
    }

    public int InsertPadding()
    {
        var paddingSize = 0u;
        // TODO: implement padding insertion
        return (int)paddingSize;
    }

    public static int Sign(float prediction, float value) => prediction > value ? 1 : 0;
    // public static uint QuantizedPrediction(float prediction, float value, float factor)
    // {
    //     return (uint)Math.Abs(value - prediction) * (1 / factor) + 0.5;
    // }
    public DataBlock? GetNamedBlock(string name, UInt32 chainIndex)
    {
        var block = DataBlocks.Find(block => block is INamedBlock namedBlock && namedBlock.Name == name);
        return block is ModifierChain modifierChain // && modifierChain.ModifierDeclarationBlocks.Count > chainIndex
            ? modifierChain.ModifierDeclarationBlocks[(int)chainIndex]
            : block;
    }
}
