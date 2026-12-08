// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Ragfair;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003BBE")]
public sealed class RagfairNewOfferContext : IDisposable
{
    [Serializable]
    [Token(Token = "0x2003BBF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013494")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013495")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, int> _003C_003E9__17_0;

        [Token(Token = "0x4013496")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Item, string> _003C_003E9__21_0;

        [Token(Token = "0x6016BD5")]
        [Address(RVA = "0x16C4670", Offset = "0x16C3070", VA = "0x1816C4670")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD5 token=0x6016BD5 RVA=0x16C4670");
        }

        [Token(Token = "0x6016BD6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD6 token=0x6016BD6 RVA=0x6C2000");
        }

        [Token(Token = "0x6016BD7")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003Cget_OfferItemCount_003Eb__17_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD7 token=0x6016BD7 RVA=0x768970");
        }

        [Token(Token = "0x6016BD8")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal string _003Cget_SelectedItemsIds_003Eb__21_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD8 token=0x6016BD8 RVA=0x76A280");
        }
    }

    [Token(Token = "0x4013489")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelectionChanged;

    [Token(Token = "0x401348A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<Item> m_OnItemChanged;

    [Token(Token = "0x401348B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<bool, Item> m_OnOfferTakesMaxCellsChanged;

    [Token(Token = "0x401348C")]
    [FieldOffset(Offset = "0x28")]
    private readonly ItemController _itemController;

    [Token(Token = "0x401348D")]
    [FieldOffset(Offset = "0x30")]
    private readonly Grid _grid;

    [Token(Token = "0x401348E")]
    [FieldOffset(Offset = "0x38")]
    private readonly RagFair _ragfair;

    [Token(Token = "0x401348F")]
    [FieldOffset(Offset = "0x40")]
    public readonly NewOfferItemContext ItemContext;

    [Token(Token = "0x4013490")]
    [FieldOffset(Offset = "0x48")]
    private readonly HashSet<Item> _selectedItems;

    [Token(Token = "0x4013491")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Item SelectedItem__BackingField;

    [Token(Token = "0x4013492")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool AutoSelectSimilar__BackingField;

    [Token(Token = "0x4013493")]
    [FieldOffset(Offset = "0x59")]
    private bool _isOfferTakesMaxCellsCount;

    [Token(Token = "0x170039F4")]
    public IReadOnlyCollection<Item> SelectedItems
    {
        [Token(Token = "0x6016BBA")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BBA token=0x6016BBA RVA=0x718780"); }
    }

    [Token(Token = "0x170039F5")]
    public int OfferItemCount
    {
        [Token(Token = "0x6016BBB")]
        [Address(RVA = "0x16C2E50", Offset = "0x16C1850", VA = "0x1816C2E50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BBB token=0x6016BBB RVA=0x16C2E50"); }
    }

    [Token(Token = "0x170039F6")]
    private int MaxAvailableCellsSize
    {
        [Token(Token = "0x6016BBC")]
        [Address(RVA = "0x16C2FE0", Offset = "0x16C19E0", VA = "0x1816C2FE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BBC token=0x6016BBC RVA=0x16C2FE0"); }
    }

    [Token(Token = "0x170039F7")]
    public string[] SelectedItemsIds
    {
        [Token(Token = "0x6016BBD")]
        [Address(RVA = "0x16C30B0", Offset = "0x16C1AB0", VA = "0x1816C30B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BBD token=0x6016BBD RVA=0x16C30B0"); }
    }

    [Token(Token = "0x170039F8")]
    public Item SelectedItem
    {
        [Token(Token = "0x6016BBE")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BBE nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedItem__BackingField;
        }
        [Token(Token = "0x6016BBF")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BBF token=0x6016BBF RVA=0x7226F0"); }
    }

    [Token(Token = "0x170039F9")]
    public bool AutoSelectSimilar
    {
        [Token(Token = "0x6016BC0")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BC0 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AutoSelectSimilar__BackingField;
        }
        [Token(Token = "0x6016BC1")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06016BC1 nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AutoSelectSimilar__BackingField = value;
        }
    }

    [Token(Token = "0x170039FA")]
    public bool IsOfferTakesMaxCellsCount
    {
        [Token(Token = "0x6016BC2")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        get
        {
            // Reimplemented token=0x06016BC2 nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isOfferTakesMaxCellsCount;
        }
        [Token(Token = "0x6016BC3")]
        [Address(RVA = "0x16C32A0", Offset = "0x16C1CA0", VA = "0x1816C32A0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BC3 token=0x6016BC3 RVA=0x16C32A0"); }
    }

    [Token(Token = "0x170039FB")]
    public bool IsAllSelectedItemSame
    {
        [Token(Token = "0x6016BC4")]
        [Address(RVA = "0x16C32D0", Offset = "0x16C1CD0", VA = "0x1816C32D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BC4 token=0x6016BC4 RVA=0x16C32D0"); }
    }

    [Token(Token = "0x1400048C")]
    public event Action<Item, bool> OnItemSelectionChanged
    {
        [Token(Token = "0x6016BB4")]
        [Address(RVA = "0x16C27F0", Offset = "0x16C11F0", VA = "0x1816C27F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BB4 token=0x6016BB4 RVA=0x16C27F0"); }
        [Token(Token = "0x6016BB5")]
        [Address(RVA = "0x16C2900", Offset = "0x16C1300", VA = "0x1816C2900")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BB5 token=0x6016BB5 RVA=0x16C2900"); }
    }

    [Token(Token = "0x1400048D")]
    public event Action<Item> OnItemChanged
    {
        [Token(Token = "0x6016BB6")]
        [Address(RVA = "0x16C2A10", Offset = "0x16C1410", VA = "0x1816C2A10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BB6 token=0x6016BB6 RVA=0x16C2A10"); }
        [Token(Token = "0x6016BB7")]
        [Address(RVA = "0x16C2B20", Offset = "0x16C1520", VA = "0x1816C2B20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BB7 token=0x6016BB7 RVA=0x16C2B20"); }
    }

    [Token(Token = "0x1400048E")]
    public event Action<bool, Item> OnOfferTakesMaxCellsChanged
    {
        [Token(Token = "0x6016BB8")]
        [Address(RVA = "0x16C2C30", Offset = "0x16C1630", VA = "0x1816C2C30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BB8 token=0x6016BB8 RVA=0x16C2C30"); }
        [Token(Token = "0x6016BB9")]
        [Address(RVA = "0x16C2D40", Offset = "0x16C1740", VA = "0x1816C2D40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BB9 token=0x6016BB9 RVA=0x16C2D40"); }
    }

    [Token(Token = "0x6016BC5")]
    [Address(RVA = "0x16C3370", Offset = "0x16C1D70", VA = "0x1816C3370")]
    public RagfairNewOfferContext(Grid grid, ItemController itemController, RagFair ragfair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BC5 token=0x6016BC5 RVA=0x16C3370");
    }

    [Token(Token = "0x6016BC6")]
    [Address(RVA = "0x16C3670", Offset = "0x16C2070", VA = "0x1816C3670")]
    public Item GetFirstAvailableItemOrNull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BC6 token=0x6016BC6 RVA=0x16C3670");
    }

    [Token(Token = "0x6016BC7")]
    [Address(RVA = "0x16C3780", Offset = "0x16C2180", VA = "0x1816C3780")]
    public bool TrySelectFirstAvailableItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BC7 token=0x6016BC7 RVA=0x16C3780");
    }

    [Token(Token = "0x6016BC8")]
    [Address(RVA = "0x16C37C0", Offset = "0x16C21C0", VA = "0x1816C37C0")]
    public bool IsLockedByLevel(Item item, out string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BC8 token=0x6016BC8 RVA=0x16C37C0");
    }

    [Token(Token = "0x6016BC9")]
    [Address(RVA = "0x16C3960", Offset = "0x16C2360", VA = "0x1816C3960")]
    public void SelectItem(Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BC9 token=0x6016BC9 RVA=0x16C3960");
    }

    [Token(Token = "0x6016BCA")]
    [Address(RVA = "0x16C3F50", Offset = "0x16C2950", VA = "0x1816C3F50")]
    public void DeselectItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BCA token=0x6016BCA RVA=0x16C3F50");
    }

    [Token(Token = "0x6016BCB")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190")]
    public void InvokeItemChanged(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BCB token=0x6016BCB RVA=0x89A190");
    }

    [Token(Token = "0x6016BCC")]
    [Address(RVA = "0x16C4050", Offset = "0x16C2A50", VA = "0x1816C4050")]
    private void AddToSelection(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BCC token=0x6016BCC RVA=0x16C4050");
    }

    [Token(Token = "0x6016BCD")]
    [Address(RVA = "0x16C4150", Offset = "0x16C2B50", VA = "0x1816C4150")]
    private void UpdateTakenSpace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BCD token=0x6016BCD RVA=0x16C4150");
    }

    [Token(Token = "0x6016BCE")]
    [Address(RVA = "0x16C41F0", Offset = "0x16C2BF0", VA = "0x1816C41F0")]
    private int GetMaxAvailableItemsCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BCE token=0x6016BCE RVA=0x16C41F0");
    }

    [Token(Token = "0x6016BCF")]
    [Address(RVA = "0x16C42F0", Offset = "0x16C2CF0", VA = "0x1816C42F0")]
    private bool CanSelectItemBySize(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BCF token=0x6016BCF RVA=0x16C42F0");
    }

    [Token(Token = "0x6016BD0")]
    [Address(RVA = "0x16C4330", Offset = "0x16C2D30", VA = "0x1816C4330")]
    public void ClearSelectedList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD0 token=0x6016BD0 RVA=0x16C4330");
    }

    [Token(Token = "0x6016BD1")]
    [Address(RVA = "0x16C4530", Offset = "0x16C2F30", VA = "0x1816C4530")]
    public bool HighlightedAtRagfair(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD1 token=0x6016BD1 RVA=0x16C4530");
    }

    [Token(Token = "0x6016BD2")]
    [Address(RVA = "0x16C45D0", Offset = "0x16C2FD0", VA = "0x1816C45D0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD2 token=0x6016BD2 RVA=0x16C45D0");
    }

    [Token(Token = "0x6016BD3")]
    [Address(RVA = "0x16C45F0", Offset = "0x16C2FF0", VA = "0x1816C45F0")]
    [CompilerGenerated]
    private bool _003Cget_IsAllSelectedItemSame_003Eb__35_0(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD3 token=0x6016BD3 RVA=0x16C45F0");
    }

    [Token(Token = "0x6016BD4")]
    [Address(RVA = "0x16C4630", Offset = "0x16C3030", VA = "0x1816C4630")]
    [CompilerGenerated]
    private bool _003CGetFirstAvailableItemOrNull_003Eb__37_0(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD4 token=0x6016BD4 RVA=0x16C4630");
    }
}
