// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200387B")]
public sealed class HandoverQuestItemsWindow : HandoverSelectItemsWindow
{
    [Serializable]
    [Token(Token = "0x200387C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401230A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401230B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, int> _003C_003E9__2_0;

        [Token(Token = "0x60159E3")]
        [Address(RVA = "0x151B9F0", Offset = "0x151A3F0", VA = "0x18151B9F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E3 token=0x60159E3 RVA=0x151B9F0");
        }

        [Token(Token = "0x60159E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E4 token=0x60159E4 RVA=0x6C2000");
        }

        [Token(Token = "0x60159E5")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003Cget_SelectedItemsCount_003Eb__2_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E5 token=0x60159E5 RVA=0x768970");
        }
    }

    [Token(Token = "0x4012305")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private TextMeshProUGUI _count;

    [Token(Token = "0x4012306")]
    [FieldOffset(Offset = "0x148")]
    private double _neededValue;

    [Token(Token = "0x4012307")]
    [FieldOffset(Offset = "0x150")]
    private bool _allowPartialHandover;

    [Token(Token = "0x4012308")]
    [FieldOffset(Offset = "0x158")]
    private Action<Item[]> _acceptAction;

    [Token(Token = "0x4012309")]
    [FieldOffset(Offset = "0x160")]
    private Condition _condition;

    [Token(Token = "0x17003827")]
    private int SelectedItemsCount
    {
        [Token(Token = "0x60159DB")]
        [Address(RVA = "0x151ABB0", Offset = "0x15195B0", VA = "0x18151ABB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159DB token=0x60159DB RVA=0x151ABB0"); }
    }

    [Token(Token = "0x60159DC")]
    [Address(RVA = "0x151AD40", Offset = "0x1519740", VA = "0x18151AD40")]
    public DialogWindowContext Show(
        Condition condition,
        double currentValue,
        Item[] items,
        Profile profile,
        ItemController controller,
        Action<Item[]> acceptAction,
        bool canShowCloseButton = true,
        bool allowPartialHandover = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159DC token=0x60159DC RVA=0x151AD40");
    }

    [Token(Token = "0x60159DD")]
    [Address(RVA = "0x151B160", Offset = "0x1519B60", VA = "0x18151B160", Slot = "60")]
    protected override bool IsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159DD token=0x60159DD RVA=0x151B160");
    }

    [Token(Token = "0x60159DE")]
    [Address(RVA = "0x151B1C0", Offset = "0x1519BC0", VA = "0x18151B1C0", Slot = "61")]
    protected override bool IsActive(Item item, out string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159DE token=0x60159DE RVA=0x151B1C0");
    }

    [Token(Token = "0x60159DF")]
    [Address(RVA = "0x151B330", Offset = "0x1519D30", VA = "0x18151B330", Slot = "45")]
    protected override void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159DF token=0x60159DF RVA=0x151B330");
    }

    [Token(Token = "0x60159E0")]
    [Address(RVA = "0x151B4E0", Offset = "0x1519EE0", VA = "0x18151B4E0", Slot = "59")]
    protected override void TrySelectItemToHandover(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E0 token=0x60159E0 RVA=0x151B4E0");
    }

    [Token(Token = "0x60159E1")]
    [Address(RVA = "0x151B7E0", Offset = "0x151A1E0", VA = "0x18151B7E0", Slot = "62")]
    protected override void ClearSelectedList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E1 token=0x60159E1 RVA=0x151B7E0");
    }

    [Token(Token = "0x60159E2")]
    [Address(RVA = "0x1467450", Offset = "0x1465E50", VA = "0x181467450")]
    public HandoverQuestItemsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E2 token=0x60159E2 RVA=0x1467450");
    }
}
