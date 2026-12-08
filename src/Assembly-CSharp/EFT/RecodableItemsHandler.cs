// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20018F7")]
public class RecodableItemsHandler
{
    [Token(Token = "0x40093FE")]
    [FieldOffset(Offset = "0x10")]
    private Player _player;

    [Token(Token = "0x40093FF")]
    [FieldOffset(Offset = "0x18")]
    private List<IRecodableItem> recodableItems;

    [Token(Token = "0x6009ED0")]
    [Address(RVA = "0x25965C0", Offset = "0x2594FC0", VA = "0x1825965C0")]
    public RecodableItemsHandler(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED0 token=0x6009ED0 RVA=0x25965C0");
    }

    [Token(Token = "0x6009ED1")]
    [Address(RVA = "0x25967F0", Offset = "0x25951F0", VA = "0x1825967F0")]
    private void InitializeRecodableHandlers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED1 token=0x6009ED1 RVA=0x25967F0");
    }

    [Token(Token = "0x6009ED2")]
    [Address(RVA = "0x2596AE0", Offset = "0x25954E0", VA = "0x182596AE0")]
    private void OnAddItem(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED2 token=0x6009ED2 RVA=0x2596AE0");
    }

    [Token(Token = "0x6009ED3")]
    [Address(RVA = "0x2596C10", Offset = "0x2595610", VA = "0x182596C10")]
    private void OnRemoveItem(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED3 token=0x6009ED3 RVA=0x2596C10");
    }

    [Token(Token = "0x6009ED4")]
    public T GetRecodableComponent<T>()
        where T : RecodableComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED4 token=0x6009ED4 RVA=unavailable");
    }

    [Token(Token = "0x6009ED5")]
    public bool TryToGetRecodableComponent<T>(out T component)
        where T : RecodableComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED5 token=0x6009ED5 RVA=unavailable");
    }

    [Token(Token = "0x6009ED6")]
    public List<T> GetRecodableComponents<T>()
        where T : RecodableComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED6 token=0x6009ED6 RVA=unavailable");
    }
}
