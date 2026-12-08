// Recovered from the matching RenderStack metadata and native instructions.
// Evidence: evidence/renderstack-utils-native.json and evidence/renderstack-utils-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002B5")]
internal sealed class GpuCopyRangeBuilder
{
    [Token(Token = "0x4001226")]
    [FieldOffset(Offset = "0x10")]
    private GpuCopyRange[] _ranges;

    [Token(Token = "0x4001227")]
    [FieldOffset(Offset = "0x18")]
    private int _rangeCount;

    [Token(Token = "0x4001228")]
    [FieldOffset(Offset = "0x1C")]
    private int _groupCount;

    [Token(Token = "0x4001229")]
    [FieldOffset(Offset = "0x20")]
    private int _runSourceStart;

    [Token(Token = "0x400122A")]
    [FieldOffset(Offset = "0x24")]
    private int _runDestinationStart;

    [Token(Token = "0x400122B")]
    [FieldOffset(Offset = "0x28")]
    private int _runCount;

    [Token(Token = "0x1700073E")]
    public GpuCopyRange[] Ranges
    {
        [Token(Token = "0x600125D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x600125D nativeRVA=0x747140.
            // Evidence: evidence/renderstack-utils-native.json.
            return _ranges;
        }
    }

    [Token(Token = "0x1700073F")]
    public int RangeCount
    {
        [Token(Token = "0x600125E")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x600125E nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-utils-native.json.
            return _rangeCount;
        }
    }

    [Token(Token = "0x17000740")]
    public int GroupCount
    {
        [Token(Token = "0x600125F")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x600125F nativeRVA=0x7DDD20.
            // Evidence: evidence/renderstack-utils-native.json.
            return _groupCount;
        }
    }

    [Token(Token = "0x6001260")]
    [Address(RVA = "0x4B73AB0", Offset = "0x4B724B0", VA = "0x184B73AB0")]
    public void Begin(int capacityHint)
    {
        // Reimplemented token=0x6001260 nativeRVA=0x4B73AB0.
        // Evidence: evidence/renderstack-utils-native.json.
        _rangeCount = 0;
        _groupCount = 0;
        _runCount = 0;
        EnsureCapacity(capacityHint);
    }

    [Token(Token = "0x6001261")]
    [Address(RVA = "0x4B73AD0", Offset = "0x4B724D0", VA = "0x184B73AD0")]
    public void AddRun(int sourceStart, int destinationStart, int count)
    {
        // Reimplemented token=0x6001261 nativeRVA=0x4B73AD0.
        // Evidence: evidence/renderstack-utils-native.json.
        if (count <= 0)
        {
            return;
        }

        if (_runCount > 0)
        {
            if (unchecked(_runSourceStart + _runCount) != sourceStart || unchecked(_runDestinationStart + _runCount) != destinationStart)
            {
                Flush();
                _runSourceStart = sourceStart;
                _runDestinationStart = destinationStart;
            }
            _runCount = unchecked(_runCount + count);
        }
        else
        {
            _runSourceStart = sourceStart;
            _runDestinationStart = destinationStart;
            _runCount = count;
        }
    }

    [Token(Token = "0x6001262")]
    [Address(RVA = "0x4B73B50", Offset = "0x4B72550", VA = "0x184B73B50")]
    public void Flush()
    {
        // Reimplemented token=0x6001262 nativeRVA=0x4B73B50.
        // Evidence: evidence/renderstack-utils-native.json.
        if (_runCount <= 0)
        {
            return;
        }

        int groups = GpuCopyRange.GroupCount(_runCount);
        EnsureCapacity(unchecked(_rangeCount + 1));
        _ranges[_rangeCount++] = new GpuCopyRange(_runSourceStart, _runDestinationStart, _runCount, _groupCount);
        _groupCount = unchecked(_groupCount + groups);
        _runCount = 0;
    }

    [Token(Token = "0x6001263")]
    [Address(RVA = "0x4B73BF0", Offset = "0x4B725F0", VA = "0x184B73BF0")]
    private void EnsureCapacity(int required)
    {
        // Reimplemented token=0x6001263 nativeRVA=0x4B73BF0.
        // Evidence: evidence/renderstack-utils-native.json.
        if (_ranges.Length >= required)
        {
            return;
        }

        int capacity = Math.Max(16, _ranges.Length);
        while (capacity < required)
        {
            capacity = unchecked(capacity + capacity / 2);
        }
        Array.Resize(ref _ranges, capacity);
    }

    [Token(Token = "0x6001264")]
    [Address(RVA = "0x4B73DC0", Offset = "0x4B727C0", VA = "0x184B73DC0")]
    public GpuCopyRangeBuilder()
    {
        // Reimplemented token=0x6001264 nativeRVA=0x4B73DC0.
        // Evidence: evidence/renderstack-utils-native.json.
        _ranges = Array.Empty<GpuCopyRange>();
    }
}
