// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.ImageEffects.DepthOfFieldStructure;

[Token(Token = "0x20000A8")]
public struct DepthOfFieldSettings : IEquatable<DepthOfFieldSettings>
{
    [Token(Token = "0x4000543")]
    public const float MaxFocusRange = 2f;

    [Token(Token = "0x4000544")]
    public const float MinMaxBlur = 0.1f;

    [Token(Token = "0x4000545")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000546")]
    [FieldOffset(Offset = "0x4")]
    public float FocusDistance;

    [Token(Token = "0x4000547")]
    [FieldOffset(Offset = "0x8")]
    public float FocusRange;

    [Token(Token = "0x4000548")]
    [FieldOffset(Offset = "0xC")]
    public float Aperture;

    [Token(Token = "0x4000549")]
    [FieldOffset(Offset = "0x10")]
    public float MaxBlur;

    [Token(Token = "0x400054A")]
    [FieldOffset(Offset = "0x14")]
    public bool NearBlur;

    [Token(Token = "0x400054B")]
    [FieldOffset(Offset = "0x18")]
    public float ForegroundOverlap;

    [Token(Token = "0x60004A7")]
    [Address(RVA = "0x4A9F020", Offset = "0x4A9DA20", VA = "0x184A9F020", Slot = "4")]
    public bool Equals(DepthOfFieldSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A7 token=0x60004A7 RVA=0x4A9F020");
    }

    [Token(Token = "0x60004A8")]
    [Address(RVA = "0x4A9F160", Offset = "0x4A9DB60", VA = "0x184A9F160")]
    public static void Normalize(ref DepthOfFieldSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A8 token=0x60004A8 RVA=0x4A9F160");
    }
}
