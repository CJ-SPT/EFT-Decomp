// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Insurance;

[Token(Token = "0x2004097")]
public class InsuranceSlotItemView : SlotItemView
{
    [Token(Token = "0x4015018")]
    [FieldOffset(Offset = "0x338")]
    [SerializeField]
    private Image _itemToInsureBorder;

    [Token(Token = "0x4015019")]
    [FieldOffset(Offset = "0x0")]
    private static InsuranceCompany _insurance;

    [Token(Token = "0x401501A")]
    [FieldOffset(Offset = "0x340")]
    private InsuredItem _insuredItem;

    [Token(Token = "0x17003D86")]
    private bool Insured
    {
        [Token(Token = "0x6018A30")]
        [Address(RVA = "0x1974200", Offset = "0x1972C00", VA = "0x181974200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A30 token=0x6018A30 RVA=0x1974200"); }
    }

    [Token(Token = "0x17003D87")]
    private bool InQueue
    {
        [Token(Token = "0x6018A31")]
        [Address(RVA = "0x1974270", Offset = "0x1972C70", VA = "0x181974270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A31 token=0x6018A31 RVA=0x1974270"); }
    }

    [Token(Token = "0x6018A32")]
    [Address(RVA = "0x19742E0", Offset = "0x1972CE0", VA = "0x1819742E0")]
    public static SlotItemView Create(
        Item item,
        ItemContext sourceContext,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext,
        SkillManager skills,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A32 token=0x6018A32 RVA=0x19742E0");
    }

    [Token(Token = "0x6018A33")]
    [Address(RVA = "0x1974410", Offset = "0x1972E10", VA = "0x181974410")]
    private InsuranceSlotItemView NewInsuranceSlotItemView(
        InsuredItem insuredItem,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext,
        SkillManager skills,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A33 token=0x6018A33 RVA=0x1974410");
    }

    [Token(Token = "0x6018A34")]
    [Address(RVA = "0x1974860", Offset = "0x1973260", VA = "0x181974860", Slot = "28")]
    protected override ItemContext CreateNewItemContext(ItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A34 token=0x6018A34 RVA=0x1974860");
    }

    [Token(Token = "0x6018A35")]
    [Address(RVA = "0x19748D0", Offset = "0x19732D0", VA = "0x1819748D0", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A35 token=0x6018A35 RVA=0x19748D0");
    }

    [Token(Token = "0x6018A36")]
    [Address(RVA = "0x1974A40", Offset = "0x1973440", VA = "0x181974A40", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A36 token=0x6018A36 RVA=0x1974A40");
    }

    [Token(Token = "0x6018A37")]
    [Address(RVA = "0x1974EA0", Offset = "0x19738A0", VA = "0x181974EA0", Slot = "44")]
    public override void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A37 token=0x6018A37 RVA=0x1974EA0");
    }

    [Token(Token = "0x6018A38")]
    [Address(RVA = "0x1974F50", Offset = "0x1973950", VA = "0x181974F50")]
    private void ChangeInsuranceQueueStatus(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A38 token=0x6018A38 RVA=0x1974F50");
    }

    [Token(Token = "0x6018A39")]
    [Address(RVA = "0x187ADB0", Offset = "0x18797B0", VA = "0x18187ADB0")]
    public InsuranceSlotItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A39 token=0x6018A39 RVA=0x187ADB0");
    }
}
