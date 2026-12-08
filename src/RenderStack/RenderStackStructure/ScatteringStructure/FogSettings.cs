// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.ScatteringStructure;

[Token(Token = "0x200016D")]
public struct FogSettings : IEquatable<FogSettings>
{
    [Token(Token = "0x4000B42")]
    public const float MinVisibility = 3.465736f;

    [Token(Token = "0x4000B43")]
    public const float MinFalloffHeight = 1f;

    [Token(Token = "0x4000B44")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000B45")]
    [FieldOffset(Offset = "0x4")]
    public float Visibility;

    [Token(Token = "0x4000B46")]
    [FieldOffset(Offset = "0x8")]
    public bool FalloffEnabled;

    [Token(Token = "0x4000B47")]
    [FieldOffset(Offset = "0xC")]
    public float FalloffHeight;

    [Token(Token = "0x4000B48")]
    [FieldOffset(Offset = "0x10")]
    public float BaseHeight;

    [Token(Token = "0x60009F0")]
    [Address(RVA = "0x4AFA920", Offset = "0x4AF9320", VA = "0x184AFA920", Slot = "4")]
    public bool Equals(FogSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F0 token=0x60009F0 RVA=0x4AFA920");
    }

    [Token(Token = "0x60009F1")]
    [Address(RVA = "0x4AFA9D0", Offset = "0x4AF93D0", VA = "0x184AFA9D0")]
    public static void Normalize(ref FogSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009F1 token=0x60009F1 RVA=0x4AFA9D0");
    }
}
