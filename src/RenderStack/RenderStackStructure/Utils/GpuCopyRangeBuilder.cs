// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125D token=0x600125D RVA=0x747140"); }
    }

    [Token(Token = "0x1700073F")]
    public int RangeCount
    {
        [Token(Token = "0x600125E")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125E token=0x600125E RVA=0x78F5F0"); }
    }

    [Token(Token = "0x17000740")]
    public int GroupCount
    {
        [Token(Token = "0x600125F")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125F token=0x600125F RVA=0x7DDD20"); }
    }

    [Token(Token = "0x6001260")]
    [Address(RVA = "0x4B73AB0", Offset = "0x4B724B0", VA = "0x184B73AB0")]
    public void Begin(int capacityHint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001260 token=0x6001260 RVA=0x4B73AB0");
    }

    [Token(Token = "0x6001261")]
    [Address(RVA = "0x4B73AD0", Offset = "0x4B724D0", VA = "0x184B73AD0")]
    public void AddRun(int sourceStart, int destinationStart, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001261 token=0x6001261 RVA=0x4B73AD0");
    }

    [Token(Token = "0x6001262")]
    [Address(RVA = "0x4B73B50", Offset = "0x4B72550", VA = "0x184B73B50")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001262 token=0x6001262 RVA=0x4B73B50");
    }

    [Token(Token = "0x6001263")]
    [Address(RVA = "0x4B73BF0", Offset = "0x4B725F0", VA = "0x184B73BF0")]
    private void EnsureCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001263 token=0x6001263 RVA=0x4B73BF0");
    }

    [Token(Token = "0x6001264")]
    [Address(RVA = "0x4B73DC0", Offset = "0x4B727C0", VA = "0x184B73DC0")]
    public GpuCopyRangeBuilder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001264 token=0x6001264 RVA=0x4B73DC0");
    }
}
