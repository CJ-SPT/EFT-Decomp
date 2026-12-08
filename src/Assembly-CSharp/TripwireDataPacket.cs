// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000996")]
public struct TripwireDataPacket
{
    [Token(Token = "0x4003822")]
    [FieldOffset(Offset = "0x0")]
    public ETripwireState State;

    [Token(Token = "0x4003823")]
    [FieldOffset(Offset = "0x8")]
    public string GrenadeTemplateId;

    [Token(Token = "0x4003824")]
    [FieldOffset(Offset = "0x10")]
    public string GrenadeItemId;

    [Token(Token = "0x4003825")]
    [FieldOffset(Offset = "0x18")]
    public int PlayerRaidId;

    [Token(Token = "0x4003826")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 FromPosition;

    [Token(Token = "0x4003827")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 ToPosition;
}
