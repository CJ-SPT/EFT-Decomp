// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C9B")]
public sealed class ObservedPlayerSearchController : PlayerSearchController
{
    [Token(Token = "0x17001C5F")]
    public override bool CanSearch
    {
        [Token(Token = "0x600BD50")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
        get
        {
            // Reimplemented token=0x0600BD50 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600BD51")]
    [Address(RVA = "0x90CB30", Offset = "0x90B530", VA = "0x18090CB30")]
    internal ObservedPlayerSearchController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD51 token=0x600BD51 RVA=0x90CB30");
    }

    [Token(Token = "0x600BD52")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
    public override bool CanStartNewSearchOperation()
    {
        // Reimplemented token=0x0600BD52 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600BD53")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "20")]
    public override bool IsSearched(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD53 token=0x600BD53 RVA=0x746A10");
    }

    [Token(Token = "0x600BD54")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
    public override bool IsItemKnown(Item item, [Optional] ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD54 token=0x600BD54 RVA=0x746A10");
    }

    [Token(Token = "0x600BD55")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "21")]
    public override bool ContainsUnknownItems(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD55 token=0x600BD55 RVA=0x6C3680");
    }

    [Token(Token = "0x600BD56")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "22")]
    public override EObserverItemState GetObserverItemState(Item item, ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD56 token=0x600BD56 RVA=0x90B070");
    }

    [Token(Token = "0x600BD57")]
    [Address(RVA = "0x90B010", Offset = "0x909A10", VA = "0x18090B010", Slot = "23")]
    public override bool TryFindChangedContainer(ItemAddress address, out ItemInfo changedContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD57 token=0x600BD57 RVA=0x90B010");
    }

    [Token(Token = "0x600BD58")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    public override void SearchContents(SearchableItem searchableItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD58 token=0x600BD58 RVA=0x6C2000");
    }

    [Token(Token = "0x600BD59")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public override void StopSearching(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD59 token=0x600BD59 RVA=0x6C2000");
    }

    [Token(Token = "0x600BD5A")]
    public override void SetItemAsSearched<TItem>(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD5A token=0x600BD5A RVA=unavailable");
    }

    [Token(Token = "0x600BD5B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public override void SetItemAsKnown(Item item, bool raiseEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD5B token=0x600BD5B RVA=0x6C2000");
    }

    [Token(Token = "0x600BD5C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    protected override void StopSearchOperation(SearchContentOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD5C token=0x600BD5C RVA=0x6C2000");
    }
}
