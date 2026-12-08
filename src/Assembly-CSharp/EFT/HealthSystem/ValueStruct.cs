// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CF7")]
public struct ValueStruct
{
    [Token(Token = "0x400F310")]
    [FieldOffset(Offset = "0x0")]
    public float Current;

    [Token(Token = "0x400F311")]
    [FieldOffset(Offset = "0x4")]
    public float Maximum;

    [Token(Token = "0x400F312")]
    [FieldOffset(Offset = "0x8")]
    public float Minimum;

    [Token(Token = "0x400F313")]
    [FieldOffset(Offset = "0xC")]
    public float OverDamageReceivedMultiplier;

    [Token(Token = "0x400F314")]
    [FieldOffset(Offset = "0x10")]
    public float EnvironmentDamageMultiplier;

    [Token(Token = "0x17002ABD")]
    public float Normalized
    {
        [Token(Token = "0x601162F")]
        [Address(RVA = "0x103E010", Offset = "0x103CA10", VA = "0x18103E010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601162F token=0x601162F RVA=0x103E010"); }
    }

    [Token(Token = "0x17002ABE")]
    public bool AtMinimum
    {
        [Token(Token = "0x6011630")]
        [Address(RVA = "0x103E020", Offset = "0x103CA20", VA = "0x18103E020")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011630 token=0x6011630 RVA=0x103E020"); }
    }

    [Token(Token = "0x17002ABF")]
    public bool AtMaximum
    {
        [Token(Token = "0x6011631")]
        [Address(RVA = "0x103E090", Offset = "0x103CA90", VA = "0x18103E090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011631 token=0x6011631 RVA=0x103E090"); }
    }
}
