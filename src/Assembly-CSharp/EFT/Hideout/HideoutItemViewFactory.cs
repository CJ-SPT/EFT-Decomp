// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x2002560")]
[UsedImplicitly]
public sealed class HideoutItemViewFactory : UIElement
{
    [Token(Token = "0x400D26A")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _counterField;

    [Token(Token = "0x400D26B")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _counterContainer;

    [Token(Token = "0x400D26C")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RequirementFulfilledStatus _fulfilledStatus;

    [Token(Token = "0x400D26D")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _fulfilledStatusContainer;

    [Token(Token = "0x400D26E")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private HorizontalOrVerticalLayoutGroup _horizontalLayout;

    [Token(Token = "0x400D26F")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private HorizontalOrVerticalLayoutGroup _verticalLayout;

    [Token(Token = "0x400D270")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Transform _itemViewContainer;

    [Token(Token = "0x400D271")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _infoContainer;

    [Token(Token = "0x400D272")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private bool _showCounter;

    [Token(Token = "0x400D273")]
    [FieldOffset(Offset = "0xB1")]
    [SerializeField]
    private bool _showFulfilledStatus;

    [Token(Token = "0x400D274")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    private GridLayoutGroup.Axis _layout;

    [Token(Token = "0x400D275")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private HoverTooltipArea _hoverTooltipArea;

    [Token(Token = "0x400D276")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _errorBlock;

    [Token(Token = "0x400D277")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private ItemView ItemView__BackingField;

    [Token(Token = "0x170021CF")]
    private ItemView ItemView
    {
        [Token(Token = "0x600EA9C")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EA9C nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemView__BackingField;
        }
        [Token(Token = "0x600EA9D")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA9D token=0x600EA9D RVA=0x722D20"); }
    }

    [Token(Token = "0x170021D0")]
    public bool FulfilledStatus
    {
        [Token(Token = "0x600EA9F")]
        [Address(RVA = "0xD2B280", Offset = "0xD29C80", VA = "0x180D2B280")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA9F token=0x600EA9F RVA=0xD2B280"); }
    }

    [Token(Token = "0x600EA9E")]
    [Address(RVA = "0xD2ACF0", Offset = "0xD296F0", VA = "0x180D2ACF0")]
    public void Show(Item item, InventoryController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA9E token=0x600EA9E RVA=0xD2ACF0");
    }

    [Token(Token = "0x600EAA0")]
    [Address(RVA = "0xD2B2E0", Offset = "0xD29CE0", VA = "0x180D2B2E0")]
    public void SetBorderColor(in Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAA0 token=0x600EAA0 RVA=0xD2B2E0");
    }

    [Token(Token = "0x600EAA1")]
    [Address(RVA = "0xD2B310", Offset = "0xD29D10", VA = "0x180D2B310")]
    public void SetCounterText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAA1 token=0x600EAA1 RVA=0xD2B310");
    }

    [Token(Token = "0x600EAA2")]
    [Address(RVA = "0xD2B340", Offset = "0xD29D40", VA = "0x180D2B340")]
    public void ShowInfo(bool showCounter, bool showFulfilledStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAA2 token=0x600EAA2 RVA=0xD2B340");
    }

    [Token(Token = "0x600EAA3")]
    [Address(RVA = "0xD2B390", Offset = "0xD29D90", VA = "0x180D2B390")]
    public void ValidateFavorite()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAA3 token=0x600EAA3 RVA=0xD2B390");
    }

    [Token(Token = "0x600EAA4")]
    [Address(RVA = "0xD2B3C0", Offset = "0xD29DC0", VA = "0x180D2B3C0")]
    public void SetError([CanBeNull] InventoryError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAA4 token=0x600EAA4 RVA=0xD2B3C0");
    }

    [Token(Token = "0x600EAA5")]
    [Address(RVA = "0xD2B4D0", Offset = "0xD29ED0", VA = "0x180D2B4D0")]
    private void SetInfoLayout(GridLayoutGroup.Axis layoutType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAA5 token=0x600EAA5 RVA=0xD2B4D0");
    }

    [Token(Token = "0x600EAA6")]
    [Address(RVA = "0xD2B800", Offset = "0xD2A200", VA = "0x180D2B800", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAA6 token=0x600EAA6 RVA=0xD2B800");
    }

    [Token(Token = "0x600EAA7")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public HideoutItemViewFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EAA7 token=0x600EAA7 RVA=0xBD6320");
    }
}
