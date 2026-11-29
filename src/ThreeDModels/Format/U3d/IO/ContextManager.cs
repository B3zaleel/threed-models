namespace ThreeDModels.Format.U3d.IO;

internal class ContextManager
{
    // The _elephant is a value that determines the number of
    // symbol occurrences that are stored in each dynamic histogram.
    // Limiting the number of occurrences avoids overflow of the U16 array
    // elements and allows the histogram to adapt to changing symbol
    // distributions in files.
    private const UInt32 _elephant = 0x00001fff;
    // the maximum value that is stored in a histogram
    private const UInt32 _maximumSymbolInHistogram = 0x0000FFFF;
    // the amount to increase the size of an array when reallocating an array.
    private const UInt32 _arraySizeIncr = 32;
    // an array of arrays that store the
    // number of occurrences of each
    // symbol for each dynamic context.
    private readonly UInt16[][] _symbolCount;
    // an array of arrays that store the cumulative frequency of each
    // symbol in each context. the value is the number of occurrences of a
    // symbol and every symbol with a larger value.
    private readonly UInt16[][] _cumulativeCount;

    public ContextManager()
    {
        _symbolCount = new UInt16[Constants.StaticFull][];
        _cumulativeCount = new UInt16[Constants.StaticFull][];
    }

    public void AddSymbol(UInt32 context, UInt32 symbol, bool isRangeContext = true)
    {
        if (!isRangeContext && context != Constants.Context8 && symbol < _maximumSymbolInHistogram)
        {
            // check if dynamic. nothing to do if static or if the
            // symbol is larger than the maximum symbol allowed in the histogram
            UInt16[] cumulativeCount = _cumulativeCount[context];
            UInt16[] symbolCount = _symbolCount[context];
            if (cumulativeCount == null || cumulativeCount.Length <= symbol)
            {
                // allocate new arrays if they do not exist yet or if they
                // are too small.
                cumulativeCount = new UInt16[symbol + _arraySizeIncr];
                symbolCount = new UInt16[symbol + _arraySizeIncr];
                if (cumulativeCount != null && symbolCount != null)
                {
                    // check that the arrays were allocated successfully
                    if (_cumulativeCount[context] == null)
                    {
                        // if this is a new context set up the histogram
                        _cumulativeCount[context] = cumulativeCount;
                        _cumulativeCount[context][0] = 1;
                        _symbolCount[context] = symbolCount;
                        _symbolCount[context][0] = 1;
                    }
                    else
                    {
                        // if this is an old context, copy over the values in
                        // the histogram to the new arrays
                        _cumulativeCount[context].CopyTo(cumulativeCount, 0);
                        _symbolCount[context].CopyTo(symbolCount, 0);
                    }
                }
                _cumulativeCount[context] = cumulativeCount!;
                _symbolCount[context] = symbolCount!;
            }
            if (cumulativeCount![0] >= _elephant)
            {
                // if total number of occurrences is larger than _elephant,
                // scale down the values to avoid overflow
                int len = cumulativeCount.Length;
                UInt16 tempAccumulation = 0;
                for (int i = len - 1; i >= 0; i--)
                {
                    symbolCount![i] >>= 1;
                    tempAccumulation += symbolCount[i];
                    cumulativeCount[i] = tempAccumulation;
                }
                // preserve the initial escape value of 1 for the symbol
                // count and cumulative count
                symbolCount![0]++;
                cumulativeCount[0]++;
            }
            symbolCount![symbol]++;
            for (int i = 0; i <= symbol; i++)
            {
                cumulativeCount[i]++;
            }
        }
    }

    public UInt32 GetSymbolFrequency(UInt32 context, UInt32 symbol, bool isRangeContext = true)
    {
        // the static case is 1.
        UInt32 frequency = 1;
        if (!isRangeContext && context != Constants.Context8)
        {
            // the default for the dynamic case is 0
            frequency = 0;
            if ((_symbolCount[context] != null) && (symbol < _symbolCount[context].Length))
            {
                frequency = (UInt32)_symbolCount[context][symbol];
            }
            else if (symbol == 0)
            {
                // if the histogram hasn't been created yet, the symbol 0 is
                // the escape value and should return 1
                frequency = 1;
            }
        }
        return frequency;
    }

    public UInt32 GetCumulativeSymbolFrequency(UInt32 context, UInt32 symbol, bool isRangeContext = true)
    {
        // the static case is just the value of the symbol.
        UInt32 frequency = symbol - 1;
        if (!isRangeContext && context != Constants.Context8)
        {
            frequency = 0;
            if (_cumulativeCount[context] != null)
            {
                if (symbol < _cumulativeCount[context].Length)
                {
                    frequency = (UInt32)(_cumulativeCount[context][0] - _cumulativeCount[context][symbol]);
                }
                else
                {
                    frequency = (UInt32)_cumulativeCount[context][0];
                }
            }
        }
        return frequency;
    }

    public UInt32 GetTotalSymbolFrequency(UInt32 context, bool isRangeContext = true)
    {
        if (!isRangeContext && context != Constants.Context8)
        {
            UInt32 frequency = 1;
            if (_cumulativeCount[context] != null)
            {
                frequency = _cumulativeCount[context][0];
            }
            return frequency;
        }
        else
        {
            return context == Constants.Context8 ? 256 : context - Constants.StaticFull;
        }
    }

    public UInt32 GetSymbolFromFrequency(UInt32 context, UInt32 symbolFrequency, bool isRangeContext = true)
    {
        UInt32 symbol = 0;
        // dynamic context: context < Constants.StaticFull
        if (!isRangeContext && context != Constants.Context8)
        {
            if (_cumulativeCount[context] != null && symbolFrequency != 0 && _cumulativeCount[context][0] >= symbolFrequency)
            {
                for (UInt32 i = 0; i < _cumulativeCount[context].Length; i++)
                {
                    if (GetCumulativeSymbolFrequency(context, i, isRangeContext) <= symbolFrequency)
                    {
                        symbol = i;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }
        else
        {
            symbol = symbolFrequency + 1;
        }
        return symbol;
    }
}
