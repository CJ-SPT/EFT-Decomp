// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003C0E")]
public sealed class TradingRequisitePanel : ItemOnGrid, IContainerView, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x40136AB")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _count;

    [Token(Token = "0x40136AC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _dogtagLevel;

    [Token(Token = "0x40136AD")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CustomTextMeshProUGUI _dogtagSide;

    [Token(Token = "0x40136AE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _yesCheck;

    [Token(Token = "0x40136AF")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _noCheck;

    [Token(Token = "0x40136B0")]
    [FieldOffset(Offset = "0xA0")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x40136B1")]
    [FieldOffset(Offset = "0xA8")]
    private Requisite _requisite;

    [Token(Token = "0x40136B2")]
    [FieldOffset(Offset = "0xB0")]
    private Assortment _traderAssortment;

    [Token(Token = "0x40136B3")]
    [FieldOffset(Offset = "0xB8")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x40136B4")]
    [FieldOffset(Offset = "0xC0")]
    private ItemContext _itemContext;

    [Token(Token = "0x6016D9C")]
    [Address(RVA = "0x16EDFE0", Offset = "0x16EC9E0", VA = "0x1816EDFE0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D9C token=0x6016D9C RVA=0x16EDFE0");
    }

    [Token(Token = "0x6016D9D")]
    [Address(RVA = "0x16EE0F0", Offset = "0x16ECAF0", VA = "0x1816EE0F0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D9D token=0x6016D9D RVA=0x16EE0F0");
    }

    [Token(Token = "0x6016D9E")]
    [Address(RVA = "0x16EE1B0", Offset = "0x16ECBB0", VA = "0x1816EE1B0")]
    public void Show(Requisite requisite, Assortment trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D9E token=0x6016D9E RVA=0x16EE1B0");
    }

    [Token(Token = "0x6016D9F")]
    [Address(RVA = "0x16EE5A0", Offset = "0x16ECFA0", VA = "0x1816EE5A0")]
    private void UpdateValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D9F token=0x6016D9F RVA=0x16EE5A0");
    }

    [Token(Token = "0x6016DA0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public void HighlightItemViewPosition(DragItemContext itemContext, ItemContext targetItemContext, bool preview)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA0 token=0x6016DA0 RVA=0x6C2000");
    }

    [Token(Token = "0x6016DA1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public void DisableHighlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA1 token=0x6016DA1 RVA=0x6C2000");
    }

    [Token(Token = "0x6016DA2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void DragStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA2 token=0x6016DA2 RVA=0x6C2000");
    }

    [Token(Token = "0x6016DA3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public void DragCancelled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA3 token=0x6016DA3 RVA=0x6C2000");
    }

    [Token(Token = "0x6016DA4")]
    [Address(RVA = "0x16EEB40", Offset = "0x16ED540", VA = "0x1816EEB40", Slot = "23")]
    public bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA4 token=0x6016DA4 RVA=0x16EEB40");
    }

    [Token(Token = "0x6016DA5")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "24")]
    public bool CanDrag(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA5 token=0x6016DA5 RVA=0x6C3680");
    }

    [Token(Token = "0x6016DA6")]
    [Address(RVA = "0x16EEC90", Offset = "0x16ED690", VA = "0x1816EEC90", Slot = "25")]
    public Task AcceptItem(DragItemContext itemContext, ItemContext targetItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA6 token=0x6016DA6 RVA=0x16EEC90");
    }

    [Token(Token = "0x6016DA7")]
    [Address(RVA = "0x16EED60", Offset = "0x16ED760", VA = "0x1816EED60", Slot = "26")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA7 token=0x6016DA7 RVA=0x16EED60");
    }

    [Token(Token = "0x6016DA8")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TradingRequisitePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA8 token=0x6016DA8 RVA=0xBD6320");
    }

    [Token(Token = "0x6016DA9")]
    [Address(RVA = "0x16EEDC0", Offset = "0x16ED7C0", VA = "0x1816EEDC0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DA9 token=0x6016DA9 RVA=0x16EEDC0");
    }

    [Token(Token = "0x6016DAA")]
    [Address(RVA = "0x16EF130", Offset = "0x16EDB30", VA = "0x1816EF130")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DAA token=0x6016DAA RVA=0x16EF130");
    }
}
