// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20021B3")]
public interface IExchangeable
{
    [Token(Token = "0x17001F01")]
    [JsonIgnore]
    IExchangeRequirement[] Requirements
    {
        [Token(Token = "0x600D9D8")]
        get;
    }

    [Token(Token = "0x17001F02")]
    [JsonIgnore]
    Item Item
    {
        [Token(Token = "0x600D9D9")]
        get;
    }

    [Token(Token = "0x17001F03")]
    EMemberCategory MemberType
    {
        [Token(Token = "0x600D9DA")]
        get;
    }

    [Token(Token = "0x17001F04")]
    int CurrentItemCount
    {
        [Token(Token = "0x600D9DB")]
        get;
    }

    [Token(Token = "0x17001F05")]
    bool OnlyMoney
    {
        [Token(Token = "0x600D9DC")]
        get;
    }

    [Token(Token = "0x17001F06")]
    string Id
    {
        [Token(Token = "0x600D9DD")]
        get;
    }

    [Token(Token = "0x17001F07")]
    bool SellInOnePiece
    {
        [Token(Token = "0x600D9DE")]
        get;
    }

    [Token(Token = "0x17001F08")]
    DateTime EndTime
    {
        [Token(Token = "0x600D9DF")]
        get;
    }

    [Token(Token = "0x17001F09")]
    int BuyRestrictionMax
    {
        [Token(Token = "0x600D9E0")]
        get;
    }

    [Token(Token = "0x17001F0A")]
    int BuyRestrictionCurrent
    {
        [Token(Token = "0x600D9E1")]
        get;
        [Token(Token = "0x600D9E2")]
        set;
    }
}
