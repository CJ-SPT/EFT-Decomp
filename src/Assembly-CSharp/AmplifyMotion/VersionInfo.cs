// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace AmplifyMotion;

[Serializable]
[Token(Token = "0x20042EC")]
public class VersionInfo
{
    [Token(Token = "0x401596E")]
    public const byte Major = 1;

    [Token(Token = "0x401596F")]
    public const byte Minor = 8;

    [Token(Token = "0x4015970")]
    public const byte Release = 1;

    [Token(Token = "0x4015971")]
    [FieldOffset(Offset = "0x0")]
    private static string StageSuffix;

    [Token(Token = "0x4015972")]
    [FieldOffset(Offset = "0x8")]
    private static string TrialSuffix;

    [Token(Token = "0x4015973")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private int m_major;

    [Token(Token = "0x4015974")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private int m_minor;

    [Token(Token = "0x4015975")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private int m_release;

    [Token(Token = "0x17003F57")]
    public int Number
    {
        [Token(Token = "0x60195DA")]
        [Address(RVA = "0x1A50230", Offset = "0x1A4EC30", VA = "0x181A50230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195DA token=0x60195DA RVA=0x1A50230"); }
    }

    [Token(Token = "0x60195D8")]
    [Address(RVA = "0x1A4FFA0", Offset = "0x1A4E9A0", VA = "0x181A4FFA0")]
    public static string StaticToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D8 token=0x60195D8 RVA=0x1A4FFA0");
    }

    [Token(Token = "0x60195D9")]
    [Address(RVA = "0x1A500E0", Offset = "0x1A4EAE0", VA = "0x181A500E0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195D9 token=0x60195D9 RVA=0x1A500E0");
    }

    [Token(Token = "0x60195DB")]
    [Address(RVA = "0x1A50250", Offset = "0x1A4EC50", VA = "0x181A50250")]
    private VersionInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195DB token=0x60195DB RVA=0x1A50250");
    }

    [Token(Token = "0x60195DC")]
    [Address(RVA = "0x1A50270", Offset = "0x1A4EC70", VA = "0x181A50270")]
    private VersionInfo(byte major, byte minor, byte release)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195DC token=0x60195DC RVA=0x1A50270");
    }

    [Token(Token = "0x60195DD")]
    [Address(RVA = "0x1A50290", Offset = "0x1A4EC90", VA = "0x181A50290")]
    public static VersionInfo Current()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195DD token=0x60195DD RVA=0x1A50290");
    }

    [Token(Token = "0x60195DE")]
    [Address(RVA = "0x1A502E0", Offset = "0x1A4ECE0", VA = "0x181A502E0")]
    public static bool Matches(VersionInfo version)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195DE token=0x60195DE RVA=0x1A502E0");
    }

    [Token(Token = "0x60195DF")]
    [Address(RVA = "0x1A50310", Offset = "0x1A4ED10", VA = "0x181A50310")]
    static VersionInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195DF token=0x60195DF RVA=0x1A50310");
    }
}
