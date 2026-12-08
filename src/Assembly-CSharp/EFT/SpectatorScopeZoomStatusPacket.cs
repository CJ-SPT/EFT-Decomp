// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B50")]
public struct SpectatorScopeZoomStatusPacket
{
    [Token(Token = "0x4009F0A")]
    [FieldOffset(Offset = "0x0")]
    public bool HasStatus;

    [Token(Token = "0x4009F0B")]
    [FieldOffset(Offset = "0x8")]
    public SpectatorScopeZoomStatus[] Statuses;

    [Token(Token = "0x600B290")]
    [Address(RVA = "0x8335D0", Offset = "0x831FD0", VA = "0x1808335D0")]
    public static void Serialize(IBitStream stream, ref SpectatorScopeZoomStatusPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B290 token=0x600B290 RVA=0x8335D0");
    }
}
