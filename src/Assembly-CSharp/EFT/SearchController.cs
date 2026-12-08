// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x2001C8F")]
public abstract class SearchController : ISearchController
{
    [Token(Token = "0x400A718")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<Item> m_OnItemFound;

    [Token(Token = "0x400A719")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<SearchableItem> m_OnItemSearched;

    [Token(Token = "0x400A71A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnItemFullySearchedEvent;

    [Token(Token = "0x17001C54")]
    public abstract bool CanSearch
    {
        [Token(Token = "0x600BCE8")]
        get;
    }

    [Token(Token = "0x14000229")]
    public event Action<Item> OnItemFound
    {
        [Token(Token = "0x600BCE2")]
        [Address(RVA = "0x9093C0", Offset = "0x907DC0", VA = "0x1809093C0", Slot = "9")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCE2 token=0x600BCE2 RVA=0x9093C0"); }
        [Token(Token = "0x600BCE3")]
        [Address(RVA = "0x9094D0", Offset = "0x907ED0", VA = "0x1809094D0", Slot = "10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCE3 token=0x600BCE3 RVA=0x9094D0"); }
    }

    [Token(Token = "0x1400022A")]
    public event Action<SearchableItem> OnItemSearched
    {
        [Token(Token = "0x600BCE4")]
        [Address(RVA = "0x9095E0", Offset = "0x907FE0", VA = "0x1809095E0", Slot = "11")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCE4 token=0x600BCE4 RVA=0x9095E0"); }
        [Token(Token = "0x600BCE5")]
        [Address(RVA = "0x9096F0", Offset = "0x9080F0", VA = "0x1809096F0", Slot = "12")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCE5 token=0x600BCE5 RVA=0x9096F0"); }
    }

    [Token(Token = "0x1400022B")]
    public event Action OnItemFullySearchedEvent
    {
        [Token(Token = "0x600BCE6")]
        [Address(RVA = "0x909800", Offset = "0x908200", VA = "0x180909800", Slot = "13")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCE6 token=0x600BCE6 RVA=0x909800"); }
        [Token(Token = "0x600BCE7")]
        [Address(RVA = "0x9098F0", Offset = "0x9082F0", VA = "0x1809098F0", Slot = "14")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCE7 token=0x600BCE7 RVA=0x9098F0"); }
    }

    [Token(Token = "0x600BCE9")]
    public abstract bool IsItemKnown(Item item, [Optional] ItemAddress itemAddress);

    [Token(Token = "0x600BCEA")]
    public abstract bool CanStartNewSearchOperation();

    [Token(Token = "0x600BCEB")]
    public abstract void SearchContents(SearchableItem searchableItem);

    [Token(Token = "0x600BCEC")]
    public abstract void StopSearching(MongoID itemId);

    [Token(Token = "0x600BCED")]
    public abstract bool IsSearched(SearchableItem item);

    [Token(Token = "0x600BCEE")]
    public abstract bool ContainsUnknownItems(SearchableItem item);

    [Token(Token = "0x600BCEF")]
    [Address(RVA = "0x9099E0", Offset = "0x9083E0", VA = "0x1809099E0", Slot = "22")]
    public virtual EObserverItemState GetObserverItemState(Item item, ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCEF token=0x600BCEF RVA=0x9099E0");
    }

    [Token(Token = "0x600BCF0")]
    [Address(RVA = "0x909BF0", Offset = "0x9085F0", VA = "0x180909BF0")]
    private bool IsForeignTransferAddress(ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCF0 token=0x600BCF0 RVA=0x909BF0");
    }

    [Token(Token = "0x600BCF1")]
    [Address(RVA = "0x909D80", Offset = "0x908780", VA = "0x180909D80", Slot = "23")]
    public virtual bool TryFindChangedContainer(ItemAddress address, [CanBeNull] out ItemInfo changedContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCF1 token=0x600BCF1 RVA=0x909D80");
    }

    [Token(Token = "0x600BCF2")]
    [Address(RVA = "0x90A2A0", Offset = "0x908CA0", VA = "0x18090A2A0")]
    private bool HiddenInsideAnotherAlivePlayer(ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCF2 token=0x600BCF2 RVA=0x90A2A0");
    }

    [Token(Token = "0x600BCF3")]
    [Address(RVA = "0x8E3730", Offset = "0x8E2130", VA = "0x1808E3730")]
    protected void InvokeItemFound(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCF3 token=0x600BCF3 RVA=0x8E3730");
    }

    [Token(Token = "0x600BCF4")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190")]
    protected void InvokeItemSearched(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCF4 token=0x600BCF4 RVA=0x89A190");
    }

    [Token(Token = "0x600BCF5")]
    [Address(RVA = "0x90A3C0", Offset = "0x908DC0", VA = "0x18090A3C0", Slot = "24")]
    public void OnItemFullySearched()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCF5 token=0x600BCF5 RVA=0x90A3C0");
    }

    [Token(Token = "0x600BCF6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected SearchController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCF6 token=0x600BCF6 RVA=0x6C2000");
    }
}
