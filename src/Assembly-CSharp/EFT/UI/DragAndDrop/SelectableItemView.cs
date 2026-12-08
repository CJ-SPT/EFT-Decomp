// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F07")]
public class SelectableItemView : BaseSelectableItemView
{
    [Token(Token = "0x4014666")]
    [FieldOffset(Offset = "0x2F8")]
    [SerializeField]
    private Image _selectedMarkBack;

    [Token(Token = "0x4014667")]
    [FieldOffset(Offset = "0x300")]
    [SerializeField]
    private GameObject _unavailableBorder;

    [Token(Token = "0x4014668")]
    [FieldOffset(Offset = "0x308")]
    private bool _available;

    [Token(Token = "0x4014669")]
    [FieldOffset(Offset = "0x310")]
    private string _tooltipText;

    [Token(Token = "0x17003C80")]
    protected Image SelectedMarkBack
    {
        [Token(Token = "0x60180A8")]
        [Address(RVA = "0x80AC40", Offset = "0x809640", VA = "0x18080AC40")]
        get
        {
            // Reimplemented token=0x060180A8 nativeRVA=0x80AC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedMarkBack;
        }
    }

    [Token(Token = "0x60180A9")]
    [Address(RVA = "0x18788D0", Offset = "0x18772D0", VA = "0x1818788D0")]
    public static SelectableItemView Create(
        Item item,
        SelectableItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180A9 token=0x60180A9 RVA=0x18788D0");
    }

    [Token(Token = "0x60180AA")]
    [Address(RVA = "0x14DA9E0", Offset = "0x14D93E0", VA = "0x1814DA9E0")]
    protected SelectableItemView NewSelectableItemView(
        Item item,
        SelectableItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180AA token=0x60180AA RVA=0x14DA9E0");
    }

    [Token(Token = "0x60180AB")]
    [Address(RVA = "0x1878A00", Offset = "0x1877400", VA = "0x181878A00", Slot = "73")]
    protected override void SetItemSelected(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180AB token=0x60180AB RVA=0x1878A00");
    }

    [Token(Token = "0x60180AC")]
    [Address(RVA = "0x1878A60", Offset = "0x1877460", VA = "0x181878A60", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180AC token=0x60180AC RVA=0x1878A60");
    }

    [Token(Token = "0x60180AD")]
    [Address(RVA = "0x1878AF0", Offset = "0x18774F0", VA = "0x181878AF0", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180AD token=0x60180AD RVA=0x1878AF0");
    }

    [Token(Token = "0x60180AE")]
    [Address(RVA = "0x1878CC0", Offset = "0x18776C0", VA = "0x181878CC0", Slot = "72")]
    protected override void SetAvailability(bool available, string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180AE token=0x60180AE RVA=0x1878CC0");
    }

    [Token(Token = "0x60180AF")]
    [Address(RVA = "0x1869210", Offset = "0x1867C10", VA = "0x181869210", Slot = "46")]
    protected override void UpdateScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180AF token=0x60180AF RVA=0x1869210");
    }

    [Token(Token = "0x60180B0")]
    [Address(RVA = "0x14DAA50", Offset = "0x14D9450", VA = "0x1814DAA50")]
    public SelectableItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B0 token=0x60180B0 RVA=0x14DAA50");
    }
}
