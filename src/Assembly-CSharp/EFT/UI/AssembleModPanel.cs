// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x20036CC")]
public sealed class AssembleModPanel : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Serializable]
    [Token(Token = "0x20036CD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40118C1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40118C2")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__8_1;

        [Token(Token = "0x40118C3")]
        [FieldOffset(Offset = "0x10")]
        public static Func<RepairableComponent, float> _003C_003E9__10_0;

        [Token(Token = "0x40118C4")]
        [FieldOffset(Offset = "0x18")]
        public static Func<RepairableComponent, float> _003C_003E9__10_1;

        [Token(Token = "0x6014FD6")]
        [Address(RVA = "0x1455890", Offset = "0x1454290", VA = "0x181455890")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD6 token=0x6014FD6 RVA=0x1455890");
        }

        [Token(Token = "0x6014FD7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD7 token=0x6014FD7 RVA=0x6C2000");
        }

        [Token(Token = "0x6014FD8")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003CShow_003Eb__8_1(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD8 token=0x6014FD8 RVA=0x1455930");
        }

        [Token(Token = "0x6014FD9")]
        [Address(RVA = "0x14559B0", Offset = "0x14543B0", VA = "0x1814559B0")]
        internal float _003CSetItemName_003Eb__10_0(RepairableComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD9 token=0x6014FD9 RVA=0x14559B0");
        }

        [Token(Token = "0x6014FDA")]
        [Address(RVA = "0x14559D0", Offset = "0x14543D0", VA = "0x1814559D0")]
        internal float _003CSetItemName_003Eb__10_1(RepairableComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FDA token=0x6014FDA RVA=0x14559D0");
        }
    }

    [Token(Token = "0x20036CE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x40118C5")]
        [FieldOffset(Offset = "0x10")]
        public ItemController itemController;

        [Token(Token = "0x40118C6")]
        [FieldOffset(Offset = "0x18")]
        public AssembleModPanel _003C_003E4__this;

        [Token(Token = "0x6014FDB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FDB token=0x6014FDB RVA=0x6C2000");
        }

        [Token(Token = "0x6014FDC")]
        [Address(RVA = "0x14559F0", Offset = "0x14543F0", VA = "0x1814559F0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FDC token=0x6014FDC RVA=0x14559F0");
        }
    }

    [Token(Token = "0x40118B9")]
    private const int SUBSTRING_COUNT = 50;

    [Token(Token = "0x40118BA")]
    private const int DURABILITY_THRESHOLD = 10;

    [Token(Token = "0x40118BB")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AssembleBuildItemView _itemView;

    [Token(Token = "0x40118BC")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _itemName;

    [Token(Token = "0x40118BD")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _itemCategory;

    [Token(Token = "0x40118BE")]
    [FieldOffset(Offset = "0x88")]
    private HandbookNode _node;

    [Token(Token = "0x40118BF")]
    [FieldOffset(Offset = "0x90")]
    private Item _item;

    [Token(Token = "0x40118C0")]
    [FieldOffset(Offset = "0x98")]
    private ItemController _itemController;

    [Token(Token = "0x6014FCE")]
    [Address(RVA = "0x1454AA0", Offset = "0x14534A0", VA = "0x181454AA0")]
    public void Show(
        HandbookNode node,
        Item item,
        ItemController itemController,
        ItemUiContext itemUiContext,
        InsuranceCompany insuranceCompany
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FCE token=0x6014FCE RVA=0x1454AA0");
    }

    [Token(Token = "0x6014FCF")]
    [Address(RVA = "0x14550C0", Offset = "0x1453AC0", VA = "0x1814550C0")]
    private void ExamineEventHandler(ExamineItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FCF token=0x6014FCF RVA=0x14550C0");
    }

    [Token(Token = "0x6014FD0")]
    [Address(RVA = "0x14550D0", Offset = "0x1453AD0", VA = "0x1814550D0")]
    private void SetItemName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD0 token=0x6014FD0 RVA=0x14550D0");
    }

    [Token(Token = "0x6014FD1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD1 token=0x6014FD1 RVA=0x6C2000");
    }

    [Token(Token = "0x6014FD2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD2 token=0x6014FD2 RVA=0x6C2000");
    }

    [Token(Token = "0x6014FD3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD3 token=0x6014FD3 RVA=0x6C2000");
    }

    [Token(Token = "0x6014FD4")]
    [Address(RVA = "0x1455830", Offset = "0x1454230", VA = "0x181455830", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD4 token=0x6014FD4 RVA=0x1455830");
    }

    [Token(Token = "0x6014FD5")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public AssembleModPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FD5 token=0x6014FD5 RVA=0xBD6320");
    }
}
