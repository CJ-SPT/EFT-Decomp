// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;

[Serializable]
[Token(Token = "0x2000364")]
public struct WindOrientation
{
    [Token(Token = "0x2000365")]
    public enum WindOverrideMode
    {
        [Token(Token = "0x40016AB")]
        Custom,

        [Token(Token = "0x40016AC")]
        Global,

        [Token(Token = "0x40016AD")]
        Additive,

        [Token(Token = "0x40016AE")]
        Multiply,
    }

    [Token(Token = "0x40016A6")]
    [FieldOffset(Offset = "0x0")]
    public WindOverrideMode mode;

    [Token(Token = "0x40016A7")]
    [FieldOffset(Offset = "0x4")]
    public float customValue;

    [Token(Token = "0x40016A8")]
    [FieldOffset(Offset = "0x8")]
    public float additiveValue;

    [Token(Token = "0x40016A9")]
    [FieldOffset(Offset = "0xC")]
    public float multiplyValue;

    [Token(Token = "0x60016EE")]
    [Address(RVA = "0x4A568C0", Offset = "0x4A552C0", VA = "0x184A568C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016EE token=0x60016EE RVA=0x4A568C0");
    }
}
