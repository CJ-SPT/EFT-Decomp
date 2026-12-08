// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036CA")]
public sealed class AssembleBuildWindow : Window<WindowContext>
{
    [Token(Token = "0x20036CB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x40118B6")]
        [FieldOffset(Offset = "0x10")]
        public Handbook handbook;

        [Token(Token = "0x40118B7")]
        [FieldOffset(Offset = "0x18")]
        public ItemController itemController;

        [Token(Token = "0x40118B8")]
        [FieldOffset(Offset = "0x20")]
        public InsuranceCompany insuranceCompany;

        [Token(Token = "0x6014FCC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FCC token=0x6014FCC RVA=0x6C2000");
        }

        [Token(Token = "0x6014FCD")]
        [Address(RVA = "0x1454900", Offset = "0x1453300", VA = "0x181454900")]
        internal void _003CShow_003Eb__0(Item item, AssembleModPanel view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FCD token=0x6014FCD RVA=0x1454900");
        }
    }

    [Token(Token = "0x40118A8")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _warningTitle;

    [Token(Token = "0x40118A9")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _warningDescription;

    [Token(Token = "0x40118AA")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private AssembleModPanel _modPanel;

    [Token(Token = "0x40118AB")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private RectTransform _modPanelContainer;

    [Token(Token = "0x40118AC")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Toggle _includePartsToggle;

    [Token(Token = "0x40118AD")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _includePartsLabel;

    [Token(Token = "0x40118AE")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private DefaultUIButton _ignoreButton;

    [Token(Token = "0x40118AF")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private DefaultUIButton _buyButton;

    [Token(Token = "0x40118B0")]
    [FieldOffset(Offset = "0x100")]
    private readonly BindableList<Item> _modList;

    [Token(Token = "0x40118B1")]
    [FieldOffset(Offset = "0x108")]
    private Action<bool> _onBuyButtonClicked;

    [Token(Token = "0x40118B2")]
    [FieldOffset(Offset = "0x110")]
    private Action _onIgnoreButtonClicked;

    [Token(Token = "0x40118B3")]
    [FieldOffset(Offset = "0x118")]
    private bool _countOnlyEquipped;

    [Token(Token = "0x40118B4")]
    [FieldOffset(Offset = "0x120")]
    private IReadOnlyCollection<Item> _outOfCollectionItems;

    [Token(Token = "0x40118B5")]
    [FieldOffset(Offset = "0x128")]
    private IReadOnlyCollection<Item> _itemsInBuild;

    [Token(Token = "0x170036F8")]
    protected override bool ShowOnTop
    {
        [Token(Token = "0x6014FC3")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "35")]
        get
        {
            // Reimplemented token=0x06014FC3 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170036F9")]
    protected override bool DragEnabled
    {
        [Token(Token = "0x6014FC4")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "33")]
        get
        {
            // Reimplemented token=0x06014FC4 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6014FC5")]
    [Address(RVA = "0x1453E80", Offset = "0x1452880", VA = "0x181453E80", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FC5 token=0x6014FC5 RVA=0x1453E80");
    }

    [Token(Token = "0x6014FC6")]
    [Address(RVA = "0x14541D0", Offset = "0x1452BD0", VA = "0x1814541D0")]
    public WindowContext Show(
        Handbook handbook,
        IReadOnlyCollection<Item> outOfCollectionItems,
        IReadOnlyCollection<Item> itemsInBuild,
        ItemController itemController,
        InsuranceCompany insuranceCompany,
        bool needShowIncludeItemsToggle,
        Action onIgnoreButtonClicked,
        Action<bool> onBuyButtonClicked
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FC6 token=0x6014FC6 RVA=0x14541D0");
    }

    [Token(Token = "0x6014FC7")]
    [Address(RVA = "0x14546F0", Offset = "0x14530F0", VA = "0x1814546F0")]
    private void UpdateModList(IReadOnlyCollection<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FC7 token=0x6014FC7 RVA=0x14546F0");
    }

    [Token(Token = "0x6014FC8")]
    [Address(RVA = "0x1454770", Offset = "0x1453170", VA = "0x181454770")]
    public AssembleBuildWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FC8 token=0x6014FC8 RVA=0x1454770");
    }

    [Token(Token = "0x6014FC9")]
    [Address(RVA = "0x1454850", Offset = "0x1453250", VA = "0x181454850")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FC9 token=0x6014FC9 RVA=0x1454850");
    }

    [Token(Token = "0x6014FCA")]
    [Address(RVA = "0x1454890", Offset = "0x1453290", VA = "0x181454890")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FCA token=0x6014FCA RVA=0x1454890");
    }

    [Token(Token = "0x6014FCB")]
    [Address(RVA = "0x14548E0", Offset = "0x14532E0", VA = "0x1814548E0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_2(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FCB token=0x6014FCB RVA=0x14548E0");
    }
}
