using System.Diagnostics;
using System.Text;
using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.Enums;
using static ThreeDModels.Format.U3d.IO.Constants;

namespace ThreeDModels.Format.U3d.IO;

public class U3dReader
{
    private ContextManager? _contextManager;
    /// <summary>
    /// BlockType, DataStartPosition, DataEndPosition
    /// </summary>
    private readonly Stack<Tuple<UInt32, UInt32, UInt32>> _blockContextStack = new();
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
    /// The value as represented in the datablock.
    /// </summary>
    private UInt32 _code;
    /// <summary>
    /// The data section of the datablock to read from.
    /// </summary>
    private UInt32[] _data = [];
    // private byte[] _dataBytes = [];
    private int DataBytesPosition { get => (int)_dataPosition * 4; }
    /// <summary>
    /// The position currently read in the datablock specified in 32 bit increments.
    /// </summary>
    private UInt32 _dataPosition;
    /// <summary>
    /// The local value of the data corresponding to <see cref="_dataPosition"/>.
    /// </summary>
    private UInt32 _dataLocal;
    /// <summary>
    /// The 32 bits in <see cref="_data"/> after <see cref="dataLocal"/>.
    /// </summary>
    private UInt32 _dataLocalNext;
    /// <summary>
    /// The offset into dataLocal that the next read will occur.
    /// </summary>
    private Int32 _dataBitOffset;
    private static readonly UInt32[] _fastNotMask = { 0x0000FFFF, 0x00007FFF, 0x00003FFF, 0x00001FFF, 0x00000FFF };
    private static readonly UInt32[] _readCount = { 4, 3, 2, 2, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0 };
    private UInt32 _blockPriority = 0;
    internal static readonly Dictionary<uint, Func<U3dReader, DataBlock>> DataBlockReaders = new()
    {
        { BlockTypes.FileHeader, FileHeaderSerialization.Read },
        { BlockTypes.FileReference, FileReferenceSerialization.Read },
        { BlockTypes.ModifierChain, ModifierChainSerialization.Read },
        { BlockTypes.PriorityUpdate, PriorityUpdateSerialization.Read },
        { BlockTypes.NewObjectType, NewObjectTypeSerialization.Read },
        { BlockTypes.GroupNode, GroupNodeSerialization.Read },
        { BlockTypes.ModelNode, ModelNodeSerialization.Read },
        { BlockTypes.LightNode, LightNodeSerialization.Read },
        { BlockTypes.ViewNode, ViewNodeSerialization.Read },
        { BlockTypes.ClodMeshDeclaration, ClodMeshDeclarationSerialization.Read },
        { BlockTypes.ClodBaseMeshContinuation, ClodBaseMeshContinuationSerialization.Read },
        // { BlockTypes.ClodProgressiveMeshContinuation, ClodProgressiveMeshContinuationSerialization.Read },
        { BlockTypes.PointSetDeclaration, PointSetDeclarationSerialization.Read },
        // { BlockTypes.PointSetContinuation, PointSetContinuationSerialization.Read },
        { BlockTypes.LineSetDeclaration, LineSetDeclarationSerialization.Read },
        // { BlockTypes.LineSetContinuation, LineSetContinuationSerialization.Read },
        { BlockTypes.TwoDGlyphModifier, TwoDGlyphModifierSerialization.Read },
        { BlockTypes.SubdivisionModifier, SubdivisionModifierSerialization.Read },
        { BlockTypes.AnimationModifier, AnimationModifierSerialization.Read },
        { BlockTypes.BoneWeightModifier, BoneWeightModifierSerialization.Read },
        { BlockTypes.ShadingModifier, ShadingModifierSerialization.Read },
        { BlockTypes.ClodModifier, ClodModifierSerialization.Read },
        { BlockTypes.LightResource, LightResourceSerialization.Read },
        { BlockTypes.ViewResource, ViewResourceSerialization.Read },
        { BlockTypes.LitTextureShader, LitTextureShaderSerialization.Read },
        { BlockTypes.MaterialResource, MaterialResourceSerialization.Read },
        { BlockTypes.TextureDeclaration, TextureDeclarationSerialization.Read },
        { BlockTypes.TextureContinuation, TextureContinuationSerialization.Read },
        // { BlockTypes.MotionResource, MotionResourceSerialization.Read },
    };
    public List<DataBlock> DataBlocks { get; private set; } = [];

    public U3dReader()
    {
        _contextManager = new ContextManager();
    }

    public U3d Read(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
        return Read(fs);
    }

    public U3d Read(Stream stream)
    {
        DataBlocks = [];
        var data = new byte[stream.Length];
        stream.Read(data, 0, (int)stream.Length);
        // bit encoding initializations
        _contextManager = new ContextManager();
        _dataPosition = 0;
        _dataBitOffset = 0;
        _dataLocal = 0;
        _dataLocalNext = 0;
        _high = 0x0000FFFF;
        _low = 0;
        _underflow = 0;
        _data = new UInt32[data.Length / 4];
        for (int i = 0; i < data.Length; i += 4)
        {
            _data[i / 4] = BitConverter.ToUInt32(data[i..(i + 4)]);
        }
        GetLocal();

        while (_dataPosition < _data.Length)
        {
            var dataBlock = ReadBlock();
            if (dataBlock == null)
            {
                continue;
            }
            if (dataBlock is PriorityUpdate priorityUpdate)
            {
                _blockPriority = priorityUpdate.NewPriority;
            }
            DataBlocks.Add(dataBlock);
        }
        return new U3d()
        {
            DataBlocks = DataBlocks
        };
    }

    public DataBlock? ReadBlock()
    {
        if (_high != 0x0000FFFF || _low != 0 || _underflow != 0 || _dataBitOffset != 0)
        {
            // reset the bit encoding state for the next block
            _high = 0x0000FFFF;
            _low = 0;
            _underflow = 0;
            _dataBitOffset = 0;
            _contextManager = new ContextManager();
        }
        var blockType = ReadU32();
        var dataSize = ReadU32();
        var metadataSize = ReadU32();
        var dataBlockStartPosition = GetPosition();
        _blockContextStack.Push(Tuple.Create(blockType, dataBlockStartPosition, dataBlockStartPosition + dataSize));

        if (!DataBlockReaders.TryGetValue(blockType, out Func<U3dReader, DataBlock>? dataBlockReader))
        {
#if DEBUG
            Debug.WriteLine($"Encountered a block having a type `{blockType}` with an unknown reader.");
#endif
            SkipU8s(dataSize);
            SkipPadding();
            SkipU8s(metadataSize);
            SkipPadding();
            return null;
        }
        var dataBlock = dataBlockReader.Invoke(this);
        // skip any remaining data if the block reader did not read all the data
        var blockBounds = _blockContextStack.Pop();
        var bytesRead = blockBounds.Item3 - blockBounds.Item2;
        if (bytesRead <= dataSize)
        {
            SkipU8s(dataSize - bytesRead);
        }
        else
        {
            throw new InvalidOperationException($"Block reader for block type `{blockType}` read more data than the size of the block.");
        }
        // skip data padding
        var dataPaddingSize = SkipPadding();
        var metadata = new List<MetadataPair>();
        if (metadataSize > 0)
        {
            metadata = ReadMetadata();
        }
        // skip metadata padding
        var metadataPaddingSize = SkipPadding();
        Debug.WriteLine($"BlockType={blockType}, Data={dataSize}, Padding={dataPaddingSize}, Metadata={metadataSize}, Padding={metadataPaddingSize}");
        dataBlock.BlockType = blockType;
        dataBlock.Priority = _blockPriority;
        dataBlock.Metadata = metadata;
        return dataBlock;
    }

    public void SkipU8s(uint count)
    {
        for (uint i = 0; i < count; i++)
        {
            ReadU8();
        }
    }

    /// <summary>
    /// Read a symbol from the datablock using the specified context.
    /// <para />
    /// The symbol 0 represents the escape value and signifies that the next symbol read will be uncompressed.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="isRangeContext">Specifies if the input context is a range context or not
    /// <para/>
    /// <b>Context Prefix Guide</b>: r => range context (static), c => adaptive context (dynamic)
    /// </param>
    private UInt32 ReadSymbol(UInt32 context, bool isRangeContext = true)
    {
        var ctx = context == Constants.Context8 ? Constants.StaticFull + 256 : context;
        UInt32 uValue = 0;
        // Fill in the code word
        UInt32 position = GetBitCount();
        _code = ReadBit();
        _dataBitOffset += (Int32)_underflow;
        while (_dataBitOffset >= 32)
        {
            _dataBitOffset -= 32;
            IncrementPosition();
        }
        UInt32 temp = Read15Bits();
        _code <<= 15;
        _code |= temp;
        SeekToBit(position);
        // Get total count to calculate probabilities
        UInt32 totalCumFreq = _contextManager!.GetTotalSymbolFrequency(ctx, isRangeContext);
        // Get the cumulative frequency of the current symbol
        UInt32 range = _high + 1 - _low;
        // The relationship:
        // codeCumFreq <= (totalCumFreq * (code - low)) / range
        // is used to calculate the cumulative frequency of the current
        // symbol. The +1 and -1 in the line below are used to counteract
        // finite word length problems resulting from the division by range.
        UInt32 codeCumFreq =
        ((totalCumFreq) * (1 + _code - _low) - 1) / (range);
        // Get the current symbol
        uValue = _contextManager!.GetSymbolFromFrequency(ctx, codeCumFreq, isRangeContext);
        // Update state and context
        UInt32 valueCumFreq = _contextManager.GetCumulativeSymbolFrequency(ctx, uValue, isRangeContext);
        UInt32 valueFreq = _contextManager.GetSymbolFrequency(ctx, uValue, isRangeContext);
        UInt32 low = _low;
        UInt32 high = _high;
        high = low - 1 + range * (valueCumFreq + valueFreq) / totalCumFreq;
        low = low + range * (valueCumFreq) / totalCumFreq;
        if (!isRangeContext)
        {
            _contextManager.AddSymbol(ctx, uValue, isRangeContext);
        }
        Int32 bitCount;
        UInt32 maskedLow;
        UInt32 maskedHigh;
        // Count bits to read
        // Fast count the first 4 bits
        //compare most significant 4 bits of low and high
        bitCount = (Int32)_readCount[((low >> 12) ^ (high >> 12)) & 0x0000000F];
        low &= _fastNotMask[bitCount];
        high &= _fastNotMask[bitCount];
        high <<= bitCount;
        low <<= bitCount;
        high |= (UInt32)((1 << bitCount) - 1);
        // Regular count the rest
        maskedLow = Constants.HalfMask & low;
        maskedHigh = Constants.HalfMask & high;
        while (((maskedLow | maskedHigh) == 0)
        || ((maskedLow == Constants.HalfMask)
        && maskedHigh == Constants.HalfMask))
        {
            low = (Constants.NotHalfMask & low) << 1;
            high = ((Constants.NotHalfMask & high) << 1) | 1;
            maskedLow = Constants.HalfMask & low;
            maskedHigh = Constants.HalfMask & high;
            bitCount++;
        }
        UInt32 savedBitsLow = maskedLow;
        UInt32 savedBitsHigh = maskedHigh;
        if (bitCount > 0)
        {
            bitCount += (Int32)_underflow;
            _underflow = 0;
        }
        // Count underflow bits
        maskedLow = Constants.QuarterMask & low;
        maskedHigh = Constants.QuarterMask & high;
        UInt32 underflow = 0;
        while ((maskedLow == 0x4000) && (maskedHigh == 0))
        {
            low &= Constants.NotThreeQuarterMask;
            high &= Constants.NotThreeQuarterMask;
            low += low;
            high += high;
            high |= 1;
            maskedLow = Constants.QuarterMask & low;
            maskedHigh = Constants.QuarterMask & high;
            underflow++;
        }
        // Store the state
        _underflow += underflow;
        low |= savedBitsLow;
        high |= savedBitsHigh;
        _low = low;
        _high = high;
        // Update bit read position
        _dataBitOffset += bitCount;
        while (_dataBitOffset >= 32)
        {
            _dataBitOffset -= 32;
            IncrementPosition();
        }
        return uValue;
    }

    public uint GetPosition()
    {
        return (uint)((_dataPosition * 4) + (_dataBitOffset / 8));
    }

    public uint GetBlockLength()
    {
        var ctx = _blockContextStack.Pop();
        _blockContextStack.Push(ctx);
        return ctx.Item3 - ctx.Item2;
    }

    private uint GetBitCount()
    {
        return (UInt32)((_dataPosition << 5) + _dataBitOffset);
    }

    private UInt32 ReadBit()
    {
        UInt32 uValue = 0;
        uValue = _dataLocal >> _dataBitOffset;
        uValue &= 1;
        _dataBitOffset++;
        if (_dataBitOffset >= 32)
        {
            _dataBitOffset -= 32;
            IncrementPosition();
        }
        return uValue;
    }

    private UInt32 Read15Bits()
    {
        UInt32 uValue = _dataLocal >> _dataBitOffset;
        if (_dataBitOffset > 17)
        {
            uValue |= (_dataLocalNext << (32 - _dataBitOffset));
        }
        uValue += uValue;
        uValue = (Constants.Swap8[(uValue >> 12) & 0xf])
        | ((Constants.Swap8[(uValue >> 8) & 0xf]) << 4)
        | ((Constants.Swap8[(uValue >> 4) & 0xf]) << 8)
        | ((Constants.Swap8[uValue & 0xf]) << 12);
        _dataBitOffset += 15;
        if (_dataBitOffset >= 32)
        {
            _dataBitOffset -= 32;
            IncrementPosition();
        }
        return uValue;
    }

    private void IncrementPosition()
    {
        _dataPosition++;
        _dataLocal = _dataPosition < _data.Length ? _data[_dataPosition] : 0;
        _dataLocalNext = _dataPosition + 1 < _data.Length ? _data[_dataPosition + 1] : 0;
    }

    private void SeekToBit(UInt32 position)
    {
        _dataPosition = position >> 5;
        _dataBitOffset = (Int32)(position & 0x0000001F);
        GetLocal();
    }

    private void GetLocal()
    {
        _dataLocal = _data[_dataPosition];
        if (_data.Length > _dataPosition + 1)
        {
            _dataLocalNext = _data[_dataPosition + 1];
        }
    }

    /// <summary>
    /// </summary>
    /// <remarks>
    /// <b>Context Prefix Guide</b>: r => range context (static), c => adaptive context (dynamic)
    /// </remarks>
    /// <param name="context"></param>
    /// <param name="isRangeContext">Specifies if the input context is a range context or not</param>
    /// <returns></returns>
    public byte ReadCompressedU8(uint context, bool isRangeContext = true)
    {
        var finalContext = isRangeContext ? Constants.StaticFull + context : context;
        if (finalContext != 0 && finalContext < Constants.MaxRange)
        {
            // the context is a compressed context
            UInt32 symbol = ReadSymbol(finalContext, isRangeContext);
            if (symbol != 0)
            {
                // the symbol is compressed
                return (Byte)(symbol - 1);
            }
            else
            {
                // the symbol is not compressed
                var value = ReadU8();
                if (finalContext < Constants.StaticFull)
                {
                    _contextManager!.AddSymbol(finalContext, value + 1U, isRangeContext);
                }
                return value;
            }
        }
        else
        {
            // the context specified is not compressed
            return ReadU8();
        }
    }

    /// <summary>
    /// </summary>
    /// <remarks>
    /// <b>Context Prefix Guide</b>: r => range context (static), c => adaptive context (dynamic)
    /// </remarks>
    /// <param name="context"></param>
    /// <param name="isRangeContext">Specifies if the input context is a range context or not</param>
    /// <returns></returns>
    public ushort ReadCompressedU16(uint context, bool isRangeContext = true)
    {
        var finalContext = isRangeContext ? Constants.StaticFull + context : context;
        if (finalContext != 0 && finalContext < Constants.MaxRange)
        {
            // the context is a compressed context
            UInt32 symbol = ReadSymbol(finalContext, isRangeContext);
            if (symbol != 0)
            {
                // the symbol is compressed
                return (UInt16)(symbol - 1);
            }
            else
            {
                // the symbol is uncompressed
                var value = ReadU16();
                if (finalContext < Constants.StaticFull)
                {
                    _contextManager!.AddSymbol(finalContext, value + 1U, isRangeContext);
                }
                return value;
            }
        }
        else
        {
            // the context specified is not compressed
            return ReadU16();
        }
    }

    /// <summary>
    /// </summary>
    /// <remarks>
    /// <b>Context Prefix Guide</b>: r => range context (static), c => adaptive context (dynamic)
    /// </remarks>
    /// <param name="context"></param>
    /// <param name="isRangeContext">Specifies if the input context is a range context or not</param>
    /// <returns></returns>
    public UInt32 ReadCompressedU32(uint context, bool isRangeContext = true)
    {
        var finalContext = isRangeContext ? Constants.StaticFull + context : context;
        if (finalContext != Constants.Context8 && finalContext < Constants.MaxRange)
        {
            // the context is a compressed context
            UInt32 symbol = ReadSymbol(finalContext, isRangeContext);
            if (symbol != 0)
            {
                // the symbol is compressed
                return symbol - 1;
            }
            else
            {
                // escape character, the symbol was not compressed
                var value = ReadU32();
                if (finalContext < Constants.StaticFull)
                {
                    _contextManager!.AddSymbol(finalContext, value + 1U, isRangeContext);
                }
                return value;
            }
        }
        else
        {
            // the context specified is uncompressed.
            return ReadU32();
        }
    }

    public Byte ReadU8()
    {
        if (_high == 0x0000FFFF && _low == 0 && _underflow == 0)
        {
            UInt32 uValue = _dataLocal >> _dataBitOffset;

            if (_dataBitOffset > 24)
            {
                uValue |= _dataLocalNext << (32 - _dataBitOffset);
            }

            uValue &= 0x000000FF;
            _dataBitOffset += 8;

            if (_dataBitOffset >= 32)
            {
                _dataBitOffset -= 32;
                IncrementPosition();
            }
            return (Byte)uValue;
        }
        else
        {
            UInt32 uValue = ReadSymbol(Constants.Context8);
            uValue--;
            uValue = Constants.SwapBits8(uValue);
            return (Byte)uValue;
        }
    }

    public UInt16 ReadU16()
    {
        Byte low = ReadU8();
        Byte high = ReadU8();
        return (UInt16)(((UInt16)low) | (((UInt16)high) << 8));
    }

    public UInt32 ReadU32()
    {
        UInt16 low = ReadU16();
        UInt16 high = ReadU16();
        return ((UInt32)low) | ((UInt32)(high << 16));
    }

    public UInt64 ReadU64()
    {
        UInt32 low = ReadU32();
        UInt32 high = ReadU32();
        return ((UInt64)low) | (((UInt64)high) << 32);
    }

    public Int16 ReadI16()
    {
        UInt16 uValue = ReadU16();
        return (Int16)(uValue);
    }

    public Int32 ReadI32()
    {
        UInt32 value = ReadU32();
        return (Int32)value;
    }

    public Single ReadF32()
    {
        UInt32 uValue = ReadU32();
        return BitConverter.ToSingle(BitConverter.GetBytes(uValue), 0);
    }

    public Double ReadF64()
    {
        UInt64 uValue = ReadU64();
        return BitConverter.ToDouble(BitConverter.GetBytes(uValue), 0);
    }

    public Byte[] ReadU8s(uint count)
    {
        var value = new byte[count];

        for (uint i = 0; i < count; i++)
        {
            value[i] = ReadU8();
        }
        return value;
    }

    public string ReadString()
    {
        var count = ReadU16();
        byte[] data = ReadU8s(count);
        var sb = new StringBuilder();
        foreach (var item in data)
        {
            sb.Append(Convert.ToChar(item));
        }
        return sb.ToString();
    }

    public float[] ReadF32s(int count)
    {
        var floats = new float[count];

        for (int i = 0; i < count; i++)
        {
            floats[i] = ReadF32();
        }
        return floats;
    }

    public float[,] ReadMatrix()
    {
        float[,] matrixElement = new float[4, 4];

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                matrixElement[i, j] = ReadF32();
            }
        }
        return matrixElement;
    }

    internal List<MetadataPair> ReadMetadata()
    {
        var metadataPairsCount = ReadU32();
        var metadataPairs = new List<MetadataPair>((int)metadataPairsCount);
        for (int i = 0; i < metadataPairsCount; i++)
        {
            var attributes = ReadU32();
            var key = ReadString();
            string? value = null;
            byte[]? binaryValue = null;

            if ((attributes & MetaDataPairAttributes.IsBinary) == MetaDataPairAttributes.IsBinary)
            {
                var binaryValueLength = ReadU32();
                binaryValue = ReadU8s(binaryValueLength);
            }
            else
            {
                value = ReadString();
            }
            metadataPairs.Add(new MetadataPair()
            {
                Attributes = attributes,
                Key = key,
                Value = value,
                BinaryValue = binaryValue,
            });
        }
        return metadataPairs;
    }

    public int SkipPadding()
    {
        var paddingSize = 0u;
        var bytePosition = GetPosition();

        if ((bytePosition & 3) != 0)
        {
            paddingSize = 4 - ((uint)bytePosition & 3);
            SkipU8s(paddingSize);
        }
        return (int)paddingSize;
    }

    public DataBlock? GetNamedBlock(string name, UInt32 chainIndex)
    {
        var block = DataBlocks.Find(block => block is INamedBlock namedBlock && namedBlock.Name == name);
        return block is ModifierChain modifierChain // && modifierChain.ModifierDeclarationBlocks.Count > chainIndex
            ? modifierChain.ModifierDeclarationBlocks[(int)chainIndex]
            : block;
    }

    public U3dReader AddBlockReader(UInt32 blockType, Func<U3dReader, DataBlock> blockReader)
    {
        if (blockType >= MinNewBlockType && blockType <= MaxNewBlockType && !DataBlockReaders.ContainsKey(blockType))
        {
            DataBlockReaders.Add(blockType, blockReader);
        }
        return this;
    }
}
