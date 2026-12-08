// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x200265A")]
[JsonObject(MemberSerialization.OptIn)]
public struct HideoutItemReference : IExchangeable
{
    [Token(Token = "0x400D703")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private IExchangeRequirement[] Requirements__BackingField;

    [Token(Token = "0x400D704")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private Item Item__BackingField;

    [Token(Token = "0x400D705")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly bool OnlyMoney__BackingField;

    [Token(Token = "0x400D706")]
    [FieldOffset(Offset = "0x11")]
    [CompilerGenerated]
    private readonly bool SellInOnePiece__BackingField;

    [Token(Token = "0x400D707")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int BuyRestrictionMax__BackingField;

    [Token(Token = "0x400D708")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int BuyRestrictionCurrent__BackingField;

    [Token(Token = "0x400D709")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("count")]
    public int Count;

    [Token(Token = "0x400D70A")]
    [FieldOffset(Offset = "0x20")]
    public bool RemoveReferenceItem;

    [Token(Token = "0x400D70B")]
    [FieldOffset(Offset = "0x21")]
    [JsonIgnore]
    public bool IsTool;

    [Token(Token = "0x170022D4")]
    public IExchangeRequirement[] Requirements
    {
        [Token(Token = "0x600F073")]
        [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F073 token=0x600F073 RVA=0x9B4CF0"); }
        [Token(Token = "0x600F074")]
        [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F074 token=0x600F074 RVA=0xAB4690"); }
    }

    [Token(Token = "0x170022D5")]
    public EMemberCategory MemberType
    {
        [Token(Token = "0x600F075")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F075 token=0x600F075 RVA=0xB5BA30"); }
    }

    [Token(Token = "0x170022D6")]
    public int CurrentItemCount
    {
        [Token(Token = "0x600F076")]
        [Address(RVA = "0xDBB410", Offset = "0xDB9E10", VA = "0x180DBB410", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F076 token=0x600F076 RVA=0xDBB410"); }
    }

    [Token(Token = "0x170022D7")]
    public Item Item
    {
        [Token(Token = "0x600F077")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20", Slot = "5")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F077 token=0x600F077 RVA=0x911A20"); }
        [Token(Token = "0x600F078")]
        [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F078 token=0x600F078 RVA=0x911A30"); }
    }

    [Token(Token = "0x170022D8")]
    [JsonProperty("id")]
    public string Id
    {
        [Token(Token = "0x600F079")]
        [Address(RVA = "0xDBB450", Offset = "0xDB9E50", VA = "0x180DBB450", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F079 token=0x600F079 RVA=0xDBB450"); }
    }

    [Token(Token = "0x170022D9")]
    public string TemplateId
    {
        [Token(Token = "0x600F07A")]
        [Address(RVA = "0xDBB460", Offset = "0xDB9E60", VA = "0x180DBB460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F07A token=0x600F07A RVA=0xDBB460"); }
    }

    [Token(Token = "0x170022DA")]
    public readonly bool OnlyMoney
    {
        [Token(Token = "0x600F07B")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F07B token=0x600F07B RVA=0x805030"); }
    }

    [Token(Token = "0x170022DB")]
    public readonly bool SellInOnePiece
    {
        [Token(Token = "0x600F07C")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600", Slot = "10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F07C token=0x600F07C RVA=0xDBB600"); }
    }

    [Token(Token = "0x170022DC")]
    public DateTime EndTime
    {
        [Token(Token = "0x600F07D")]
        [Address(RVA = "0xDBB610", Offset = "0xDBA010", VA = "0x180DBB610", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F07D token=0x600F07D RVA=0xDBB610"); }
    }

    [Token(Token = "0x170022DD")]
    public int BuyRestrictionMax
    {
        [Token(Token = "0x600F07E")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "12")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F07E token=0x600F07E RVA=0x871A20"); }
        [Token(Token = "0x600F07F")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F07F token=0x600F07F RVA=0x871A30"); }
    }

    [Token(Token = "0x170022DE")]
    public int BuyRestrictionCurrent
    {
        [Token(Token = "0x600F080")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "13")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F080 token=0x600F080 RVA=0x78F5F0"); }
        [Token(Token = "0x600F081")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760", Slot = "14")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F081 token=0x600F081 RVA=0x7D6760"); }
    }
}
