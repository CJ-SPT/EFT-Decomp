// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004035")]
public sealed class CancellableFilters
{
    [Serializable]
    [Token(Token = "0x2004036")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014D72")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014D73")]
        [FieldOffset(Offset = "0x8")]
        public static Func<CancellableFilter, bool> _003C_003E9__29_1;

        [Token(Token = "0x60187C1")]
        [Address(RVA = "0x1936F10", Offset = "0x1935910", VA = "0x181936F10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C1 token=0x60187C1 RVA=0x1936F10");
        }

        [Token(Token = "0x60187C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C2 token=0x60187C2 RVA=0x6C2000");
        }

        [Token(Token = "0x60187C3")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CRemoveFilter_003Eb__29_1(CancellableFilter foundFilter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C3 token=0x60187C3 RVA=0x76A2A0");
        }
    }

    [Token(Token = "0x2004037")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4014D74")]
        [FieldOffset(Offset = "0x10")]
        public EFilterType type;

        [Token(Token = "0x60187C4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C4 token=0x60187C4 RVA=0x6C2000");
        }

        [Token(Token = "0x60187C5")]
        [Address(RVA = "0x907DB0", Offset = "0x9067B0", VA = "0x180907DB0")]
        internal bool _003Cget_Item_003Eb__0(CancellableFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C5 token=0x60187C5 RVA=0x907DB0");
        }
    }

    [Token(Token = "0x2004038")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x4014D75")]
        [FieldOffset(Offset = "0x10")]
        public EFilterType item;

        [Token(Token = "0x60187C6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C6 token=0x60187C6 RVA=0x6C2000");
        }

        [Token(Token = "0x60187C7")]
        [Address(RVA = "0x907DB0", Offset = "0x9067B0", VA = "0x180907DB0")]
        internal bool _003CRemoveFilter_003Eb__2(CancellableFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C7 token=0x60187C7 RVA=0x907DB0");
        }
    }

    [Token(Token = "0x4014D6B")]
    private const int MAX_MAXIMUM_HORIZONTAL_FILTERS_COUNT = 2;

    [Token(Token = "0x4014D6C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<CancellableFilter> m_ItemAdded;

    [Token(Token = "0x4014D6D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<CancellableFilter> m_ItemRemoved;

    [Token(Token = "0x4014D6E")]
    [FieldOffset(Offset = "0x20")]
    private BindableFilterList _lastAssignedFilter;

    [Token(Token = "0x4014D6F")]
    [FieldOffset(Offset = "0x28")]
    private List<CancellableFilter> _filtersStorage;

    [Token(Token = "0x4014D70")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly BindableFilterList HorizontalFilters__BackingField;

    [Token(Token = "0x4014D71")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly BindableFilterList VerticalFilters__BackingField;

    [Token(Token = "0x17003D2A")]
    public BindableFilterList HorizontalFilters
    {
        [Token(Token = "0x60187AE")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060187AE nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HorizontalFilters__BackingField;
        }
    }

    [Token(Token = "0x17003D2B")]
    public BindableFilterList VerticalFilters
    {
        [Token(Token = "0x60187AF")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060187AF nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VerticalFilters__BackingField;
        }
    }

    [Token(Token = "0x17003D2C")]
    public CancellableFilter[] AllFilters
    {
        [Token(Token = "0x60187B0")]
        [Address(RVA = "0x1935960", Offset = "0x1934360", VA = "0x181935960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B0 token=0x60187B0 RVA=0x1935960"); }
    }

    [Token(Token = "0x17003D2D")]
    public int Count
    {
        [Token(Token = "0x60187B1")]
        [Address(RVA = "0x1935A40", Offset = "0x1934440", VA = "0x181935A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B1 token=0x60187B1 RVA=0x1935A40"); }
    }

    [Token(Token = "0x17003D2E")]
    [CanBeNull]
    private CancellableFilter this[EFilterType type]
    {
        [Token(Token = "0x60187B2")]
        [Address(RVA = "0x1935A60", Offset = "0x1934460", VA = "0x181935A60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B2 token=0x60187B2 RVA=0x1935A60"); }
    }

    [Token(Token = "0x140004FA")]
    public event Action<CancellableFilter> ItemAdded
    {
        [Token(Token = "0x60187AA")]
        [Address(RVA = "0x1935520", Offset = "0x1933F20", VA = "0x181935520")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187AA token=0x60187AA RVA=0x1935520"); }
        [Token(Token = "0x60187AB")]
        [Address(RVA = "0x1935630", Offset = "0x1934030", VA = "0x181935630")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187AB token=0x60187AB RVA=0x1935630"); }
    }

    [Token(Token = "0x140004FB")]
    public event Action<CancellableFilter> ItemRemoved
    {
        [Token(Token = "0x60187AC")]
        [Address(RVA = "0x1935740", Offset = "0x1934140", VA = "0x181935740")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187AC token=0x60187AC RVA=0x1935740"); }
        [Token(Token = "0x60187AD")]
        [Address(RVA = "0x1935850", Offset = "0x1934250", VA = "0x181935850")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187AD token=0x60187AD RVA=0x1935850"); }
    }

    [Token(Token = "0x60187B3")]
    [Address(RVA = "0x1935B40", Offset = "0x1934540", VA = "0x181935B40")]
    public CancellableFilters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B3 token=0x60187B3 RVA=0x1935B40");
    }

    [Token(Token = "0x60187B4")]
    [Address(RVA = "0x1935FF0", Offset = "0x19349F0", VA = "0x181935FF0")]
    [CanBeNull]
    public CancellableFilter FirstOrDefault(Func<CancellableFilter, bool> search)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B4 token=0x60187B4 RVA=0x1935FF0");
    }

    [Token(Token = "0x60187B5")]
    [Address(RVA = "0x8E3730", Offset = "0x8E2130", VA = "0x1808E3730")]
    private void ItemAddedHandler(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B5 token=0x60187B5 RVA=0x8E3730");
    }

    [Token(Token = "0x60187B6")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190")]
    private void ItemRemovedHandler(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B6 token=0x60187B6 RVA=0x89A190");
    }

    [Token(Token = "0x60187B7")]
    [Address(RVA = "0x1936050", Offset = "0x1934A50", VA = "0x181936050")]
    private void ItemsAddedHandler(IEnumerable<CancellableFilter> filters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B7 token=0x60187B7 RVA=0x1936050");
    }

    [Token(Token = "0x60187B8")]
    [Address(RVA = "0x1936250", Offset = "0x1934C50", VA = "0x181936250")]
    private void ItemsRemovedHandler(IEnumerable<CancellableFilter> filters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B8 token=0x60187B8 RVA=0x1936250");
    }

    [Token(Token = "0x60187B9")]
    [Address(RVA = "0x1936450", Offset = "0x1934E50", VA = "0x181936450")]
    public void AddFilter(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187B9 token=0x60187B9 RVA=0x1936450");
    }

    [Token(Token = "0x60187BA")]
    [Address(RVA = "0x1936540", Offset = "0x1934F40", VA = "0x181936540")]
    public void RemoveFilter(EFilterType filterType, bool sendCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187BA token=0x60187BA RVA=0x1936540");
    }

    [Token(Token = "0x60187BB")]
    [Address(RVA = "0x1936580", Offset = "0x1934F80", VA = "0x181936580")]
    public void RemoveFilter(CancellableFilter filter, bool sendCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187BB token=0x60187BB RVA=0x1936580");
    }

    [Token(Token = "0x60187BC")]
    [Address(RVA = "0x1936A90", Offset = "0x1935490", VA = "0x181936A90")]
    public void Store()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187BC token=0x60187BC RVA=0x1936A90");
    }

    [Token(Token = "0x60187BD")]
    [Address(RVA = "0x1936BC0", Offset = "0x19355C0", VA = "0x181936BC0")]
    public void Restore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187BD token=0x60187BD RVA=0x1936BC0");
    }

    [Token(Token = "0x60187BE")]
    [Address(RVA = "0x1936D80", Offset = "0x1935780", VA = "0x181936D80")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187BE token=0x60187BE RVA=0x1936D80");
    }

    [Token(Token = "0x60187BF")]
    [Address(RVA = "0x1936E10", Offset = "0x1935810", VA = "0x181936E10")]
    public bool IsActive(EFilterType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187BF token=0x60187BF RVA=0x1936E10");
    }

    [Token(Token = "0x60187C0")]
    [Address(RVA = "0x1936E30", Offset = "0x1935830", VA = "0x181936E30")]
    [CompilerGenerated]
    private CancellableFilter _003CRemoveFilter_003Eb__29_0(EFilterType item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C0 token=0x60187C0 RVA=0x1936E30");
    }
}
