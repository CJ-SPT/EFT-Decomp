// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001823")]
public sealed class SkillGroupLevelingBoostBonus : PercentageBonus
{
    [Token(Token = "0x40090E6")]
    [FieldOffset(Offset = "0x48")]
    public readonly ESkillClass SkillType;

    [Token(Token = "0x17001799")]
    public override Enum TargetType
    {
        [Token(Token = "0x6009A8E")]
        [Address(RVA = "0x2540FF0", Offset = "0x253F9F0", VA = "0x182540FF0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A8E token=0x6009A8E RVA=0x2540FF0"); }
    }

    [Token(Token = "0x1700179A")]
    public override EBonusType BonusType
    {
        [Token(Token = "0x6009A8F")]
        [Address(RVA = "0xDBAAC0", Offset = "0xDB94C0", VA = "0x180DBAAC0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A8F token=0x6009A8F RVA=0xDBAAC0"); }
    }

    [Token(Token = "0x6009A90")]
    [Address(RVA = "0x2541040", Offset = "0x253FA40", VA = "0x182541040", Slot = "5")]
    public override string GetValueFormat(bool isFutureBonus = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A90 token=0x6009A90 RVA=0x2541040");
    }

    [Token(Token = "0x6009A91")]
    [Address(RVA = "0x2541150", Offset = "0x253FB50", VA = "0x182541150")]
    public SkillGroupLevelingBoostBonus(BonusDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A91 token=0x6009A91 RVA=0x2541150");
    }

    [Token(Token = "0x6009A92")]
    [Address(RVA = "0x25411C0", Offset = "0x253FBC0", VA = "0x1825411C0", Slot = "12")]
    public override BonusDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A92 token=0x6009A92 RVA=0x25411C0");
    }
}
