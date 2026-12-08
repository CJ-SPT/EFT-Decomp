// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003ED5")]
[UsedImplicitly]
public sealed class TradingGridView : GridView
{
    [Serializable]
    [Token(Token = "0x2003ED6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401456A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401456B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Requisite, IEnumerable<TradingItemReference>> _003C_003E9__14_0;

        [Token(Token = "0x401456C")]
        [FieldOffset(Offset = "0x10")]
        public static Func<TradingItemReference, Item> _003C_003E9__14_1;

        [Token(Token = "0x6017EDC")]
        [Address(RVA = "0x1853F40", Offset = "0x1852940", VA = "0x181853F40")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EDC token=0x6017EDC RVA=0x1853F40");
        }

        [Token(Token = "0x6017EDD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EDD token=0x6017EDD RVA=0x6C2000");
        }

        [Token(Token = "0x6017EDE")]
        [Address(RVA = "0xB00ED0", Offset = "0xAFF8D0", VA = "0x180B00ED0")]
        internal IEnumerable<TradingItemReference> _003CRequisiteChangedHandler_003Eb__14_0(Requisite x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EDE token=0x6017EDE RVA=0xB00ED0");
        }

        [Token(Token = "0x6017EDF")]
        [Address(RVA = "0x12044A0", Offset = "0x1202EA0", VA = "0x1812044A0")]
        internal Item _003CRequisiteChangedHandler_003Eb__14_1(TradingItemReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EDF token=0x6017EDF RVA=0x12044A0");
        }
    }

    [Token(Token = "0x4014566")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Action m_OnFilterChanged;

    [Token(Token = "0x4014567")]
    [FieldOffset(Offset = "0x110")]
    private Assortment _traderAssortment;

    [Token(Token = "0x4014568")]
    [FieldOffset(Offset = "0x118")]
    private Stash _parentStash;

    [Token(Token = "0x4014569")]
    [FieldOffset(Offset = "0x120")]
    private IEnumerable<Item> _items;

    [Token(Token = "0x140004E0")]
    public event Action OnFilterChanged
    {
        [Token(Token = "0x6017ECC")]
        [Address(RVA = "0x1851FA0", Offset = "0x18509A0", VA = "0x181851FA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ECC token=0x6017ECC RVA=0x1851FA0"); }
        [Token(Token = "0x6017ECD")]
        [Address(RVA = "0x18520A0", Offset = "0x1850AA0", VA = "0x1818520A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ECD token=0x6017ECD RVA=0x18520A0"); }
    }

    [Token(Token = "0x6017ECE")]
    [Address(RVA = "0x18521A0", Offset = "0x1850BA0", VA = "0x1818521A0")]
    public void Show(
        Grid grid,
        ItemContext sourceContext,
        Assortment assortment,
        InventoryController inventoryController,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ECE token=0x6017ECE RVA=0x18521A0");
    }

    [Token(Token = "0x6017ECF")]
    [Address(RVA = "0x1852310", Offset = "0x1850D10", VA = "0x181852310")]
    public void Show(
        IEnumerable<Item> items,
        ItemContext sourceContext,
        Assortment assortment,
        InventoryController inventoryController,
        ItemUiContext itemUiContext,
        bool raiseEvents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ECF token=0x6017ECF RVA=0x1852310");
    }

    [Token(Token = "0x6017ED0")]
    [Address(RVA = "0x1852550", Offset = "0x1850F50", VA = "0x181852550")]
    private void Init(IEnumerable<Item> items, Assortment assortment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED0 token=0x6017ED0 RVA=0x1852550");
    }

    [Token(Token = "0x6017ED1")]
    [Address(RVA = "0x18526F0", Offset = "0x18510F0", VA = "0x1818526F0")]
    private void LateInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED1 token=0x6017ED1 RVA=0x18526F0");
    }

    [Token(Token = "0x6017ED2")]
    [Address(RVA = "0x18528E0", Offset = "0x18512E0", VA = "0x1818528E0")]
    private void ApplyFilterAndRefresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED2 token=0x6017ED2 RVA=0x18528E0");
    }

    [Token(Token = "0x6017ED3")]
    [Address(RVA = "0x1852930", Offset = "0x1851330", VA = "0x181852930")]
    private void ApplyFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED3 token=0x6017ED3 RVA=0x1852930");
    }

    [Token(Token = "0x6017ED4")]
    [Address(RVA = "0x1853220", Offset = "0x1851C20", VA = "0x181853220", Slot = "29")]
    protected override void PrepareItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED4 token=0x6017ED4 RVA=0x1853220");
    }

    [Token(Token = "0x6017ED5")]
    [Address(RVA = "0x18534E0", Offset = "0x1851EE0", VA = "0x1818534E0")]
    private void InvokeFilterChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED5 token=0x6017ED5 RVA=0x18534E0");
    }

    [Token(Token = "0x6017ED6")]
    [Address(RVA = "0x1853500", Offset = "0x1851F00", VA = "0x181853500")]
    private void RequisiteChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED6 token=0x6017ED6 RVA=0x1853500");
    }

    [Token(Token = "0x6017ED7")]
    [Address(RVA = "0x1853AB0", Offset = "0x18524B0", VA = "0x181853AB0", Slot = "31")]
    public override bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED7 token=0x6017ED7 RVA=0x1853AB0");
    }

    [Token(Token = "0x6017ED8")]
    [Address(RVA = "0x1853AF0", Offset = "0x18524F0", VA = "0x181853AF0", Slot = "30")]
    protected override Color GetHighlightColor(
        DragItemContext itemContext,
        OperationResult possibleOperation,
        ItemContext targetItemContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED8 token=0x6017ED8 RVA=0x1853AF0");
    }

    [Token(Token = "0x6017ED9")]
    [Address(RVA = "0x1853BD0", Offset = "0x18525D0", VA = "0x181853BD0")]
    public void ClearFilterChoice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ED9 token=0x6017ED9 RVA=0x1853BD0");
    }

    [Token(Token = "0x6017EDA")]
    [Address(RVA = "0x1853CD0", Offset = "0x18526D0", VA = "0x181853CD0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EDA token=0x6017EDA RVA=0x1853CD0");
    }

    [Token(Token = "0x6017EDB")]
    [Address(RVA = "0x1853EF0", Offset = "0x18528F0", VA = "0x181853EF0")]
    public TradingGridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EDB token=0x6017EDB RVA=0x1853EF0");
    }
}
