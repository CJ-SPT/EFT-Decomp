// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x20005A3")]
public class BotItemDropper : BotData
{
    [Token(Token = "0x20005A4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4001ECA")]
        [FieldOffset(Offset = "0x10")]
        public Item itemToDrop;

        [Token(Token = "0x4001ECB")]
        [FieldOffset(Offset = "0x18")]
        public BotItemDropper _003C_003E4__this;

        [Token(Token = "0x60029FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029FB token=0x60029FB RVA=0x6C2000");
        }

        [Token(Token = "0x60029FC")]
        [Address(RVA = "0x1B27D50", Offset = "0x1B26750", VA = "0x181B27D50")]
        internal void _003CTryDoDrop_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029FC token=0x60029FC RVA=0x1B27D50");
        }
    }

    [Token(Token = "0x4001EC3")]
    private const float POSSIBLE_DROP_ITEM_PERIOD_SEC = 3f;

    [Token(Token = "0x4001EC4")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<Item> itemsListCache;

    [Token(Token = "0x4001EC5")]
    [FieldOffset(Offset = "0x20")]
    private Item _itemToDropNext;

    [Token(Token = "0x4001EC6")]
    [FieldOffset(Offset = "0x28")]
    private float _nextTimeDrop;

    [Token(Token = "0x4001EC7")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<string> _possibleItemsTIdsToDrop;

    [Token(Token = "0x4001EC8")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<Item> _itemsToDropCache;

    [Token(Token = "0x4001EC9")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<Item> m_OnItemDrop;

    [Token(Token = "0x1400004E")]
    public event Action<Item> OnItemDrop
    {
        [Token(Token = "0x60029F3")]
        [Address(RVA = "0x1B26D10", Offset = "0x1B25710", VA = "0x181B26D10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029F3 token=0x60029F3 RVA=0x1B26D10"); }
        [Token(Token = "0x60029F4")]
        [Address(RVA = "0x1B26E20", Offset = "0x1B25820", VA = "0x181B26E20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029F4 token=0x60029F4 RVA=0x1B26E20"); }
    }

    [Token(Token = "0x60029F5")]
    [Address(RVA = "0x1B26F30", Offset = "0x1B25930", VA = "0x181B26F30")]
    public BotItemDropper(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029F5 token=0x60029F5 RVA=0x1B26F30");
    }

    [Token(Token = "0x60029F6")]
    [Address(RVA = "0x1B27170", Offset = "0x1B25B70", VA = "0x181B27170")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029F6 token=0x60029F6 RVA=0x1B27170");
    }

    [Token(Token = "0x60029F7")]
    [Address(RVA = "0x1B27270", Offset = "0x1B25C70", VA = "0x181B27270")]
    public void RefreshItemToDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029F7 token=0x60029F7 RVA=0x1B27270");
    }

    [Token(Token = "0x60029F8")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void SetItemToDropNext(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029F8 token=0x60029F8 RVA=0x710A20");
    }

    [Token(Token = "0x60029F9")]
    [Address(RVA = "0x1B277E0", Offset = "0x1B261E0", VA = "0x181B277E0")]
    public void SetItemToDropNext(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029F9 token=0x60029F9 RVA=0x1B277E0");
    }

    [Token(Token = "0x60029FA")]
    [Address(RVA = "0x1B27900", Offset = "0x1B26300", VA = "0x181B27900")]
    public void TryDoDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029FA token=0x60029FA RVA=0x1B27900");
    }
}
