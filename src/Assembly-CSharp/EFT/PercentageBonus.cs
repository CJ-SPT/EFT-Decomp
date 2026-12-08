// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200180F")]
public abstract class PercentageBonus : Bonus
{
    [Token(Token = "0x40090CA")]
    [FieldOffset(Offset = "0x40")]
    private double _boostValue;

    [Token(Token = "0x1700177B")]
    public double BoostValue
    {
        [Token(Token = "0x6009A22")]
        [Address(RVA = "0xCE5AA0", Offset = "0xCE44A0", VA = "0x180CE5AA0")]
        get
        {
            // Reimplemented token=0x06009A22 nativeRVA=0xCE5AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._boostValue;
        }
        [Token(Token = "0x6009A23")]
        [Address(RVA = "0x253C4D0", Offset = "0x253AED0", VA = "0x18253C4D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A23 token=0x6009A23 RVA=0x253C4D0"); }
    }

    [Token(Token = "0x1700177C")]
    public override double ResultValue
    {
        [Token(Token = "0x6009A24")]
        [Address(RVA = "0x253C520", Offset = "0x253AF20", VA = "0x18253C520", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A24 token=0x6009A24 RVA=0x253C520"); }
    }

    [Token(Token = "0x6009A21")]
    [Address(RVA = "0x253C470", Offset = "0x253AE70", VA = "0x18253C470", Slot = "5")]
    public override string GetValueFormat(bool isFutureBonus = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A21 token=0x6009A21 RVA=0x253C470");
    }

    [Token(Token = "0x6009A25")]
    [Address(RVA = "0x253C460", Offset = "0x253AE60", VA = "0x18253C460")]
    protected PercentageBonus(BonusDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A25 token=0x6009A25 RVA=0x253C460");
    }

    [Token(Token = "0x6009A26")]
    [Address(RVA = "0x253C540", Offset = "0x253AF40", VA = "0x18253C540", Slot = "8")]
    public override double CalculateValue(double input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A26 token=0x6009A26 RVA=0x253C540");
    }

    [Token(Token = "0x6009A27")]
    [Address(RVA = "0x253C580", Offset = "0x253AF80", VA = "0x18253C580", Slot = "11")]
    public override void Add(Bonus bonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A27 token=0x6009A27 RVA=0x253C580");
    }

    [Token(Token = "0x6009A28")]
    [Address(RVA = "0x253C670", Offset = "0x253B070", VA = "0x18253C670", Slot = "13")]
    public override Bonus Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A28 token=0x6009A28 RVA=0x253C670");
    }
}
