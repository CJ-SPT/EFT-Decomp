// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.UI.Ragfair;

[Serializable]
[Token(Token = "0x200403C")]
public struct FilterRule
{
    [Token(Token = "0x4014D83")]
    [FieldOffset(Offset = "0x0")]
    public EViewListType ViewListType;

    [Token(Token = "0x4014D84")]
    [FieldOffset(Offset = "0x4")]
    public int Page;

    [Token(Token = "0x4014D85")]
    [FieldOffset(Offset = "0x8")]
    public int CurrencyType;

    [Token(Token = "0x4014D86")]
    [FieldOffset(Offset = "0xC")]
    public ESortType SortType;

    [Token(Token = "0x4014D87")]
    [FieldOffset(Offset = "0x10")]
    public bool SortDirection;

    [Token(Token = "0x4014D88")]
    [FieldOffset(Offset = "0x14")]
    public int PriceFrom;

    [Token(Token = "0x4014D89")]
    [FieldOffset(Offset = "0x18")]
    public int PriceTo;

    [Token(Token = "0x4014D8A")]
    [FieldOffset(Offset = "0x1C")]
    public int QuantityFrom;

    [Token(Token = "0x4014D8B")]
    [FieldOffset(Offset = "0x20")]
    public int QuantityTo;

    [Token(Token = "0x4014D8C")]
    [FieldOffset(Offset = "0x24")]
    public int ConditionFrom;

    [Token(Token = "0x4014D8D")]
    [FieldOffset(Offset = "0x28")]
    public int ConditionTo;

    [Token(Token = "0x4014D8E")]
    [FieldOffset(Offset = "0x2C")]
    public bool OneHourExpiration;

    [Token(Token = "0x4014D8F")]
    [FieldOffset(Offset = "0x2D")]
    public bool RemoveBartering;

    [Token(Token = "0x4014D90")]
    [FieldOffset(Offset = "0x30")]
    public int OfferOwnerType;

    [Token(Token = "0x4014D91")]
    [FieldOffset(Offset = "0x34")]
    public bool OnlyFunctional;

    [Token(Token = "0x4014D92")]
    [FieldOffset(Offset = "0x38")]
    public long OfferId;

    [Token(Token = "0x4014D93")]
    [FieldOffset(Offset = "0x40")]
    public string FilterSearchId;

    [Token(Token = "0x4014D94")]
    [FieldOffset(Offset = "0x48")]
    public string LinkedSearchId;

    [Token(Token = "0x4014D95")]
    [FieldOffset(Offset = "0x50")]
    public string NeededSearchId;

    [NonSerialized]
    [Token(Token = "0x4014D96")]
    [FieldOffset(Offset = "0x58")]
    public string BuildName;

    [Token(Token = "0x4014D97")]
    [FieldOffset(Offset = "0x60")]
    public Dictionary<string, int> BuildItems;

    [Token(Token = "0x4014D98")]
    [FieldOffset(Offset = "0x68")]
    public int BuildCount;

    [Token(Token = "0x4014D99")]
    [FieldOffset(Offset = "0x70")]
    private string _handbookId;

    [Token(Token = "0x17003D31")]
    public string HandbookId
    {
        [Token(Token = "0x60187DA")]
        [Address(RVA = "0x1937E20", Offset = "0x1936820", VA = "0x181937E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187DA token=0x60187DA RVA=0x1937E20"); }
        [Token(Token = "0x60187DB")]
        [Address(RVA = "0x1937F30", Offset = "0x1936930", VA = "0x181937F30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187DB token=0x60187DB RVA=0x1937F30"); }
    }

    [Token(Token = "0x17003D32")]
    public BuildItemSearchValue BuildSearch
    {
        [Token(Token = "0x60187DC")]
        [Address(RVA = "0x1938060", Offset = "0x1936A60", VA = "0x181938060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187DC token=0x60187DC RVA=0x1938060"); }
    }

    [Token(Token = "0x17003D33")]
    public bool AnyIdSearch
    {
        [Token(Token = "0x60187DE")]
        [Address(RVA = "0x1938340", Offset = "0x1936D40", VA = "0x181938340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187DE token=0x60187DE RVA=0x1938340"); }
    }

    [Token(Token = "0x60187DD")]
    [Address(RVA = "0x1938160", Offset = "0x1936B60", VA = "0x181938160")]
    public bool ShowFilterChange(FilterRule rule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187DD token=0x60187DD RVA=0x1938160");
    }

    [Token(Token = "0x60187DF")]
    [Address(RVA = "0x1938380", Offset = "0x1936D80", VA = "0x181938380")]
    public void ClearBuildFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187DF token=0x60187DF RVA=0x1938380");
    }

    [Token(Token = "0x60187E0")]
    [Address(RVA = "0x19384B0", Offset = "0x1936EB0", VA = "0x1819384B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E0 token=0x60187E0 RVA=0x19384B0");
    }
}
