// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Hideout;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200387F")]
public sealed class FuelSelectionCell : ItemSelectionCell
{
    [Token(Token = "0x4012315")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TextMeshProUGUI _details;

    [Token(Token = "0x4012316")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Color _defaultDetailsColor;

    [Token(Token = "0x4012317")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Color _lowCountDetailsColor;

    [Token(Token = "0x4012318")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Color _noItemDetailsColor;

    [Token(Token = "0x4012319")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private float _lowCountLevel;

    [Token(Token = "0x401231A")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private GameObject _noFuelPanel;

    [Token(Token = "0x401231B")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private GameObject _timePanel;

    [Token(Token = "0x401231C")]
    [FieldOffset(Offset = "0x148")]
    [SerializeField]
    private TextMeshProUGUI _timeText;

    [Token(Token = "0x401231D")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    private Image _lockIcon;

    [Token(Token = "0x401231E")]
    [FieldOffset(Offset = "0x158")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x401231F")]
    [FieldOffset(Offset = "0x160")]
    private float _resourceCount;

    [Token(Token = "0x4012320")]
    [FieldOffset(Offset = "0x168")]
    private IConsumer _consumer;

    [Token(Token = "0x4012321")]
    [FieldOffset(Offset = "0x170")]
    private EProductionState _productionState;

    [Token(Token = "0x17003828")]
    protected override EContextPriorDirection Direction
    {
        [Token(Token = "0x60159FD")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159FD token=0x60159FD RVA=0xB5BA30"); }
    }

    [Token(Token = "0x17003829")]
    private ResourceComponent FuelItem
    {
        [Token(Token = "0x60159FE")]
        [Address(RVA = "0x151CA10", Offset = "0x151B410", VA = "0x18151CA10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159FE token=0x60159FE RVA=0x151CA10"); }
    }

    [Token(Token = "0x60159FF")]
    [Address(RVA = "0x151CA60", Offset = "0x151B460", VA = "0x18151CA60", Slot = "21")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159FF token=0x60159FF RVA=0x151CA60");
    }

    [Token(Token = "0x6015A00")]
    [Address(RVA = "0x151CC80", Offset = "0x151B680", VA = "0x18151CC80")]
    public void Show(
        [CanBeNull] Item currentSelectedItem,
        IConsumer consumer,
        Func<Item, bool> selectionChecker,
        Action<Item> selectionHandler
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A00 token=0x6015A00 RVA=0x151CC80");
    }

    [Token(Token = "0x6015A01")]
    [Address(RVA = "0x151CDC0", Offset = "0x151B7C0", VA = "0x18151CDC0", Slot = "24")]
    protected override bool IsDropdownItemsInteractable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A01 token=0x6015A01 RVA=0x151CDC0");
    }

    [Token(Token = "0x6015A02")]
    [Address(RVA = "0x151CF50", Offset = "0x151B950", VA = "0x18151CF50", Slot = "22")]
    public override void SetItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A02 token=0x6015A02 RVA=0x151CF50");
    }

    [Token(Token = "0x6015A03")]
    [Address(RVA = "0x151D040", Offset = "0x151BA40", VA = "0x18151D040")]
    public void SetProductionState(EProductionState productionState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A03 token=0x6015A03 RVA=0x151D040");
    }

    [Token(Token = "0x6015A04")]
    [Address(RVA = "0x151D050", Offset = "0x151BA50", VA = "0x18151D050")]
    private void CheckSelectableStatus(Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A04 token=0x6015A04 RVA=0x151D050");
    }

    [Token(Token = "0x6015A05")]
    [Address(RVA = "0x151D110", Offset = "0x151BB10", VA = "0x18151D110")]
    private void UpdateDetails()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A05 token=0x6015A05 RVA=0x151D110");
    }

    [Token(Token = "0x6015A06")]
    [Address(RVA = "0x151D530", Offset = "0x151BF30", VA = "0x18151D530", Slot = "25")]
    protected override string GetDetails(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A06 token=0x6015A06 RVA=0x151D530");
    }

    [Token(Token = "0x6015A07")]
    [Address(RVA = "0x151D5C0", Offset = "0x151BFC0", VA = "0x18151D5C0")]
    private string GetDetailsText(ResourceComponent resourceHolderItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A07 token=0x6015A07 RVA=0x151D5C0");
    }

    [Token(Token = "0x6015A08")]
    [Address(RVA = "0x151D790", Offset = "0x151C190", VA = "0x18151D790")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A08 token=0x6015A08 RVA=0x151D790");
    }

    [Token(Token = "0x6015A09")]
    [Address(RVA = "0x151D8C0", Offset = "0x151C2C0", VA = "0x18151D8C0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A09 token=0x6015A09 RVA=0x151D8C0");
    }

    [Token(Token = "0x6015A0A")]
    [Address(RVA = "0x151D900", Offset = "0x151C300", VA = "0x18151D900")]
    public FuelSelectionCell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A0A token=0x6015A0A RVA=0x151D900");
    }

    [Token(Token = "0x6015A0B")]
    [Address(RVA = "0x151D940", Offset = "0x151C340", VA = "0x18151D940")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A0B token=0x6015A0B RVA=0x151D940");
    }

    [Token(Token = "0x6015A0C")]
    [Address(RVA = "0x151DB10", Offset = "0x151C510", VA = "0x18151DB10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A0C token=0x6015A0C RVA=0x151DB10");
    }
}
