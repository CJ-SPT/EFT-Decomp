// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C21")]
public sealed class FavoriteItemsStorage : HashSet<MongoID>
{
    [Token(Token = "0x2001C22")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400A44E")]
        [FieldOffset(Offset = "0x10")]
        public CompoundItem stashItem;

        [Token(Token = "0x600BB06")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB06 token=0x600BB06 RVA=0x6C2000");
        }

        [Token(Token = "0x600BB07")]
        [Address(RVA = "0x8E6070", Offset = "0x8E4A70", VA = "0x1808E6070")]
        internal bool _003CGetAllStashes_003Eb__0(CompoundItem s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB07 token=0x600BB07 RVA=0x8E6070");
        }
    }

    [Token(Token = "0x400A44D")]
    [FieldOffset(Offset = "0x48")]
    public readonly BindableEvent<Item> OnFavoriteItemsChanged;

    [Token(Token = "0x600BAFB")]
    [Address(RVA = "0x8E4DB0", Offset = "0x8E37B0", VA = "0x1808E4DB0")]
    public FavoriteItemsStorage(List<MongoID> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAFB token=0x600BAFB RVA=0x8E4DB0");
    }

    [Token(Token = "0x600BAFC")]
    [Address(RVA = "0x8E5030", Offset = "0x8E3A30", VA = "0x1808E5030")]
    public bool TryAddItemToFavorites(Item item, Inventory inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAFC token=0x600BAFC RVA=0x8E5030");
    }

    [Token(Token = "0x600BAFD")]
    [Address(RVA = "0x8E5200", Offset = "0x8E3C00", VA = "0x1808E5200")]
    private void GetItemsCount(Inventory inventory, string parentId, out int currentItemsCount, out int maxItemsCount, out string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAFD token=0x600BAFD RVA=0x8E5200");
    }

    [Token(Token = "0x600BAFE")]
    [Address(RVA = "0x8E5580", Offset = "0x8E3F80", VA = "0x1808E5580")]
    private IEnumerable<CompoundItem> GetAllStashes(Inventory inventory, string parentId, out EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAFE token=0x600BAFE RVA=0x8E5580");
    }

    [Token(Token = "0x600BAFF")]
    [Address(RVA = "0x8E5A10", Offset = "0x8E4410", VA = "0x1808E5A10")]
    private string GetErrorText(int maxItemsCount, EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAFF token=0x600BAFF RVA=0x8E5A10");
    }

    [Token(Token = "0x600BB00")]
    [Address(RVA = "0x8E5B10", Offset = "0x8E4510", VA = "0x1808E5B10")]
    private static int GetMaxItemsCount(EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB00 token=0x600BB00 RVA=0x8E5B10");
    }

    [Token(Token = "0x600BB01")]
    [Address(RVA = "0x8E5BF0", Offset = "0x8E45F0", VA = "0x1808E5BF0")]
    private bool AddItemToFavorites(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB01 token=0x600BB01 RVA=0x8E5BF0");
    }

    [Token(Token = "0x600BB02")]
    [Address(RVA = "0x8E5D20", Offset = "0x8E4720", VA = "0x1808E5D20")]
    public bool RemoveItemFromFavorites(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB02 token=0x600BB02 RVA=0x8E5D20");
    }

    [Token(Token = "0x600BB03")]
    [Address(RVA = "0x8E5E30", Offset = "0x8E4830", VA = "0x1808E5E30")]
    public bool CanAddItem(Item item, Inventory inventory, out string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB03 token=0x600BB03 RVA=0x8E5E30");
    }

    [Token(Token = "0x600BB04")]
    [Address(RVA = "0x8E5F00", Offset = "0x8E4900", VA = "0x1808E5F00")]
    [CompilerGenerated]
    private int _003CGetItemsCount_003Eb__3_0(CompoundItem stashItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB04 token=0x600BB04 RVA=0x8E5F00");
    }

    [Token(Token = "0x600BB05")]
    [Address(RVA = "0x8E5FB0", Offset = "0x8E49B0", VA = "0x1808E5FB0")]
    [CompilerGenerated]
    private bool _003CGetItemsCount_003Eb__3_1(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB05 token=0x600BB05 RVA=0x8E5FB0");
    }
}
