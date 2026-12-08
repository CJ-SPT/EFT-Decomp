// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F08")]
public class SelectableSlotItemView : StaticSlotItemView
{
    [Token(Token = "0x401466A")]
    [FieldOffset(Offset = "0x338")]
    private SelectableItemContext _selectableContext;

    [Token(Token = "0x401466B")]
    [FieldOffset(Offset = "0x340")]
    private bool _available;

    [Token(Token = "0x401466C")]
    [FieldOffset(Offset = "0x348")]
    protected string _tooltipText;

    [Token(Token = "0x401466D")]
    [FieldOffset(Offset = "0x350")]
    protected Color _backgroundColor;

    [Token(Token = "0x17003C81")]
    public override ItemRotation ItemRotation
    {
        [Token(Token = "0x60180B6")]
        [Address(RVA = "0x109BF10", Offset = "0x109A910", VA = "0x18109BF10", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B6 token=0x60180B6 RVA=0x109BF10"); }
        [Token(Token = "0x60180B7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B7 token=0x60180B7 RVA=0x6C2000"); }
    }

    [Token(Token = "0x60180B1")]
    [Address(RVA = "0x1879000", Offset = "0x1877A00", VA = "0x181879000")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B1 token=0x60180B1 RVA=0x1879000");
    }

    [Token(Token = "0x60180B2")]
    [Address(RVA = "0x1879110", Offset = "0x1877B10", VA = "0x181879110")]
    protected SelectableSlotItemView NewSelectableSlotItemView(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext,
        SkillManager skills,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B2 token=0x60180B2 RVA=0x1879110");
    }

    [Token(Token = "0x60180B3")]
    [Address(RVA = "0x1879410", Offset = "0x1877E10", VA = "0x181879410")]
    private void SetAvailability(bool available, string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B3 token=0x60180B3 RVA=0x1879410");
    }

    [Token(Token = "0x60180B4")]
    [Address(RVA = "0x1879510", Offset = "0x1877F10", VA = "0x181879510", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B4 token=0x60180B4 RVA=0x1879510");
    }

    [Token(Token = "0x60180B5")]
    [Address(RVA = "0x18795B0", Offset = "0x1877FB0", VA = "0x1818795B0", Slot = "35")]
    protected override void UpdateStaticInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B5 token=0x60180B5 RVA=0x18795B0");
    }

    [Token(Token = "0x60180B8")]
    [Address(RVA = "0x1879700", Offset = "0x1878100", VA = "0x181879700", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B8 token=0x60180B8 RVA=0x1879700");
    }

    [Token(Token = "0x60180B9")]
    [Address(RVA = "0x1879810", Offset = "0x1878210", VA = "0x181879810", Slot = "48")]
    public override void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180B9 token=0x60180B9 RVA=0x1879810");
    }

    [Token(Token = "0x60180BA")]
    [Address(RVA = "0x1879880", Offset = "0x1878280", VA = "0x181879880")]
    public SelectableSlotItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180BA token=0x60180BA RVA=0x1879880");
    }
}
