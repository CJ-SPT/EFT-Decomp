// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C92")]
public abstract class PlayerSearchController : SearchController, IPlayerSearchController, ISearchController
{
    [Token(Token = "0x2001C93")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400A71F")]
        [FieldOffset(Offset = "0x10")]
        public PlayerSearchController _003C_003E4__this;

        [Token(Token = "0x400A720")]
        [FieldOffset(Offset = "0x18")]
        public SearchContentOperation searchContentOperation;

        [Token(Token = "0x600BD18")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD18 token=0x600BD18 RVA=0x6C2000");
        }

        [Token(Token = "0x600BD19")]
        [Address(RVA = "0x90AEC0", Offset = "0x9098C0", VA = "0x18090AEC0")]
        internal void _003CSearchContents_003Eb__0(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD19 token=0x600BD19 RVA=0x90AEC0");
        }
    }

    [Token(Token = "0x2001C94")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x400A721")]
        [FieldOffset(Offset = "0x10")]
        public MongoID itemId;

        [Token(Token = "0x600BD1A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD1A token=0x600BD1A RVA=0x6C2000");
        }

        [Token(Token = "0x600BD1B")]
        [Address(RVA = "0x90AF00", Offset = "0x909900", VA = "0x18090AF00")]
        internal bool _003CStopSearching_003Eb__0(SearchContentOperation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD1B token=0x600BD1B RVA=0x90AF00");
        }
    }

    [Token(Token = "0x400A71B")]
    [FieldOffset(Offset = "0x28")]
    private readonly Profile _profile;

    [Token(Token = "0x400A71C")]
    [FieldOffset(Offset = "0x30")]
    private readonly Player.PlayerInventoryController _inventoryController;

    [Token(Token = "0x400A71D")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<SearchableItem> _searchedItems;

    [Token(Token = "0x400A71E")]
    [FieldOffset(Offset = "0x40")]
    private readonly BindableList<SearchContentOperation> _searchOperationsList;

    [Token(Token = "0x17001C58")]
    public IBindableListWithEvent<SearchContentOperation> SearchOperations
    {
        [Token(Token = "0x600BD0B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD0B token=0x600BD0B RVA=0x7397A0"); }
    }

    [Token(Token = "0x17001C59")]
    public MongoID ProfileId
    {
        [Token(Token = "0x600BD0C")]
        [Address(RVA = "0x90A3E0", Offset = "0x908DE0", VA = "0x18090A3E0", Slot = "31")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD0C token=0x600BD0C RVA=0x90A3E0"); }
    }

    [Token(Token = "0x17001C5A")]
    public override bool CanSearch
    {
        [Token(Token = "0x600BD0D")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "15")]
        get
        {
            // Reimplemented token=0x0600BD0D nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x600BD0E")]
    [Address(RVA = "0x90A480", Offset = "0x908E80", VA = "0x18090A480")]
    internal PlayerSearchController(Profile profile, Player.PlayerInventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD0E token=0x600BD0E RVA=0x90A480");
    }

    [Token(Token = "0x600BD0F")]
    [Address(RVA = "0x90A6C0", Offset = "0x9090C0", VA = "0x18090A6C0", Slot = "18")]
    public override void SearchContents(SearchableItem searchableItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD0F token=0x600BD0F RVA=0x90A6C0");
    }

    [Token(Token = "0x600BD10")]
    [Address(RVA = "0x90A8B0", Offset = "0x9092B0", VA = "0x18090A8B0", Slot = "19")]
    public override void StopSearching(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD10 token=0x600BD10 RVA=0x90A8B0");
    }

    [Token(Token = "0x600BD11")]
    [Address(RVA = "0x90AA10", Offset = "0x909410", VA = "0x18090AA10", Slot = "17")]
    public override bool CanStartNewSearchOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD11 token=0x600BD11 RVA=0x90AA10");
    }

    [Token(Token = "0x600BD12")]
    public virtual void SetItemAsSearched<TItem>(TItem item)
        where TItem : SearchableItem, IItemInfoContainer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD12 token=0x600BD12 RVA=unavailable");
    }

    [Token(Token = "0x600BD13")]
    [Address(RVA = "0x90AAC0", Offset = "0x9094C0", VA = "0x18090AAC0", Slot = "20")]
    public override bool IsSearched(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD13 token=0x600BD13 RVA=0x90AAC0");
    }

    [Token(Token = "0x600BD14")]
    protected virtual void UncoverItem<TItem>(TItem item)
        where TItem : SearchableItem, IItemInfoContainer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD14 token=0x600BD14 RVA=unavailable");
    }

    [Token(Token = "0x600BD15")]
    [Address(RVA = "0x90AB20", Offset = "0x909520", VA = "0x18090AB20", Slot = "42")]
    protected virtual void StopSearchOperation(SearchContentOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD15 token=0x600BD15 RVA=0x90AB20");
    }

    [Token(Token = "0x600BD16")]
    [Address(RVA = "0x90AB50", Offset = "0x909550", VA = "0x18090AB50", Slot = "21")]
    public override bool ContainsUnknownItems(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD16 token=0x600BD16 RVA=0x90AB50");
    }

    [Token(Token = "0x600BD17")]
    public abstract void SetItemAsKnown(Item item, bool raiseEvents);
}
