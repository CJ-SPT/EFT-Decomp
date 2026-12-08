// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.UI;

[Token(Token = "0x2003799")]
[UsedImplicitly]
public sealed class ContainersPanel : UIElement
{
    [Token(Token = "0x4011E0D")]
    private const int POCKETS_ADDITIONAL_HORIZONTAL_SPACE = 10;

    [Token(Token = "0x4011E0E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Transform _slotViewsContainer;

    [Token(Token = "0x4011E0F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private SlotView _dogtagTemplate;

    [Token(Token = "0x4011E10")]
    [FieldOffset(Offset = "0x80")]
    [FormerlySerializedAs("SlotTemplate")]
    [SerializeField]
    private SlotView _defaultSlotTemplate;

    [Token(Token = "0x4011E11")]
    [FieldOffset(Offset = "0x88")]
    private readonly Dictionary<EquipmentSlot, SlotView> _slotViews;

    [Token(Token = "0x4011E12")]
    [FieldOffset(Offset = "0x90")]
    private SlotView _dogtagSlotView;

    [Token(Token = "0x4011E13")]
    [FieldOffset(Offset = "0x0")]
    private static readonly EquipmentSlot[] _slotNames;

    [Token(Token = "0x6015528")]
    [Address(RVA = "0x14B7960", Offset = "0x14B6360", VA = "0x1814B7960")]
    public void Show(
        ItemContext parentContext,
        InventoryEquipment equipment,
        InventoryController inventoryController,
        SkillManager skills,
        InsuranceCompany insurance,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015528 token=0x6015528 RVA=0x14B7960");
    }

    [Token(Token = "0x6015529")]
    [Address(RVA = "0x14B7DD0", Offset = "0x14B67D0", VA = "0x1814B7DD0")]
    private SlotView InstantiateSlotView(EquipmentSlot slotName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015529 token=0x6015529 RVA=0x14B7DD0");
    }

    [Token(Token = "0x601552A")]
    [Address(RVA = "0x14B7E60", Offset = "0x14B6860", VA = "0x1814B7E60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601552A token=0x601552A RVA=0x14B7E60");
    }

    [Token(Token = "0x601552B")]
    [Address(RVA = "0x14B83D0", Offset = "0x14B6DD0", VA = "0x1814B83D0")]
    public ContainersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601552B token=0x601552B RVA=0x14B83D0");
    }

    [Token(Token = "0x601552C")]
    [Address(RVA = "0x14B84A0", Offset = "0x14B6EA0", VA = "0x1814B84A0")]
    static ContainersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601552C token=0x601552C RVA=0x14B84A0");
    }
}
