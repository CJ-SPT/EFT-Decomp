// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200180D")]
public abstract class Bonus
{
    [Token(Token = "0x40090C4")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID Id__BackingField;

    [Token(Token = "0x40090C5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private double Value__BackingField;

    [Token(Token = "0x40090C6")]
    [FieldOffset(Offset = "0x30")]
    public readonly bool IsVisible;

    [Token(Token = "0x40090C7")]
    [FieldOffset(Offset = "0x31")]
    public readonly bool Passive;

    [Token(Token = "0x40090C8")]
    [FieldOffset(Offset = "0x32")]
    public readonly bool Production;

    [Token(Token = "0x40090C9")]
    [FieldOffset(Offset = "0x38")]
    public readonly string Icon;

    [Token(Token = "0x17001774")]
    public MongoID Id
    {
        [Token(Token = "0x6009A0F")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A0F token=0x6009A0F RVA=0x7FA000"); }
        [Token(Token = "0x6009A10")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A10 token=0x6009A10 RVA=0x7FA020"); }
    }

    [Token(Token = "0x17001775")]
    public double Value
    {
        [Token(Token = "0x6009A11")]
        [Address(RVA = "0x1064C60", Offset = "0x1063660", VA = "0x181064C60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009A11 nativeRVA=0x1064C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
        [Token(Token = "0x6009A12")]
        [Address(RVA = "0x253BE40", Offset = "0x253A840", VA = "0x18253BE40")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06009A12 nativeRVA=0x253BE40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Value__BackingField = value;
        }
    }

    [Token(Token = "0x17001776")]
    public abstract EBonusType BonusType
    {
        [Token(Token = "0x6009A13")]
        get;
    }

    [Token(Token = "0x17001777")]
    public virtual Enum TargetType
    {
        [Token(Token = "0x6009A15")]
        [Address(RVA = "0x253BEC0", Offset = "0x253A8C0", VA = "0x18253BEC0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A15 token=0x6009A15 RVA=0x253BEC0"); }
    }

    [Token(Token = "0x17001778")]
    public virtual double ResultValue
    {
        [Token(Token = "0x6009A16")]
        [Address(RVA = "0x1064C60", Offset = "0x1063660", VA = "0x181064C60", Slot = "7")]
        get
        {
            // Reimplemented token=0x06009A16 nativeRVA=0x1064C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
    }

    [Token(Token = "0x17001779")]
    public virtual string LocalizationKey
    {
        [Token(Token = "0x6009A18")]
        [Address(RVA = "0x253BF20", Offset = "0x253A920", VA = "0x18253BF20", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A18 token=0x6009A18 RVA=0x253BF20"); }
    }

    [Token(Token = "0x1700177A")]
    public virtual bool IsPositive
    {
        [Token(Token = "0x6009A19")]
        [Address(RVA = "0x253BFE0", Offset = "0x253A9E0", VA = "0x18253BFE0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A19 token=0x6009A19 RVA=0x253BFE0"); }
    }

    [Token(Token = "0x6009A14")]
    [Address(RVA = "0x253BE50", Offset = "0x253A850", VA = "0x18253BE50", Slot = "5")]
    public virtual string GetValueFormat(bool isFutureBonus = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A14 token=0x6009A14 RVA=0x253BE50");
    }

    [Token(Token = "0x6009A17")]
    public abstract double CalculateValue(double input);

    [Token(Token = "0x6009A1A")]
    [Address(RVA = "0x253BFF0", Offset = "0x253A9F0", VA = "0x18253BFF0")]
    protected Bonus(BonusDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A1A token=0x6009A1A RVA=0x253BFF0");
    }

    [Token(Token = "0x6009A1B")]
    [Address(RVA = "0x253C1E0", Offset = "0x253ABE0", VA = "0x18253C1E0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A1B token=0x6009A1B RVA=0x253C1E0");
    }

    [Token(Token = "0x6009A1C")]
    [Address(RVA = "0x253C2B0", Offset = "0x253ACB0", VA = "0x18253C2B0", Slot = "11")]
    public virtual void Add(Bonus bonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A1C token=0x6009A1C RVA=0x253C2B0");
    }

    [Token(Token = "0x6009A1D")]
    [Address(RVA = "0x253C2E0", Offset = "0x253ACE0", VA = "0x18253C2E0", Slot = "12")]
    public virtual BonusDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A1D token=0x6009A1D RVA=0x253C2E0");
    }

    [Token(Token = "0x6009A1E")]
    [Address(RVA = "0x253C430", Offset = "0x253AE30", VA = "0x18253C430", Slot = "13")]
    public virtual Bonus Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A1E token=0x6009A1E RVA=0x253C430");
    }
}
