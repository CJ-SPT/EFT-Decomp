// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B57")]
public struct ReloadBarrels
{
    [Token(Token = "0x4009F3F")]
    private const int MAX_AMMO_IDS = 63;

    [Token(Token = "0x4009F40")]
    [FieldOffset(Offset = "0x0")]
    public bool Reload;

    [Token(Token = "0x4009F41")]
    [FieldOffset(Offset = "0x8")]
    public string[] AmmoIds;

    [Token(Token = "0x4009F42")]
    [FieldOffset(Offset = "0x10")]
    public byte[] LocationDescription;

    [Token(Token = "0x600B2A5")]
    [Address(RVA = "0x836D40", Offset = "0x835740", VA = "0x180836D40")]
    public static void Serialize(IBitStream stream, ref ReloadBarrels packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A5 token=0x600B2A5 RVA=0x836D40");
    }
}
