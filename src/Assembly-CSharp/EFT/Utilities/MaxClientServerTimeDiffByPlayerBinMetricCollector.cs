// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x2002799")]
public sealed class MaxClientServerTimeDiffByPlayerBinMetricCollector : BinMetricCollector
{
    [Token(Token = "0x1700241A")]
    public override string Name
    {
        [Token(Token = "0x600F7C2")]
        [Address(RVA = "0xE42140", Offset = "0xE40B40", VA = "0x180E42140", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7C2 token=0x600F7C2 RVA=0xE42140"); }
    }

    [Token(Token = "0x600F7C1")]
    [Address(RVA = "0xE41B60", Offset = "0xE40560", VA = "0x180E41B60")]
    public MaxClientServerTimeDiffByPlayerBinMetricCollector([Optional] uint[] keys)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7C1 token=0x600F7C1 RVA=0xE41B60");
    }

    [Token(Token = "0x600F7C3")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "9")]
    protected override uint GetCurrentValue()
    {
        // Reimplemented token=0x0600F7C3 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return 0u;
    }

    [Token(Token = "0x600F7C4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7C4 token=0x600F7C4 RVA=0x6C2000");
    }

    [Token(Token = "0x600F7C5")]
    [Address(RVA = "0xE42180", Offset = "0xE40B80", VA = "0x180E42180", Slot = "11")]
    protected override Metrics.Timing[] GetTimings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7C5 token=0x600F7C5 RVA=0xE42180");
    }
}
