// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Hideout;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003880")]
public sealed class HideoutCustomizationSlotItemSelectionCell
    : ItemSelectionCell,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler
{
    [Token(Token = "0x2003881")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4012326")]
        [FieldOffset(Offset = "0x10")]
        public Action slotClickHandler;

        [Token(Token = "0x4012327")]
        [FieldOffset(Offset = "0x18")]
        public HideoutCustomizationSlotItemSelectionCell _003C_003E4__this;

        [Token(Token = "0x6015A15")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A15 token=0x6015A15 RVA=0x6C2000");
        }

        [Token(Token = "0x6015A16")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A16 token=0x6015A16 RVA=0x8F63A0");
        }

        [Token(Token = "0x6015A17")]
        [Address(RVA = "0x151E190", Offset = "0x151CB90", VA = "0x18151E190")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A17 token=0x6015A17 RVA=0x151E190");
        }
    }

    [Token(Token = "0x4012322")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Button _clickHandlerButton;

    [Token(Token = "0x4012323")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Image _lockIcon;

    [Token(Token = "0x4012324")]
    [FieldOffset(Offset = "0x108")]
    private HideoutCustomizationOffer _offer;

    [Token(Token = "0x4012325")]
    [FieldOffset(Offset = "0x110")]
    private bool _isLocked;

    [Token(Token = "0x1700382A")]
    protected override IEnumerable<Item> AvailableItems
    {
        [Token(Token = "0x6015A0D")]
        [Address(RVA = "0x151DB40", Offset = "0x151C540", VA = "0x18151DB40", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A0D token=0x6015A0D RVA=0x151DB40"); }
    }

    [Token(Token = "0x6015A0E")]
    [Address(RVA = "0x151DBE0", Offset = "0x151C5E0", VA = "0x18151DBE0")]
    public void Show(
        [CanBeNull] Item currentSelectedItem,
        Func<Item, bool> selectionChecker,
        Action<Item> selectionHandler,
        Action slotClickHandler,
        IEnumerable<MongoID> filters,
        HideoutCustomizationOffer offer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A0E token=0x6015A0E RVA=0x151DBE0");
    }

    [Token(Token = "0x6015A0F")]
    [Address(RVA = "0x151DEB0", Offset = "0x151C8B0", VA = "0x18151DEB0")]
    private void SetLocked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A0F token=0x6015A0F RVA=0x151DEB0");
    }

    [Token(Token = "0x6015A10")]
    [Address(RVA = "0x151DF10", Offset = "0x151C910", VA = "0x18151DF10", Slot = "23")]
    public override void SetItemsSetAbility(bool canSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A10 token=0x6015A10 RVA=0x151DF10");
    }

    [Token(Token = "0x6015A11")]
    [Address(RVA = "0x151DF40", Offset = "0x151C940", VA = "0x18151DF40", Slot = "26")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A11 token=0x6015A11 RVA=0x151DF40");
    }

    [Token(Token = "0x6015A12")]
    [Address(RVA = "0x151E070", Offset = "0x151CA70", VA = "0x18151E070", Slot = "27")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A12 token=0x6015A12 RVA=0x151E070");
    }

    [Token(Token = "0x6015A13")]
    [Address(RVA = "0x151E0E0", Offset = "0x151CAE0", VA = "0x18151E0E0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A13 token=0x6015A13 RVA=0x151E0E0");
    }

    [Token(Token = "0x6015A14")]
    [Address(RVA = "0x151E160", Offset = "0x151CB60", VA = "0x18151E160")]
    public HideoutCustomizationSlotItemSelectionCell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A14 token=0x6015A14 RVA=0x151E160");
    }
}
