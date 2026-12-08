// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003869")]
public class HandbookFilterPanel : FilterPanel
{
    [Token(Token = "0x200386A")]
    private sealed class HandbookFilterTabController : ITabController
    {
        [Token(Token = "0x40122CD")]
        [FieldOffset(Offset = "0x10")]
        private readonly int _nodeIndex;

        [Token(Token = "0x40122CE")]
        [FieldOffset(Offset = "0x18")]
        private readonly HandbookFilterPanel _panel;

        [Token(Token = "0x6015980")]
        [Address(RVA = "0x1515240", Offset = "0x1513C40", VA = "0x181515240")]
        public HandbookFilterTabController(HandbookFilterPanel panel, int nodeIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015980 token=0x6015980 RVA=0x1515240");
        }

        [Token(Token = "0x6015981")]
        [Address(RVA = "0x15152A0", Offset = "0x1513CA0", VA = "0x1815152A0", Slot = "4")]
        public void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015981 token=0x6015981 RVA=0x15152A0");
        }

        [Token(Token = "0x6015982")]
        [Address(RVA = "0x15152E0", Offset = "0x1513CE0", VA = "0x1815152E0", Slot = "5")]
        public Task<bool> TryHide()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015982 token=0x6015982 RVA=0x15152E0");
        }
    }

    [Serializable]
    [Token(Token = "0x200386B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40122CF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40122D0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<HandbookData, int> _003C_003E9__19_3;

        [Token(Token = "0x40122D1")]
        [FieldOffset(Offset = "0x10")]
        public static Func<HandbookNode, string> _003C_003E9__19_6;

        [Token(Token = "0x6015983")]
        [Address(RVA = "0x1515340", Offset = "0x1513D40", VA = "0x181515340")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015983 token=0x6015983 RVA=0x1515340");
        }

        [Token(Token = "0x6015984")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015984 token=0x6015984 RVA=0x6C2000");
        }

        [Token(Token = "0x6015985")]
        [Address(RVA = "0x15153E0", Offset = "0x1513DE0", VA = "0x1815153E0")]
        internal int _003CAwake_003Eb__19_3(HandbookData cat)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015985 token=0x6015985 RVA=0x15153E0");
        }

        [Token(Token = "0x6015986")]
        [Address(RVA = "0x1515400", Offset = "0x1513E00", VA = "0x181515400")]
        internal string _003CAwake_003Eb__19_6(HandbookNode child)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015986 token=0x6015986 RVA=0x1515400");
        }
    }

    [Token(Token = "0x200386C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x40122D2")]
        [FieldOffset(Offset = "0x10")]
        public HandbookSpecialCategory special;

        [Token(Token = "0x6015987")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015987 token=0x6015987 RVA=0x6C2000");
        }

        [Token(Token = "0x6015988")]
        [Address(RVA = "0x1395310", Offset = "0x1393D10", VA = "0x181395310")]
        internal bool _003CAwake_003Eb__4(HandbookData cat)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015988 token=0x6015988 RVA=0x1395310");
        }
    }

    [Token(Token = "0x200386D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x40122D3")]
        [FieldOffset(Offset = "0x10")]
        public HandbookNode node;

        [Token(Token = "0x40122D4")]
        [FieldOffset(Offset = "0x18")]
        public HierarchyFilterTab tab;

        [Token(Token = "0x40122D5")]
        [FieldOffset(Offset = "0x20")]
        public HandbookFilterPanel _003C_003E4__this;

        [Token(Token = "0x40122D6")]
        [FieldOffset(Offset = "0x28")]
        public HoverTrigger hover;

        [Token(Token = "0x6015989")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015989 token=0x6015989 RVA=0x6C2000");
        }

        [Token(Token = "0x601598A")]
        [Address(RVA = "0x1515490", Offset = "0x1513E90", VA = "0x181515490")]
        internal bool _003CCreateTab_003Eb__2(HandbookSpecialCategory cat)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601598A token=0x601598A RVA=0x1515490");
        }

        [Token(Token = "0x601598B")]
        [Address(RVA = "0x1515500", Offset = "0x1513F00", VA = "0x181515500")]
        internal void _003CCreateTab_003Eb__3(Sprite iconSprite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601598B token=0x601598B RVA=0x1515500");
        }

        [Token(Token = "0x601598C")]
        [Address(RVA = "0x1515520", Offset = "0x1513F20", VA = "0x181515520")]
        internal void _003CCreateTab_003Eb__0(PointerEventData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601598C token=0x601598C RVA=0x1515520");
        }

        [Token(Token = "0x601598D")]
        [Address(RVA = "0x1515630", Offset = "0x1514030", VA = "0x181515630")]
        internal void _003CCreateTab_003Eb__1(PointerEventData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601598D token=0x601598D RVA=0x1515630");
        }
    }

    [Token(Token = "0x200386E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x40122D7")]
        [FieldOffset(Offset = "0x10")]
        public KeyValuePair<FilterTab, HandbookNode> tabToLoad;

        [Token(Token = "0x601598E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601598E token=0x601598E RVA=0x6C2000");
        }

        [Token(Token = "0x601598F")]
        [Address(RVA = "0x1515690", Offset = "0x1514090", VA = "0x181515690")]
        internal void _003CLoadIcons_003Eb__0(Sprite iconSprite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601598F token=0x601598F RVA=0x1515690");
        }
    }

    [Token(Token = "0x200386F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x40122D8")]
        [FieldOffset(Offset = "0x10")]
        public HandbookNode parentNode;

        [Token(Token = "0x40122D9")]
        [FieldOffset(Offset = "0x18")]
        public Predicate<HandbookNode> _003C_003E9__0;

        [Token(Token = "0x6015990")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015990 token=0x6015990 RVA=0x6C2000");
        }

        [Token(Token = "0x6015991")]
        [Address(RVA = "0x15156F0", Offset = "0x15140F0", VA = "0x1815156F0")]
        internal bool _003CRegisterInFilterTabs_003Eb__0(HandbookNode node)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015991 token=0x6015991 RVA=0x15156F0");
        }
    }

    [Token(Token = "0x40122BD")]
    [FieldOffset(Offset = "0xB8")]
    private readonly HashSet<string> IGNORING_CATEGORIES;

    [Token(Token = "0x40122BE")]
    private const string BARTER_ITEMS_CATEGORY_ID = "5b47574386f77428ca22b33e";

    [Token(Token = "0x40122BF")]
    [FieldOffset(Offset = "0xC0")]
    private int _barterCategoryIndex;

    [Token(Token = "0x40122C0")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private HierarchyFilterTab _tabTemplate;

    [Token(Token = "0x40122C1")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private RectTransform _subTabsContainer;

    [Token(Token = "0x40122C2")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private RectTransform _hiddenSubGroupsContainer;

    [Token(Token = "0x40122C3")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private HandbookSpecialCategory[] _specialCategories;

    [Token(Token = "0x40122C4")]
    [FieldOffset(Offset = "0xE8")]
    private HoverTrigger _subTabsHover;

    [Token(Token = "0x40122C5")]
    [FieldOffset(Offset = "0xF0")]
    private Assortment _assortment;

    [Token(Token = "0x40122C6")]
    [FieldOffset(Offset = "0xF8")]
    private List<HandbookNode> _registeredCategoryNodes;

    [Token(Token = "0x40122C7")]
    [FieldOffset(Offset = "0x100")]
    private int _selectedNodeIndex;

    [Token(Token = "0x40122C8")]
    [FieldOffset(Offset = "0x108")]
    private HierarchyFilterTab _currentHoveredTab;

    [Token(Token = "0x40122C9")]
    [FieldOffset(Offset = "0x110")]
    private readonly Dictionary<string, HashSet<Item>> _registeredCategories;

    [Token(Token = "0x40122CA")]
    [FieldOffset(Offset = "0x118")]
    private readonly Dictionary<FilterTab, HandbookNode> _tabsWithNoIcons;

    [Token(Token = "0x40122CB")]
    [FieldOffset(Offset = "0x120")]
    private float _hideAtTime;

    [Token(Token = "0x40122CC")]
    [FieldOffset(Offset = "0x128")]
    private HoverTrigger _hoveredTrigger;

    [Token(Token = "0x17003818")]
    private Handbook Handbook
    {
        [Token(Token = "0x6015968")]
        [Address(RVA = "0x1510AC0", Offset = "0x150F4C0", VA = "0x181510AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015968 token=0x6015968 RVA=0x1510AC0"); }
    }

    [Token(Token = "0x6015969")]
    [Address(RVA = "0x1510B20", Offset = "0x150F520", VA = "0x181510B20", Slot = "19")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015969 token=0x6015969 RVA=0x1510B20");
    }

    [Token(Token = "0x601596A")]
    [Address(RVA = "0x1511E40", Offset = "0x1510840", VA = "0x181511E40")]
    private void SelectNode(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601596A token=0x601596A RVA=0x1511E40");
    }

    [Token(Token = "0x601596B")]
    [Address(RVA = "0x1511E60", Offset = "0x1510860", VA = "0x181511E60")]
    private void HoverStartHandler(HoverTrigger hoverTrigger, [CanBeNull] HierarchyFilterTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601596B token=0x601596B RVA=0x1511E60");
    }

    [Token(Token = "0x601596C")]
    [Address(RVA = "0x1512530", Offset = "0x1510F30", VA = "0x181512530")]
    private void HoverEndHandler(HoverTrigger hoverTrigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601596C token=0x601596C RVA=0x1512530");
    }

    [Token(Token = "0x601596D")]
    [Address(RVA = "0x1512830", Offset = "0x1511230", VA = "0x181512830")]
    private void HideSubTabs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601596D token=0x601596D RVA=0x1512830");
    }

    [Token(Token = "0x601596E")]
    [Address(RVA = "0x1512C20", Offset = "0x1511620", VA = "0x181512C20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601596E token=0x601596E RVA=0x1512C20");
    }

    [Token(Token = "0x601596F")]
    [Address(RVA = "0x1512CA0", Offset = "0x15116A0", VA = "0x181512CA0")]
    private HierarchyFilterTab CreateTab([CanBeNull] HandbookNode node, Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601596F token=0x601596F RVA=0x1512CA0");
    }

    [Token(Token = "0x6015970")]
    [Address(RVA = "0x15132A0", Offset = "0x1511CA0", VA = "0x1815132A0")]
    private void LoadIcons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015970 token=0x6015970 RVA=0x15132A0");
    }

    [Token(Token = "0x6015971")]
    [Address(RVA = "0x1513660", Offset = "0x1512060", VA = "0x181513660", Slot = "20")]
    public override void PreInit(Assortment assortment, IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015971 token=0x6015971 RVA=0x1513660");
    }

    [Token(Token = "0x6015972")]
    [Address(RVA = "0x15138A0", Offset = "0x15122A0", VA = "0x1815138A0", Slot = "21")]
    public override void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015972 token=0x6015972 RVA=0x15138A0");
    }

    [Token(Token = "0x6015973")]
    [Address(RVA = "0x1513A50", Offset = "0x1512450", VA = "0x181513A50", Slot = "22")]
    public override void RegisterItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015973 token=0x6015973 RVA=0x1513A50");
    }

    [Token(Token = "0x6015974")]
    [Address(RVA = "0x1513EF0", Offset = "0x15128F0", VA = "0x181513EF0", Slot = "23")]
    public override void UnregisterItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015974 token=0x6015974 RVA=0x1513EF0");
    }

    [Token(Token = "0x6015975")]
    [Address(RVA = "0x1514320", Offset = "0x1512D20", VA = "0x181514320")]
    private void SetBarterAlpha()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015975 token=0x6015975 RVA=0x1514320");
    }

    [Token(Token = "0x6015976")]
    [Address(RVA = "0x1514440", Offset = "0x1512E40", VA = "0x181514440")]
    private void RegisterInFilterTabs(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015976 token=0x6015976 RVA=0x1514440");
    }

    [Token(Token = "0x6015977")]
    [Address(RVA = "0x15147D0", Offset = "0x15131D0", VA = "0x1815147D0", Slot = "25")]
    public override IEnumerable<Item> GetFilteredItems(IEnumerable<Item> allItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015977 token=0x6015977 RVA=0x15147D0");
    }

    [Token(Token = "0x6015978")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "24")]
    public override bool IsFilteredSingleItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015978 token=0x6015978 RVA=0x746A10");
    }

    [Token(Token = "0x6015979")]
    [Address(RVA = "0x1514970", Offset = "0x1513370", VA = "0x181514970", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015979 token=0x6015979 RVA=0x1514970");
    }

    [Token(Token = "0x601597A")]
    [Address(RVA = "0x1514C60", Offset = "0x1513660", VA = "0x181514C60", Slot = "26")]
    public override void ClearChoice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601597A token=0x601597A RVA=0x1514C60");
    }

    [Token(Token = "0x601597B")]
    [Address(RVA = "0x1514D40", Offset = "0x1513740", VA = "0x181514D40")]
    public HandbookFilterPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601597B token=0x601597B RVA=0x1514D40");
    }

    [Token(Token = "0x601597C")]
    [Address(RVA = "0x15150F0", Offset = "0x1513AF0", VA = "0x1815150F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eg__SubTabHoverStartHandler_007C19_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601597C token=0x601597C RVA=0x15150F0");
    }

    [Token(Token = "0x601597D")]
    [Address(RVA = "0x1515110", Offset = "0x1513B10", VA = "0x181515110")]
    [CompilerGenerated]
    private void _003CAwake_003Eg__SubTabHoverEndHandler_007C19_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601597D token=0x601597D RVA=0x1515110");
    }

    [Token(Token = "0x601597E")]
    [Address(RVA = "0x1515120", Offset = "0x1513B20", VA = "0x181515120")]
    [CompilerGenerated]
    private bool _003CAwake_003Eb__19_2(HandbookData cat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601597E token=0x601597E RVA=0x1515120");
    }

    [Token(Token = "0x601597F")]
    [Address(RVA = "0x15151B0", Offset = "0x1513BB0", VA = "0x1815151B0")]
    [CompilerGenerated]
    private bool _003CAwake_003Eb__19_5(HandbookNode child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601597F token=0x601597F RVA=0x15151B0");
    }
}
