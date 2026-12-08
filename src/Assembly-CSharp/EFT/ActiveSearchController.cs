// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C99")]
public sealed class ActiveSearchController : PlayerSearchController
{
    [Token(Token = "0x400A72A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly Dictionary<Item, ItemAddress> _knownItems;

    [Token(Token = "0x400A72B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly HashSet<Item> _temporaryKnownItems;

    [Token(Token = "0x400A72C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly HashSet<Item> _discoveredItems;

    [Token(Token = "0x600BD41")]
    [Address(RVA = "0x90BAA0", Offset = "0x90A4A0", VA = "0x18090BAA0")]
    internal ActiveSearchController(Profile profile, Player.PlayerInventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD41 token=0x600BD41 RVA=0x90BAA0");
    }

    [Token(Token = "0x600BD42")]
    [Address(RVA = "0x90BCC0", Offset = "0x90A6C0", VA = "0x18090BCC0")]
    private void UncoverContent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD42 token=0x600BD42 RVA=0x90BCC0");
    }

    [Token(Token = "0x600BD43")]
    [Address(RVA = "0x90C0D0", Offset = "0x90AAD0", VA = "0x18090C0D0", Slot = "16")]
    public override bool IsItemKnown(Item item, [Optional] ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD43 token=0x600BD43 RVA=0x90C0D0");
    }

    [Token(Token = "0x600BD44")]
    [Address(RVA = "0x90C440", Offset = "0x90AE40", VA = "0x18090C440")]
    public void SetItemAsTemporaryKnown(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD44 token=0x600BD44 RVA=0x90C440");
    }

    [Token(Token = "0x600BD45")]
    [Address(RVA = "0x90C4B0", Offset = "0x90AEB0", VA = "0x18090C4B0")]
    public void RemoveItemFromTemporaryKnown(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD45 token=0x600BD45 RVA=0x90C4B0");
    }

    [Token(Token = "0x600BD46")]
    [Address(RVA = "0x90C510", Offset = "0x90AF10", VA = "0x18090C510", Slot = "43")]
    public override void SetItemAsKnown(Item item, bool raiseEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD46 token=0x600BD46 RVA=0x90C510");
    }

    [Token(Token = "0x600BD47")]
    [Address(RVA = "0x90C6E0", Offset = "0x90B0E0", VA = "0x18090C6E0")]
    public void ForgetItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD47 token=0x600BD47 RVA=0x90C6E0");
    }

    [Token(Token = "0x600BD48")]
    [Address(RVA = "0x90C740", Offset = "0x90B140", VA = "0x18090C740")]
    private bool DiscoverItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD48 token=0x600BD48 RVA=0x90C740");
    }
}
