// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20021B2")]
public interface IExchangeRequirement
{
    [Token(Token = "0x17001EF9")]
    Item Item
    {
        [Token(Token = "0x600D9D0")]
        get;
    }

    [Token(Token = "0x17001EFA")]
    string TemplateId
    {
        [Token(Token = "0x600D9D1")]
        get;
    }

    [Token(Token = "0x17001EFB")]
    string ItemName
    {
        [Token(Token = "0x600D9D2")]
        get;
    }

    [Token(Token = "0x17001EFC")]
    int IntCount
    {
        [Token(Token = "0x600D9D3")]
        get;
    }

    [Token(Token = "0x17001EFD")]
    double PreciseCount
    {
        [Token(Token = "0x600D9D4")]
        get;
    }

    [Token(Token = "0x17001EFE")]
    bool OnlyFunctional
    {
        [Token(Token = "0x600D9D5")]
        get;
    }

    [Token(Token = "0x17001EFF")]
    bool IsEncoded
    {
        [Token(Token = "0x600D9D6")]
        get;
    }

    [Token(Token = "0x17001F00")]
    bool IsSpawnedInSession
    {
        [Token(Token = "0x600D9D7")]
        get;
    }
}
