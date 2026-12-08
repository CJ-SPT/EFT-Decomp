// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003ACD")]
public class EquipmentTab : UIElement
{
    [Token(Token = "0x4012F83")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SlotView _earpieceSlot;

    [Token(Token = "0x4012F84")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private SlotView _headwearSlot;

    [Token(Token = "0x4012F85")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private SlotView _faceCoverSlot;

    [Token(Token = "0x4012F86")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SlotView _armbandSlot;

    [Token(Token = "0x4012F87")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private SlotView _armorSlot;

    [Token(Token = "0x4012F88")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private SlotView _eyewearSlot;

    [Token(Token = "0x4012F89")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SlotView _primaryWeaponSlot;

    [Token(Token = "0x4012F8A")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private SlotView _holsterSlot;

    [Token(Token = "0x4012F8B")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SlotView _seconaryWeaponSlot;

    [Token(Token = "0x4012F8C")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private SlotView _scabbardSlot;

    [Token(Token = "0x4012F8D")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SlotView _dogTagSlot;

    [Token(Token = "0x4012F8E")]
    [FieldOffset(Offset = "0xC8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4012F8F")]
    [FieldOffset(Offset = "0xD0")]
    private InventoryEquipment _equipment;

    [Token(Token = "0x4012F90")]
    [FieldOffset(Offset = "0xD8")]
    protected Dictionary<EquipmentSlot, SlotView> _slotViews;

    [Token(Token = "0x60166DE")]
    [Address(RVA = "0x1656640", Offset = "0x1655040", VA = "0x181656640", Slot = "19")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166DE token=0x60166DE RVA=0x1656640");
    }

    [Token(Token = "0x60166DF")]
    [Address(RVA = "0x1656650", Offset = "0x1655050", VA = "0x181656650")]
    public void Show(
        ItemContext equipmentContext,
        InventoryEquipment equipment,
        InventoryController inventoryController,
        SkillManager skills,
        InsuranceCompany insurance,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166DF token=0x60166DF RVA=0x1656650");
    }

    [Token(Token = "0x60166E0")]
    [Address(RVA = "0x1656E20", Offset = "0x1655820", VA = "0x181656E20")]
    public SlotView GetSlotView(EquipmentSlot slotType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E0 token=0x60166E0 RVA=0x1656E20");
    }

    [Token(Token = "0x60166E1")]
    [Address(RVA = "0x1656EB0", Offset = "0x16558B0", VA = "0x181656EB0")]
    private void CreateSlotViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E1 token=0x60166E1 RVA=0x1656EB0");
    }

    [Token(Token = "0x60166E2")]
    [Address(RVA = "0x16571D0", Offset = "0x1655BD0", VA = "0x1816571D0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E2 token=0x60166E2 RVA=0x16571D0");
    }

    [Token(Token = "0x60166E3")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public EquipmentTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E3 token=0x60166E3 RVA=0xBD6320");
    }
}
