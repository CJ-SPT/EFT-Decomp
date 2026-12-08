// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000010")]
public struct EmptyHandPacket
{
    [Token(Token = "0x4000057")]
    [FieldOffset(Offset = "0x0")]
    public EInteraction Gesture;

    [Token(Token = "0x4000058")]
    [FieldOffset(Offset = "0x1")]
    public CompassPacket CompassPacket;

    [Token(Token = "0x4000059")]
    [FieldOffset(Offset = "0x3")]
    public EnableInventoryPacket EnableInventoryPacket;

    [Token(Token = "0x17000002")]
    public bool HasCommandsForHands
    {
        [Token(Token = "0x600000C")]
        [Address(RVA = "0x486ED20", Offset = "0x486D720", VA = "0x18486ED20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x486ED20"); }
    }
}
