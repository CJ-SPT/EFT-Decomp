// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.AmbientLightStructure;

namespace RenderStackStructure.StaticSkyStructure;

[Token(Token = "0x2000157")]
public struct StaticSkyOverrides : IEquatable<StaticSkyOverrides>
{
    [Token(Token = "0x4000A88")]
    [FieldOffset(Offset = "0x0")]
    public static readonly StaticSkyOverrides None;

    [Token(Token = "0x4000A89")]
    [FieldOffset(Offset = "0x0")]
    public AmbientOverride TopAmbient;

    [Token(Token = "0x4000A8A")]
    [FieldOffset(Offset = "0x14")]
    public AmbientOverride BounceAmbient;

    [Token(Token = "0x4000A8B")]
    [FieldOffset(Offset = "0x28")]
    public AmbientOverride AddAmbient;

    [Token(Token = "0x170003DB")]
    public bool HasAmbient
    {
        [Token(Token = "0x6000949")]
        [Address(RVA = "0x4AEE910", Offset = "0x4AED310", VA = "0x184AEE910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000949 token=0x6000949 RVA=0x4AEE910"); }
    }

    [Token(Token = "0x600094A")]
    [Address(RVA = "0x4AEE9C0", Offset = "0x4AED3C0", VA = "0x184AEE9C0", Slot = "4")]
    public bool Equals(StaticSkyOverrides other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094A token=0x600094A RVA=0x4AEE9C0");
    }

    [Token(Token = "0x600094B")]
    [Address(RVA = "0x4AEEAA0", Offset = "0x4AED4A0", VA = "0x184AEEAA0")]
    public SphericalHarmonicsContainer Apply(in StaticSkyAmbient source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094B token=0x600094B RVA=0x4AEEAA0");
    }

    [Token(Token = "0x600094C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    static StaticSkyOverrides()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094C token=0x600094C RVA=0x6C2000");
    }
}
