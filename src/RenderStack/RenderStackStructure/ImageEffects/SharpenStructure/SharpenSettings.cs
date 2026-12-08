// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.ImageEffects.SharpenStructure;

[Token(Token = "0x2000055")]
public struct SharpenSettings : IEquatable<SharpenSettings>
{
    [Token(Token = "0x4000250")]
    public const float MaxStrength = 5f;

    [Token(Token = "0x4000251")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000252")]
    [FieldOffset(Offset = "0x4")]
    public float Strength;

    [Token(Token = "0x4000253")]
    [FieldOffset(Offset = "0x8")]
    public float Clamp;

    [Token(Token = "0x60001DA")]
    [Address(RVA = "0x49EE5B0", Offset = "0x49ECFB0", VA = "0x1849EE5B0", Slot = "4")]
    public bool Equals(SharpenSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001DA token=0x60001DA RVA=0x49EE5B0");
    }

    [Token(Token = "0x60001DB")]
    [Address(RVA = "0x4A0DD20", Offset = "0x4A0C720", VA = "0x184A0DD20")]
    public SharpenSettings(bool enabled, float strength, float clamp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001DB token=0x60001DB RVA=0x4A0DD20");
    }

    [Token(Token = "0x60001DC")]
    [Address(RVA = "0x4A0DD30", Offset = "0x4A0C730", VA = "0x184A0DD30")]
    public static void Normalize(ref SharpenSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001DC token=0x60001DC RVA=0x4A0DD30");
    }
}
