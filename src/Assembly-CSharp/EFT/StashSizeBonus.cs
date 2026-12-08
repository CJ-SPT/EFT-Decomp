// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001825")]
public sealed class StashSizeBonus : SpecialBonus
{
    [Token(Token = "0x40090E8")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("templateId")]
    public MongoID TemplateId;

    [Token(Token = "0x40090E9")]
    [FieldOffset(Offset = "0x58")]
    [JsonIgnore]
    private Stash _item;

    [Token(Token = "0x1700179D")]
    public override EBonusType BonusType
    {
        [Token(Token = "0x6009A98")]
        [Address(RVA = "0xDBA9E0", Offset = "0xDB93E0", VA = "0x180DBA9E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A98 token=0x6009A98 RVA=0xDBA9E0"); }
    }

    [Token(Token = "0x1700179E")]
    [JsonIgnore]
    private Stash Item
    {
        [Token(Token = "0x6009A9A")]
        [Address(RVA = "0x2541700", Offset = "0x2540100", VA = "0x182541700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A9A token=0x6009A9A RVA=0x2541700"); }
    }

    [Token(Token = "0x6009A99")]
    [Address(RVA = "0x2541460", Offset = "0x253FE60", VA = "0x182541460", Slot = "5")]
    public override string GetValueFormat(bool isFutureBonus = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A99 token=0x6009A99 RVA=0x2541460");
    }

    [Token(Token = "0x6009A9B")]
    [Address(RVA = "0x2541960", Offset = "0x2540360", VA = "0x182541960")]
    public StashSizeBonus(BonusDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A9B token=0x6009A9B RVA=0x2541960");
    }

    [Token(Token = "0x6009A9C")]
    [Address(RVA = "0x2541A20", Offset = "0x2540420", VA = "0x182541A20", Slot = "11")]
    public override void Add(Bonus bonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A9C token=0x6009A9C RVA=0x2541A20");
    }

    [Token(Token = "0x6009A9D")]
    [Address(RVA = "0x2541B00", Offset = "0x2540500", VA = "0x182541B00", Slot = "12")]
    public override BonusDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A9D token=0x6009A9D RVA=0x2541B00");
    }
}
