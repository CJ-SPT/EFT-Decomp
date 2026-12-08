// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C97")]
public abstract class FakeSearchController : SearchController
{
    [Token(Token = "0x400A724")]
    [FieldOffset(Offset = "0x28")]
    private readonly bool _searchResult;

    [Token(Token = "0x17001C5B")]
    public override bool CanSearch
    {
        [Token(Token = "0x600BD25")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
        get
        {
            // Reimplemented token=0x0600BD25 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600BD26")]
    [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
    protected FakeSearchController(bool searchResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD26 token=0x600BD26 RVA=0x90B200");
    }

    [Token(Token = "0x600BD27")]
    [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "20")]
    public override bool IsSearched(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD27 token=0x600BD27 RVA=0x90B210");
    }

    [Token(Token = "0x600BD28")]
    [Address(RVA = "0x90B220", Offset = "0x909C20", VA = "0x18090B220", Slot = "21")]
    public override bool ContainsUnknownItems(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD28 token=0x600BD28 RVA=0x90B220");
    }

    [Token(Token = "0x600BD29")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
    public override bool CanStartNewSearchOperation()
    {
        // Reimplemented token=0x0600BD29 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600BD2A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public override void StopSearching(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD2A token=0x600BD2A RVA=0x6C2000");
    }

    [Token(Token = "0x600BD2B")]
    [Address(RVA = "0x90B230", Offset = "0x909C30", VA = "0x18090B230", Slot = "18")]
    public override void SearchContents(SearchableItem searchableItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD2B token=0x600BD2B RVA=0x90B230");
    }
}
