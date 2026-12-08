// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000024")]
public struct SyncPositionPacket
{
    [Token(Token = "0x40000B3")]
    [FieldOffset(Offset = "0x0")]
    public byte Iteration;

    [Token(Token = "0x40000B4")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 Position;

    [Token(Token = "0x40000B5")]
    [FieldOffset(Offset = "0x10")]
    public SyncPositionReason Reason;
}
