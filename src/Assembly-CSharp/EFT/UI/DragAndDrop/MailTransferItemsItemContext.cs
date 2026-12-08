// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EFA")]
public sealed class MailTransferItemsItemContext : ItemContext
{
    [Token(Token = "0x4014630")]
    [FieldOffset(Offset = "0x68")]
    private readonly IReadOnlyDictionary<Item, TimeSpan> _itemExpirationTimeDict;

    [Token(Token = "0x6018048")]
    [Address(RVA = "0x1871D00", Offset = "0x1870700", VA = "0x181871D00")]
    public MailTransferItemsItemContext(IReadOnlyDictionary<Item, TimeSpan> itemExpirationTimeDict, Item item, EItemViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018048 token=0x6018048 RVA=0x1871D00");
    }

    [Token(Token = "0x6018049")]
    [Address(RVA = "0x1871DE0", Offset = "0x18707E0", VA = "0x181871DE0")]
    private MailTransferItemsItemContext(Item item, MailTransferItemsItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018049 token=0x6018049 RVA=0x1871DE0");
    }

    [Token(Token = "0x601804A")]
    [Address(RVA = "0x1871ED0", Offset = "0x18708D0", VA = "0x181871ED0", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601804A token=0x601804A RVA=0x1871ED0");
    }

    [Token(Token = "0x601804B")]
    [Address(RVA = "0x1871FF0", Offset = "0x18709F0", VA = "0x181871FF0")]
    public bool TryGetExpirationTime(Item item, out TimeSpan time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601804B token=0x601804B RVA=0x1871FF0");
    }
}
