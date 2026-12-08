// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C9A")]
public sealed class NetworkSearchController : PlayerSearchController
{
    [Token(Token = "0x400A72D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly ClientPlayer.ClientPlayerInventoryController _inventoryController;

    [Token(Token = "0x600BD49")]
    [Address(RVA = "0x90C810", Offset = "0x90B210", VA = "0x18090C810")]
    internal NetworkSearchController(Profile profile, ClientPlayer.ClientPlayerInventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD49 token=0x600BD49 RVA=0x90C810");
    }

    [Token(Token = "0x600BD4A")]
    [Address(RVA = "0x90C880", Offset = "0x90B280", VA = "0x18090C880", Slot = "16")]
    public override bool IsItemKnown(Item item, [Optional] ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD4A token=0x600BD4A RVA=0x90C880");
    }

    [Token(Token = "0x600BD4B")]
    [Address(RVA = "0x90C8D0", Offset = "0x90B2D0", VA = "0x18090C8D0", Slot = "20")]
    public override bool IsSearched(SearchableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD4B token=0x600BD4B RVA=0x90C8D0");
    }

    [Token(Token = "0x600BD4C")]
    public override void SetItemAsSearched<TItem>(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD4C token=0x600BD4C RVA=unavailable");
    }

    [Token(Token = "0x600BD4D")]
    [Address(RVA = "0x90C900", Offset = "0x90B300", VA = "0x18090C900", Slot = "43")]
    public override void SetItemAsKnown(Item item, bool raiseEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD4D token=0x600BD4D RVA=0x90C900");
    }

    [Token(Token = "0x600BD4E")]
    [Address(RVA = "0x90C940", Offset = "0x90B340", VA = "0x18090C940", Slot = "42")]
    protected override void StopSearchOperation(SearchContentOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD4E token=0x600BD4E RVA=0x90C940");
    }

    [Token(Token = "0x600BD4F")]
    [Address(RVA = "0x90CAD0", Offset = "0x90B4D0", VA = "0x18090CAD0", Slot = "22")]
    public override EObserverItemState GetObserverItemState(Item item, ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD4F token=0x600BD4F RVA=0x90CAD0");
    }
}
