// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C90")]
public interface IPlayerSearchController : ISearchController
{
    [Token(Token = "0x17001C55")]
    MongoID ProfileId
    {
        [Token(Token = "0x600BCFD")]
        get;
    }

    [Token(Token = "0x17001C56")]
    bool CanSearch
    {
        [Token(Token = "0x600BCFE")]
        get;
    }

    [Token(Token = "0x17001C57")]
    IBindableListWithEvent<SearchContentOperation> SearchOperations
    {
        [Token(Token = "0x600BCFF")]
        get;
    }

    [Token(Token = "0x1400022C")]
    event Action<Item> OnItemFound;

    [Token(Token = "0x1400022D")]
    event Action<SearchableItem> OnItemSearched;

    [Token(Token = "0x1400022E")]
    event Action OnItemFullySearchedEvent;

    [Token(Token = "0x600BD00")]
    void SetItemAsSearched<TItem>(TItem item)
        where TItem : SearchableItem, IItemInfoContainer;

    [Token(Token = "0x600BD01")]
    void SetItemAsKnown(Item item, bool raiseEvents);

    [Token(Token = "0x600BD02")]
    bool CanStartNewSearchOperation();

    [Token(Token = "0x600BD03")]
    void StopSearching(MongoID itemId);

    [Token(Token = "0x600BD04")]
    void SearchContents(SearchableItem searchableItem);

    [Token(Token = "0x600BD05")]
    void OnItemFullySearched();
}
