// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Rendering.Clouds;

[Serializable]
[Token(Token = "0x2002247")]
public struct WindOrientation
{
    [Token(Token = "0x2002248")]
    public enum WindOverrideMode
    {
        [Token(Token = "0x400C569")]
        Custom,

        [Token(Token = "0x400C56A")]
        Global,

        [Token(Token = "0x400C56B")]
        Additive,

        [Token(Token = "0x400C56C")]
        Multiply,
    }

    [Token(Token = "0x400C564")]
    [FieldOffset(Offset = "0x0")]
    public WindOverrideMode mode;

    [Token(Token = "0x400C565")]
    [FieldOffset(Offset = "0x4")]
    public float customValue;

    [Token(Token = "0x400C566")]
    [FieldOffset(Offset = "0x8")]
    public float additiveValue;

    [Token(Token = "0x400C567")]
    [FieldOffset(Offset = "0xC")]
    public float multiplyValue;

    [Token(Token = "0x600DC97")]
    [Address(RVA = "0xC02990", Offset = "0xC01390", VA = "0x180C02990", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC97 token=0x600DC97 RVA=0xC02990");
    }
}
