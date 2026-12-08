// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Insurance;

[Token(Token = "0x2004096")]
public sealed class InsuranceItemView : GridItemView
{
    [Token(Token = "0x4015015")]
    [FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    private Image _itemToInsureBorder;

    [Token(Token = "0x4015016")]
    [FieldOffset(Offset = "0x2E8")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x4015017")]
    [FieldOffset(Offset = "0x2F0")]
    private InsuredItem _insuredItem;

    [Token(Token = "0x17003D84")]
    private bool Insured
    {
        [Token(Token = "0x6018A26")]
        [Address(RVA = "0x1973390", Offset = "0x1971D90", VA = "0x181973390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A26 token=0x6018A26 RVA=0x1973390"); }
    }

    [Token(Token = "0x17003D85")]
    private bool InQueue
    {
        [Token(Token = "0x6018A27")]
        [Address(RVA = "0x19733D0", Offset = "0x1971DD0", VA = "0x1819733D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A27 token=0x6018A27 RVA=0x19733D0"); }
    }

    [Token(Token = "0x6018A28")]
    [Address(RVA = "0x1973410", Offset = "0x1971E10", VA = "0x181973410")]
    public static InsuranceItemView Create(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        [CanBeNull] FilterPanel filterPanel,
        [CanBeNull] IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A28 token=0x6018A28 RVA=0x1973410");
    }

    [Token(Token = "0x6018A29")]
    [Address(RVA = "0x1973550", Offset = "0x1971F50", VA = "0x181973550")]
    private InsuranceItemView NewInsuranceItemView(
        InsuredItem insuredItem,
        ItemContext sourceContext,
        ItemRotation rotation,
        IItemOwner itemOwner,
        ItemController itemController,
        [CanBeNull] FilterPanel filterPanel,
        [CanBeNull] IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A29 token=0x6018A29 RVA=0x1973550");
    }

    [Token(Token = "0x6018A2A")]
    [Address(RVA = "0x19739D0", Offset = "0x19723D0", VA = "0x1819739D0", Slot = "28")]
    protected override ItemContext CreateNewItemContext(ItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A2A token=0x6018A2A RVA=0x19739D0");
    }

    [Token(Token = "0x6018A2B")]
    [Address(RVA = "0x1973A40", Offset = "0x1972440", VA = "0x181973A40")]
    private void ChangeInsuranceQueueStatus(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A2B token=0x6018A2B RVA=0x1973A40");
    }

    [Token(Token = "0x6018A2C")]
    [Address(RVA = "0x1973B40", Offset = "0x1972540", VA = "0x181973B40", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A2C token=0x6018A2C RVA=0x1973B40");
    }

    [Token(Token = "0x6018A2D")]
    [Address(RVA = "0x1973FB0", Offset = "0x19729B0", VA = "0x181973FB0", Slot = "44")]
    public override void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A2D token=0x6018A2D RVA=0x1973FB0");
    }

    [Token(Token = "0x6018A2E")]
    [Address(RVA = "0x1974050", Offset = "0x1972A50", VA = "0x181974050", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A2E token=0x6018A2E RVA=0x1974050");
    }

    [Token(Token = "0x6018A2F")]
    [Address(RVA = "0x19741B0", Offset = "0x1972BB0", VA = "0x1819741B0")]
    public InsuranceItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A2F token=0x6018A2F RVA=0x19741B0");
    }
}
