// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x2002690")]
public sealed class HideoutProductionRequirementView : UIElement
{
    [Token(Token = "0x400D7E9")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private HideoutItemViewFactory _itemViewFactory;

    [Token(Token = "0x400D7EA")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _toolMarker;

    [Token(Token = "0x400D7EB")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Color _fullFilledColor;

    [Token(Token = "0x400D7EC")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Color _notFilledColor;

    [Token(Token = "0x400D7ED")]
    [FieldOffset(Offset = "0xA0")]
    private ItemRequirement _requirement;

    [Token(Token = "0x400D7EE")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private bool IsFulfilled__BackingField;

    [Token(Token = "0x1700231D")]
    public bool IsFulfilled
    {
        [Token(Token = "0x600F1B8")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F1B8 nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFulfilled__BackingField;
        }
        [Token(Token = "0x600F1B9")]
        [Address(RVA = "0x8C3F20", Offset = "0x8C2920", VA = "0x1808C3F20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F1B9 nativeRVA=0x8C3F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsFulfilled__BackingField = value;
        }
    }

    [Token(Token = "0x1700231E")]
    private Color ToolColor
    {
        [Token(Token = "0x600F1BA")]
        [Address(RVA = "0xDCB690", Offset = "0xDCA090", VA = "0x180DCB690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1BA token=0x600F1BA RVA=0xDCB690"); }
    }

    [Token(Token = "0x600F1BB")]
    [Address(RVA = "0xDCB6C0", Offset = "0xDCA0C0", VA = "0x180DCB6C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1BB token=0x600F1BB RVA=0xDCB6C0");
    }

    [Token(Token = "0x600F1BC")]
    [Address(RVA = "0xDCB7C0", Offset = "0xDCA1C0", VA = "0x180DCB7C0")]
    public void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        ItemRequirement requirement,
        BaseHideoutScheme scheme,
        IEnumerable<Item> allItems,
        bool canStartProduction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1BC token=0x600F1BC RVA=0xDCB7C0");
    }

    [Token(Token = "0x600F1BD")]
    [Address(RVA = "0xDCBA90", Offset = "0xDCA490", VA = "0x180DCBA90")]
    public void Refresh(IEnumerable<Item> allItems, bool canStartProduction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1BD token=0x600F1BD RVA=0xDCBA90");
    }

    [Token(Token = "0x600F1BE")]
    [Address(RVA = "0xDCBF90", Offset = "0xDCA990", VA = "0x180DCBF90")]
    public void ValidateFavorite()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1BE token=0x600F1BE RVA=0xDCBF90");
    }

    [Token(Token = "0x600F1BF")]
    [Address(RVA = "0xDCBFD0", Offset = "0xDCA9D0", VA = "0x180DCBFD0")]
    private void ShowToolMarker(bool isTool)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1BF token=0x600F1BF RVA=0xDCBFD0");
    }

    [Token(Token = "0x600F1C0")]
    [Address(RVA = "0xDCC170", Offset = "0xDCAB70", VA = "0x180DCC170")]
    public HideoutProductionRequirementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1C0 token=0x600F1C0 RVA=0xDCC170");
    }
}
