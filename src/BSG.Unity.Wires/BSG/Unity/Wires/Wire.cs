// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BSG.Unity.Wires;

[Serializable]
[Token(Token = "0x2000009")]
public class Wire
{
    [Token(Token = "0x200000A")]
    private struct Point
    {
        [Token(Token = "0x4000041")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Position;

        [Token(Token = "0x4000042")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Up;

        [Token(Token = "0x4000043")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 Right;
    }

    [Token(Token = "0x400003C")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 A;

    [Token(Token = "0x400003D")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 B;

    [Token(Token = "0x400003E")]
    [FieldOffset(Offset = "0x28")]
    public float Gravity;

    [Token(Token = "0x400003F")]
    [FieldOffset(Offset = "0x2C")]
    public int Parts;

    [Token(Token = "0x4000040")]
    [FieldOffset(Offset = "0x30")]
    public int Objects;

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x2637730", Offset = "0x2636130", VA = "0x182637730")]
    public Wire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x2637730");
    }
}
