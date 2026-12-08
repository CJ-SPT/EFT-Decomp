// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x2002561")]
public interface IProductionStorage
{
    [Token(Token = "0x170021D1")]
    bool AnyItemsReady
    {
        [Token(Token = "0x600EAAA")]
        get;
    }

    [Token(Token = "0x170021D2")]
    bool Fulfilled
    {
        [Token(Token = "0x600EAAB")]
        get;
    }

    [Token(Token = "0x170021D3")]
    int CompleteItemsCount
    {
        [Token(Token = "0x600EAAC")]
        get;
    }

    [Token(Token = "0x170021D4")]
    int EarliestCompleteTime
    {
        [Token(Token = "0x600EAAD")]
        get;
    }

    [Token(Token = "0x140002B8")]
    event Action<IProductionStorage> OnCompleteItemsCountChanged;

    [Token(Token = "0x600EAAE")]
    void AddItem(string scheme, Item item);

    [Token(Token = "0x600EAAF")]
    void SetItems(string scheme, IEnumerable<Item> items, int completeTime);

    [Token(Token = "0x600EAB0")]
    int GetItemsCount(string scheme);

    [Token(Token = "0x600EAB1")]
    int GetItemsLimit(string scheme);

    [Token(Token = "0x600EAB2")]
    List<Item> GetItems(string scheme);

    [Token(Token = "0x600EAB3")]
    (string, List<Item>) FindCompleteItems();

    [Token(Token = "0x600EAB4")]
    void Clear(string scheme);

    [Token(Token = "0x600EAB5")]
    void InitStorage(IEnumerable<BaseHideoutScheme> schemes);

    [Token(Token = "0x600EAB6")]
    void SetAdditionalProductionLimit(int additionalLimit);
}
