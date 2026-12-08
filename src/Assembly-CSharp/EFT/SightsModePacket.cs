// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B4F")]
public struct SightsModePacket
{
    [Token(Token = "0x4009F08")]
    [FieldOffset(Offset = "0x0")]
    public bool ChangeSightMode;

    [Token(Token = "0x4009F09")]
    [FieldOffset(Offset = "0x8")]
    public SightModeStatus[] SightModeStatuses;

    [Token(Token = "0x600B28F")]
    [Address(RVA = "0x8332C0", Offset = "0x831CC0", VA = "0x1808332C0")]
    public static void Serialize(IBitStream stream, ref SightsModePacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B28F token=0x600B28F RVA=0x8332C0");
    }
}
