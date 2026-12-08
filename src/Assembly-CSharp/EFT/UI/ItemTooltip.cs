// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003939")]
public sealed class ItemTooltip : SimpleTooltip
{
    [Token(Token = "0x40126A5")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _itemObject;

    [Token(Token = "0x40126A6")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private RagfairOfferItemView _itemView;

    [Token(Token = "0x170038CB")]
    public RagfairOfferItemView ItemView
    {
        [Token(Token = "0x6015E37")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        get
        {
            // Reimplemented token=0x06015E37 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._itemView;
        }
    }

    [Token(Token = "0x6015E38")]
    [Address(RVA = "0x159AD60", Offset = "0x1599760", VA = "0x18159AD60")]
    public void Show(
        string text,
        float delay,
        Offer offer,
        Item item,
        InventoryController inventoryController,
        ItemUiContext itemUiContext,
        InsuranceCompany insuranceCompany
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E38 token=0x6015E38 RVA=0x159AD60");
    }

    [Token(Token = "0x6015E39")]
    [Address(RVA = "0x159AE30", Offset = "0x1599830", VA = "0x18159AE30", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E39 token=0x6015E39 RVA=0x159AE30");
    }

    [Token(Token = "0x6015E3A")]
    [Address(RVA = "0x159AF20", Offset = "0x1599920", VA = "0x18159AF20")]
    public ItemTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E3A token=0x6015E3A RVA=0x159AF20");
    }
}
