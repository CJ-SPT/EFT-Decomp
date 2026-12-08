// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001836")]
public sealed class TextBonus : Bonus
{
    [Token(Token = "0x40090EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Func<string> _valueFormatGetter;

    [Token(Token = "0x170017B4")]
    public override EBonusType BonusType
    {
        [Token(Token = "0x6009AC7")]
        [Address(RVA = "0xF18BF0", Offset = "0xF175F0", VA = "0x180F18BF0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AC7 token=0x6009AC7 RVA=0xF18BF0"); }
    }

    [Token(Token = "0x170017B5")]
    public override string LocalizationKey
    {
        [Token(Token = "0x6009AC9")]
        [Address(RVA = "0x2542100", Offset = "0x2540B00", VA = "0x182542100", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AC9 token=0x6009AC9 RVA=0x2542100"); }
    }

    [Token(Token = "0x170017B6")]
    public EBonusType UniqueType
    {
        [Token(Token = "0x6009ACE")]
        [Address(RVA = "0x2542310", Offset = "0x2540D10", VA = "0x182542310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ACE token=0x6009ACE RVA=0x2542310"); }
    }

    [Token(Token = "0x6009AC8")]
    [Address(RVA = "0x2542080", Offset = "0x2540A80", VA = "0x182542080", Slot = "5")]
    public override string GetValueFormat(bool isFutureBonus = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AC8 token=0x6009AC8 RVA=0x2542080");
    }

    [Token(Token = "0x6009ACA")]
    [Address(RVA = "0x25421B0", Offset = "0x2540BB0", VA = "0x1825421B0")]
    public TextBonus(BonusDescriptor descriptor, [Optional] Func<string> valueFormatGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ACA token=0x6009ACA RVA=0x25421B0");
    }

    [Token(Token = "0x6009ACB")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "8")]
    public override double CalculateValue(double input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ACB token=0x6009ACB RVA=0x7D5FC0");
    }

    [Token(Token = "0x6009ACC")]
    [Address(RVA = "0x2542220", Offset = "0x2540C20", VA = "0x182542220", Slot = "13")]
    public override Bonus Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ACC token=0x6009ACC RVA=0x2542220");
    }

    [Token(Token = "0x6009ACD")]
    [Address(RVA = "0x25422F0", Offset = "0x2540CF0", VA = "0x1825422F0", Slot = "11")]
    public override void Add(Bonus bonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ACD token=0x6009ACD RVA=0x25422F0");
    }
}
