// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x20026B1")]
public sealed class SelectItemContextMenu : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x20026B2")]
    private struct DirectionSettings
    {
        [Token(Token = "0x400D8B9")]
        [FieldOffset(Offset = "0x0")]
        public int CornerIndex;

        [Token(Token = "0x400D8BA")]
        [FieldOffset(Offset = "0x4")]
        public GridLayoutGroup.Corner StartCorner;

        [Token(Token = "0x17002331")]
        public Vector2 DirectionAnchor
        {
            [Token(Token = "0x600F27B")]
            [Address(RVA = "0xDDD110", Offset = "0xDDBB10", VA = "0x180DDD110")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F27B token=0x600F27B RVA=0xDDD110"); }
        }

        [Token(Token = "0x600F27C")]
        [Address(RVA = "0x6C2020", Offset = "0x6C0A20", VA = "0x1806C2020")]
        public DirectionSettings(int cornerIndex, GridLayoutGroup.Corner startCorner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F27C token=0x600F27C RVA=0x6C2020");
        }
    }

    [Token(Token = "0x20026B3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x400D8BB")]
        [FieldOffset(Offset = "0x10")]
        public SelectItemContextMenu _003C_003E4__this;

        [Token(Token = "0x400D8BC")]
        [FieldOffset(Offset = "0x18")]
        public Func<Item, string> getDetails;

        [Token(Token = "0x600F27D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F27D token=0x600F27D RVA=0x6C2000");
        }

        [Token(Token = "0x600F27E")]
        [Address(RVA = "0xDDD1B0", Offset = "0xDDBBB0", VA = "0x180DDD1B0")]
        internal void _003CGetItem_003Eb__0(Item item, SelectingItemView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F27E token=0x600F27E RVA=0xDDD1B0");
        }

        [Token(Token = "0x600F27F")]
        [Address(RVA = "0xDDD2A0", Offset = "0xDDBCA0", VA = "0x180DDD2A0")]
        internal void _003CGetItem_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F27F token=0x600F27F RVA=0xDDD2A0");
        }
    }

    [Token(Token = "0x20026B4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_1
    {
        [Token(Token = "0x400D8BD")]
        [FieldOffset(Offset = "0x10")]
        public SelectingItemView emptyItem;

        [Token(Token = "0x600F280")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F280 token=0x600F280 RVA=0x6C2000");
        }

        [Token(Token = "0x600F281")]
        [Address(RVA = "0xDDD340", Offset = "0xDDBD40", VA = "0x180DDD340")]
        internal void _003CGetItem_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F281 token=0x600F281 RVA=0xDDD340");
        }
    }

    [Token(Token = "0x400D8B0")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x400D8B1")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _parent;

    [Token(Token = "0x400D8B2")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private int _maxHeight;

    [Token(Token = "0x400D8B3")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private int _maxColumnsCount;

    [Token(Token = "0x400D8B4")]
    [FieldOffset(Offset = "0x88")]
    private ScrollRectNoDrag _scrollRectNoDrag;

    [Token(Token = "0x400D8B5")]
    [FieldOffset(Offset = "0x90")]
    private TaskCompletionSource<(Item, bool)> _source;

    [Token(Token = "0x400D8B6")]
    [FieldOffset(Offset = "0x98")]
    private GridLayoutGroup _grid;

    [Token(Token = "0x400D8B7")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Vector3[] _rootCorners;

    [Token(Token = "0x400D8B8")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<EContextPriorDirection, DirectionSettings> _directionSettings;

    [Token(Token = "0x600F273")]
    [Address(RVA = "0xDDBC50", Offset = "0xDDA650", VA = "0x180DDBC50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F273 token=0x600F273 RVA=0xDDBC50");
    }

    [Token(Token = "0x600F274")]
    [Address(RVA = "0xD7C1A0", Offset = "0xD7ABA0", VA = "0x180D7C1A0", Slot = "19")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F274 token=0x600F274 RVA=0xD7C1A0");
    }

    [Token(Token = "0x600F275")]
    [Address(RVA = "0xDDBCF0", Offset = "0xDDA6F0", VA = "0x180DDBCF0")]
    public Task<(Item, bool)> GetItem(
        IEnumerable<Item> availableItems,
        Func<Item, string> getDetails,
        bool showEmptyCell,
        SelectingItemView itemTemplate,
        RectTransform parentPosition,
        Vector2 offset,
        EContextPriorDirection direction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F275 token=0x600F275 RVA=0xDDBCF0");
    }

    [Token(Token = "0x600F276")]
    [Address(RVA = "0xDDC690", Offset = "0xDDB090", VA = "0x180DDC690")]
    private void SelectItem(Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F276 token=0x600F276 RVA=0xDDC690");
    }

    [Token(Token = "0x600F277")]
    [Address(RVA = "0xDDC7D0", Offset = "0xDDB1D0", VA = "0x180DDC7D0")]
    private void SetContainerPosition(RectTransform parentPosition, Vector2 offset, EContextPriorDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F277 token=0x600F277 RVA=0xDDC7D0");
    }

    [Token(Token = "0x600F278")]
    [Address(RVA = "0xDDCB50", Offset = "0xDDB550", VA = "0x180DDCB50", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F278 token=0x600F278 RVA=0xDDCB50");
    }

    [Token(Token = "0x600F279")]
    [Address(RVA = "0xDDCCD0", Offset = "0xDDB6D0", VA = "0x180DDCCD0")]
    public SelectItemContextMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F279 token=0x600F279 RVA=0xDDCCD0");
    }

    [Token(Token = "0x600F27A")]
    [Address(RVA = "0xDDCD80", Offset = "0xDDB780", VA = "0x180DDCD80")]
    static SelectItemContextMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F27A token=0x600F27A RVA=0xDDCD80");
    }
}
