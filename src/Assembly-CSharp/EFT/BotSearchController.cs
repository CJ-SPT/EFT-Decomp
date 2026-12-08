// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C98")]
public sealed class BotSearchController : IPlayerSearchController, ISearchController
{
    [Token(Token = "0x400A725")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<Item> m_OnItemFound;

    [Token(Token = "0x400A726")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<SearchableItem> m_OnItemSearched;

    [Token(Token = "0x400A727")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnItemFullySearchedEvent;

    [Token(Token = "0x400A728")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly MongoID ProfileId__BackingField;

    [Token(Token = "0x400A729")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly IBindableListWithEvent<SearchContentOperation> SearchOperations__BackingField;

    [Token(Token = "0x17001C5C")]
    public MongoID ProfileId
    {
        [Token(Token = "0x600BD32")]
        [Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890", Slot = "10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD32 token=0x600BD32 RVA=0x90B890"); }
    }

    [Token(Token = "0x17001C5D")]
    public bool CanSearch
    {
        [Token(Token = "0x600BD33")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x0600BD33 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17001C5E")]
    public IBindableListWithEvent<SearchContentOperation> SearchOperations
    {
        [Token(Token = "0x600BD34")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BD34 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SearchOperations__BackingField;
        }
    }

    [Token(Token = "0x1400022F")]
    public event Action<Item> OnItemFound
    {
        [Token(Token = "0x600BD2C")]
        [Address(RVA = "0x90B270", Offset = "0x909C70", VA = "0x18090B270", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD2C token=0x600BD2C RVA=0x90B270"); }
        [Token(Token = "0x600BD2D")]
        [Address(RVA = "0x90B380", Offset = "0x909D80", VA = "0x18090B380", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD2D token=0x600BD2D RVA=0x90B380"); }
    }

    [Token(Token = "0x14000230")]
    public event Action<SearchableItem> OnItemSearched
    {
        [Token(Token = "0x600BD2E")]
        [Address(RVA = "0x90B490", Offset = "0x909E90", VA = "0x18090B490", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD2E token=0x600BD2E RVA=0x90B490"); }
        [Token(Token = "0x600BD2F")]
        [Address(RVA = "0x90B5A0", Offset = "0x909FA0", VA = "0x18090B5A0", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD2F token=0x600BD2F RVA=0x90B5A0"); }
    }

    [Token(Token = "0x14000231")]
    public event Action OnItemFullySearchedEvent
    {
        [Token(Token = "0x600BD30")]
        [Address(RVA = "0x90B6B0", Offset = "0x90A0B0", VA = "0x18090B6B0", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD30 token=0x600BD30 RVA=0x90B6B0"); }
        [Token(Token = "0x600BD31")]
        [Address(RVA = "0x90B7A0", Offset = "0x90A1A0", VA = "0x18090B7A0", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD31 token=0x600BD31 RVA=0x90B7A0"); }
    }

    [Token(Token = "0x600BD35")]
    [Address(RVA = "0x90B8B0", Offset = "0x90A2B0", VA = "0x18090B8B0")]
    internal BotSearchController(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD35 token=0x600BD35 RVA=0x90B8B0");
    }

    [Token(Token = "0x600BD36")]
    public void SetItemAsSearched<TItem>(TItem item)
        where TItem : SearchableItem, IItemInfoContainer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD36 token=0x600BD36 RVA=unavailable");
    }

    [Token(Token = "0x600BD37")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public void SetItemAsKnown(Item item, bool raiseEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD37 token=0x600BD37 RVA=0x6C2000");
    }

    [Token(Token = "0x600BD38")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "19")]
    public bool IsSearched(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD38 token=0x600BD38 RVA=0x746A10");
    }

    [Token(Token = "0x600BD39")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
    public bool ContainsUnknownItems(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD39 token=0x600BD39 RVA=0x6C3680");
    }

    [Token(Token = "0x600BD3A")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
    public bool CanStartNewSearchOperation()
    {
        // Reimplemented token=0x0600BD3A nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600BD3B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public void StopSearching(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD3B token=0x600BD3B RVA=0x6C2000");
    }

    [Token(Token = "0x600BD3C")]
    [Address(RVA = "0x90BA60", Offset = "0x90A460", VA = "0x18090BA60", Slot = "17")]
    public void SearchContents(SearchableItem searchableItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD3C token=0x600BD3C RVA=0x90BA60");
    }

    [Token(Token = "0x600BD3D")]
    [Address(RVA = "0x90A3C0", Offset = "0x908DC0", VA = "0x18090A3C0", Slot = "18")]
    public void OnItemFullySearched()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD3D token=0x600BD3D RVA=0x90A3C0");
    }

    [Token(Token = "0x600BD3E")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "21")]
    public bool IsItemKnown(Item item, [Optional] ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD3E token=0x600BD3E RVA=0x746A10");
    }

    [Token(Token = "0x600BD3F")]
    [Address(RVA = "0x90B010", Offset = "0x909A10", VA = "0x18090B010", Slot = "22")]
    public bool TryFindChangedContainer(ItemAddress address, out ItemInfo changedContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD3F token=0x600BD3F RVA=0x90B010");
    }

    [Token(Token = "0x600BD40")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "23")]
    public EObserverItemState GetObserverItemState(Item item, ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD40 token=0x600BD40 RVA=0x90B070");
    }
}
