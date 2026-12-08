// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000014")]
public struct GrenadeThrowData
{
    [Token(Token = "0x400006F")]
    [FieldOffset(Offset = "0x0")]
    public bool HasThrowData;

    [Token(Token = "0x4000070")]
    [FieldOffset(Offset = "0x4")]
    public Quaternion ThrowGrenadeRotation;

    [Token(Token = "0x4000071")]
    [FieldOffset(Offset = "0x14")]
    public Vector3 ThrowGreanadePosition;

    [Token(Token = "0x4000072")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 ThrowForce;

    [Token(Token = "0x4000073")]
    [FieldOffset(Offset = "0x2C")]
    public bool LowThrow;
}
