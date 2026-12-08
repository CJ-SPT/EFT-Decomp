// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.ImageEffects.TonemappingStructure;

[Token(Token = "0x200004C")]
public struct TonemappingSettings : IEquatable<TonemappingSettings>
{
    [Token(Token = "0x4000209")]
    public const float MinShadowPivot = 0.001f;

    [Token(Token = "0x400020A")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x400020B")]
    [FieldOffset(Offset = "0x4")]
    public float ShadowPivot;

    [Token(Token = "0x400020C")]
    [FieldOffset(Offset = "0x8")]
    public float ShadowContrast;

    [Token(Token = "0x400020D")]
    [FieldOffset(Offset = "0xC")]
    public float ShadowBalance;

    [Token(Token = "0x600019C")]
    [Address(RVA = "0x49F0740", Offset = "0x49EF140", VA = "0x1849F0740", Slot = "4")]
    public bool Equals(TonemappingSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600019C token=0x600019C RVA=0x49F0740");
    }

    [Token(Token = "0x600019D")]
    [Address(RVA = "0x4A0B620", Offset = "0x4A0A020", VA = "0x184A0B620")]
    public static void Normalize(ref TonemappingSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600019D token=0x600019D RVA=0x4A0B620");
    }
}
