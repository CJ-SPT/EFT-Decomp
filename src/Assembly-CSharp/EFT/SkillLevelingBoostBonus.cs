// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001824")]
public sealed class SkillLevelingBoostBonus : PercentageBonus
{
    [Token(Token = "0x40090E7")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("skillName")]
    public ESkillId SkillName;

    [Token(Token = "0x1700179B")]
    public override Enum TargetType
    {
        [Token(Token = "0x6009A93")]
        [Address(RVA = "0x2541230", Offset = "0x253FC30", VA = "0x182541230", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A93 token=0x6009A93 RVA=0x2541230"); }
    }

    [Token(Token = "0x1700179C")]
    public override EBonusType BonusType
    {
        [Token(Token = "0x6009A94")]
        [Address(RVA = "0xDD5100", Offset = "0xDD3B00", VA = "0x180DD5100", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A94 token=0x6009A94 RVA=0xDD5100"); }
    }

    [Token(Token = "0x6009A95")]
    [Address(RVA = "0x2541280", Offset = "0x253FC80", VA = "0x182541280", Slot = "5")]
    public override string GetValueFormat(bool isFutureBonus = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A95 token=0x6009A95 RVA=0x2541280");
    }

    [Token(Token = "0x6009A96")]
    [Address(RVA = "0x2541390", Offset = "0x253FD90", VA = "0x182541390")]
    public SkillLevelingBoostBonus(BonusDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A96 token=0x6009A96 RVA=0x2541390");
    }

    [Token(Token = "0x6009A97")]
    [Address(RVA = "0x2541400", Offset = "0x253FE00", VA = "0x182541400", Slot = "12")]
    public override BonusDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A97 token=0x6009A97 RVA=0x2541400");
    }
}
