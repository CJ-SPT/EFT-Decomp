// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B4E")]
public struct LauncherRangeStatePacket
{
    [Token(Token = "0x4009F05")]
    [FieldOffset(Offset = "0x0")]
    public bool ChangeLauncherRange;

    [Token(Token = "0x4009F06")]
    [FieldOffset(Offset = "0x4")]
    public int RangeValue;

    [Token(Token = "0x4009F07")]
    [FieldOffset(Offset = "0x8")]
    public int LastRangeValue;

    [Token(Token = "0x600B28E")]
    [Address(RVA = "0x833240", Offset = "0x831C40", VA = "0x180833240")]
    public static void Serialize(IBitStream stream, ref LauncherRangeStatePacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B28E token=0x600B28E RVA=0x833240");
    }
}
