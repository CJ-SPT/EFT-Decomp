// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038D4")]
public sealed class TransferItemHideoutAreaStashContextInteractions : BaseItemContextInteractions
{
    [Token(Token = "0x401243B")]
    [FieldOffset(Offset = "0x60")]
    private readonly bool _canAddToFavorites;

    [Token(Token = "0x401243C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EItemInfoButton> _areaStashInteractions;

    [Token(Token = "0x401243D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly IEnumerable<EItemInfoButton> _areaStashInteractionsWithoutFavorites;

    [Token(Token = "0x401243E")]
    [FieldOffset(Offset = "0x10")]
    private static readonly IEnumerable<EItemInfoButton> _inventoryStashInteractions;

    [Token(Token = "0x401243F")]
    [FieldOffset(Offset = "0x61")]
    private readonly bool _isPlayerStash;

    [Token(Token = "0x1700387D")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x6015BD9")]
        [Address(RVA = "0x15418D0", Offset = "0x15402D0", VA = "0x1815418D0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BD9 token=0x6015BD9 RVA=0x15418D0"); }
    }

    [Token(Token = "0x6015BDA")]
    [Address(RVA = "0x1541990", Offset = "0x1540390", VA = "0x181541990")]
    public TransferItemHideoutAreaStashContextInteractions(
        ItemContext itemContext,
        ItemUiContext itemUiContext,
        bool isPlayerStash,
        bool canAddToFavorites,
        Action closeAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BDA token=0x6015BDA RVA=0x1541990");
    }

    [Token(Token = "0x6015BDB")]
    [Address(RVA = "0x15419D0", Offset = "0x15403D0", VA = "0x1815419D0")]
    static TransferItemHideoutAreaStashContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BDB token=0x6015BDB RVA=0x15419D0");
    }
}
