// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200405F")]
public sealed class OfferItemDescription : UIElement
{
    [Serializable]
    [Token(Token = "0x2004060")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014EA1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014EA2")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__21_0;

        [Token(Token = "0x4014EA3")]
        [FieldOffset(Offset = "0x10")]
        public static Func<RepairableComponent, float> _003C_003E9__21_1;

        [Token(Token = "0x4014EA4")]
        [FieldOffset(Offset = "0x18")]
        public static Func<RepairableComponent, float> _003C_003E9__21_2;

        [Token(Token = "0x60188CC")]
        [Address(RVA = "0x194F8B0", Offset = "0x194E2B0", VA = "0x18194F8B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188CC token=0x60188CC RVA=0x194F8B0");
        }

        [Token(Token = "0x60188CD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188CD token=0x60188CD RVA=0x6C2000");
        }

        [Token(Token = "0x60188CE")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003CSetItemName_003Eb__21_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188CE token=0x60188CE RVA=0x1455930");
        }

        [Token(Token = "0x60188CF")]
        [Address(RVA = "0x14559B0", Offset = "0x14543B0", VA = "0x1814559B0")]
        internal float _003CSetItemName_003Eb__21_1(RepairableComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188CF token=0x60188CF RVA=0x14559B0");
        }

        [Token(Token = "0x60188D0")]
        [Address(RVA = "0x14559D0", Offset = "0x14543D0", VA = "0x1814559D0")]
        internal float _003CSetItemName_003Eb__21_2(RepairableComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D0 token=0x60188D0 RVA=0x14559D0");
        }
    }

    [Token(Token = "0x2004061")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4014EA5")]
        [FieldOffset(Offset = "0x10")]
        public OfferItemDescription _003C_003E4__this;

        [Token(Token = "0x4014EA6")]
        [FieldOffset(Offset = "0x18")]
        public Offer offer;

        [Token(Token = "0x60188D1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D1 token=0x60188D1 RVA=0x6C2000");
        }

        [Token(Token = "0x60188D2")]
        [Address(RVA = "0x194F950", Offset = "0x194E350", VA = "0x18194F950")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D2 token=0x60188D2 RVA=0x194F950");
        }

        [Token(Token = "0x60188D3")]
        [Address(RVA = "0x194FA00", Offset = "0x194E400", VA = "0x18194FA00")]
        internal void _003CShow_003Eb__1(PointerEventData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D3 token=0x60188D3 RVA=0x194FA00");
        }

        [Token(Token = "0x60188D4")]
        [Address(RVA = "0x194FB60", Offset = "0x194E560", VA = "0x18194FB60")]
        internal void _003CShow_003Eb__2(PointerEventData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D4 token=0x60188D4 RVA=0x194FB60");
        }
    }

    [Token(Token = "0x4014E8E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private HoverTrigger _hoverTrigger;

    [Token(Token = "0x4014E8F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _offerItemName;

    [Token(Token = "0x4014E90")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _offerStackCount;

    [Token(Token = "0x4014E91")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _offersCount;

    [Token(Token = "0x4014E92")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _itemCategory;

    [Token(Token = "0x4014E93")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private InteractionButtonsContainer _offerContextMenu;

    [Token(Token = "0x4014E94")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RagfairOfferItemView _offerItemView;

    [Token(Token = "0x4014E95")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Transform _resourceCountersContainer;

    [Token(Token = "0x4014E96")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private OfferViewResourceCounter _resourceCounterTemplate;

    [Token(Token = "0x4014E97")]
    private const int DURABILITY_THRESHOLD = 10;

    [Token(Token = "0x4014E98")]
    [FieldOffset(Offset = "0xB8")]
    private Offer _offer;

    [Token(Token = "0x4014E99")]
    [FieldOffset(Offset = "0xC0")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4014E9A")]
    [FieldOffset(Offset = "0xC8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4014E9B")]
    [FieldOffset(Offset = "0xD0")]
    private HandbookNode _selectedNode;

    [Token(Token = "0x4014E9C")]
    [FieldOffset(Offset = "0xD8")]
    private ContextInteractions<EItemInfoButton> _contextInteractions;

    [Token(Token = "0x4014E9D")]
    [FieldOffset(Offset = "0xE0")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4014E9E")]
    [FieldOffset(Offset = "0xE8")]
    private bool _expanded;

    [Token(Token = "0x4014E9F")]
    [FieldOffset(Offset = "0xF0")]
    private readonly List<OfferViewResourceCounter> _resourceCounters;

    [Token(Token = "0x4014EA0")]
    [FieldOffset(Offset = "0xF8")]
    private UiElementPool<OfferViewResourceCounter> _resourceCounterPool;

    [Token(Token = "0x60188BE")]
    [Address(RVA = "0x194CD70", Offset = "0x194B770", VA = "0x18194CD70")]
    public void Show(
        Handbook handbook,
        Offer offer,
        bool expanded,
        InventoryController inventoryController,
        ItemUiContext itemUiContext,
        InsuranceCompany insuranceCompany
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188BE token=0x60188BE RVA=0x194CD70");
    }

    [Token(Token = "0x60188BF")]
    [Address(RVA = "0x194D6C0", Offset = "0x194C0C0", VA = "0x18194D6C0")]
    private void OnExamineEventHandler(ExamineItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188BF token=0x60188BF RVA=0x194D6C0");
    }

    [Token(Token = "0x60188C0")]
    [Address(RVA = "0x194D920", Offset = "0x194C320", VA = "0x18194D920")]
    private void SetItemName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C0 token=0x60188C0 RVA=0x194D920");
    }

    [Token(Token = "0x60188C1")]
    [Address(RVA = "0x194EAB0", Offset = "0x194D4B0", VA = "0x18194EAB0")]
    private void ShowDurabilityTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C1 token=0x60188C1 RVA=0x194EAB0");
    }

    [Token(Token = "0x60188C2")]
    [Address(RVA = "0x194EC80", Offset = "0x194D680", VA = "0x18194EC80")]
    private void ShowArmorPlatesTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C2 token=0x60188C2 RVA=0x194EC80");
    }

    [Token(Token = "0x60188C3")]
    [Address(RVA = "0x194EDB0", Offset = "0x194D7B0", VA = "0x18194EDB0")]
    private void HideTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C3 token=0x60188C3 RVA=0x194EDB0");
    }

    [Token(Token = "0x60188C4")]
    [Address(RVA = "0x194EDF0", Offset = "0x194D7F0", VA = "0x18194EDF0")]
    private void OnExamine(ExamineItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C4 token=0x60188C4 RVA=0x194EDF0");
    }

    [Token(Token = "0x60188C5")]
    [Address(RVA = "0x194EF40", Offset = "0x194D940", VA = "0x18194EF40")]
    public void UpdateItemStackCountLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C5 token=0x60188C5 RVA=0x194EF40");
    }

    [Token(Token = "0x60188C6")]
    [Address(RVA = "0x15E2C30", Offset = "0x15E1630", VA = "0x1815E2C30")]
    private void ClearContextMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C6 token=0x60188C6 RVA=0x15E2C30");
    }

    [Token(Token = "0x60188C7")]
    [Address(RVA = "0x194EF80", Offset = "0x194D980", VA = "0x18194EF80")]
    private PointerEventsProxy AddCounter(EItemAttributeId iconType, float value, float maxValue, string textColor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C7 token=0x60188C7 RVA=0x194EF80");
    }

    [Token(Token = "0x60188C8")]
    [Address(RVA = "0x194F370", Offset = "0x194DD70", VA = "0x18194F370")]
    private void ClearCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C8 token=0x60188C8 RVA=0x194F370");
    }

    [Token(Token = "0x60188C9")]
    [Address(RVA = "0x194F550", Offset = "0x194DF50", VA = "0x18194F550")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188C9 token=0x60188C9 RVA=0x194F550");
    }

    [Token(Token = "0x60188CA")]
    [Address(RVA = "0x194F790", Offset = "0x194E190", VA = "0x18194F790", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188CA token=0x60188CA RVA=0x194F790");
    }

    [Token(Token = "0x60188CB")]
    [Address(RVA = "0x194F7E0", Offset = "0x194E1E0", VA = "0x18194F7E0")]
    public OfferItemDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188CB token=0x60188CB RVA=0x194F7E0");
    }
}
