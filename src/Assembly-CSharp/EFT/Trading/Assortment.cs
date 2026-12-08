// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT.Trading;

[Token(Token = "0x200242E")]
public sealed class Assortment
{
    [Serializable]
    [Token(Token = "0x200242F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CD42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CD43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<BarterTemplate, double> _003C_003E9__63_1;

        [Token(Token = "0x400CD44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<BarterVariant, double> _003C_003E9__63_0;

        [Token(Token = "0x400CD45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Requisite, bool> _003C_003E9__71_0;

        [Token(Token = "0x400CD46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Requisite, IEnumerable<TradingItemReference>> _003C_003E9__72_0;

        [Token(Token = "0x400CD47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Item, TradingItemReference> _003C_003E9__75_0;

        [Token(Token = "0x600E48F")]
        [Address(RVA = "0xCAF0C0", Offset = "0xCADAC0", VA = "0x180CAF0C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E48F token=0x600E48F RVA=0xCAF0C0");
        }

        [Token(Token = "0x600E490")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E490 token=0x600E490 RVA=0x6C2000");
        }

        [Token(Token = "0x600E491")]
        [Address(RVA = "0xCAF160", Offset = "0xCADB60", VA = "0x180CAF160")]
        internal double _003CGetBarterPrice_003Eb__63_0(BarterVariant y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E491 token=0x600E491 RVA=0xCAF160");
        }

        [Token(Token = "0x600E492")]
        [Address(RVA = "0xCAF2F0", Offset = "0xCADCF0", VA = "0x180CAF2F0")]
        internal double _003CGetBarterPrice_003Eb__63_1(BarterTemplate j)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E492 token=0x600E492 RVA=0xCAF2F0");
        }

        [Token(Token = "0x600E493")]
        [Address(RVA = "0xCAF310", Offset = "0xCADD10", VA = "0x180CAF310")]
        internal bool _003CSetValidity_003Eb__71_0(Requisite requisite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E493 token=0x600E493 RVA=0xCAF310");
        }

        [Token(Token = "0x600E494")]
        [Address(RVA = "0xB00ED0", Offset = "0xAFF8D0", VA = "0x180B00ED0")]
        internal IEnumerable<TradingItemReference> _003CPurchase_003Eb__72_0(Requisite x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E494 token=0x600E494 RVA=0xB00ED0");
        }

        [Token(Token = "0x600E495")]
        [Address(RVA = "0xCAF370", Offset = "0xCADD70", VA = "0x180CAF370")]
        internal TradingItemReference _003CGetTradingItemReferences_003Eb__75_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E495 token=0x600E495 RVA=0xCAF370");
        }
    }

    [Token(Token = "0x2002430")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x400CD48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Assortment _003C_003E4__this;

        [Token(Token = "0x400CD49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public FlatItem[] allItems;

        [Token(Token = "0x600E496")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E496 token=0x600E496 RVA=0x6C2000");
        }

        [Token(Token = "0x600E497")]
        [Address(RVA = "0xCAF3F0", Offset = "0xCADDF0", VA = "0x180CAF3F0")]
        internal Dictionary<string, Item> _003CUpdateAssortment_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E497 token=0x600E497 RVA=0xCAF3F0");
        }
    }

    [Token(Token = "0x2002431")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_1
    {
        [Token(Token = "0x400CD4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string newItemId;

        [Token(Token = "0x600E498")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E498 token=0x600E498 RVA=0x6C2000");
        }

        [Token(Token = "0x600E499")]
        [Address(RVA = "0xCAF440", Offset = "0xCADE40", VA = "0x180CAF440")]
        internal bool _003CUpdateAssortment_003Eb__1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E499 token=0x600E499 RVA=0xCAF440");
        }
    }

    [Token(Token = "0x2002432")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x400CD4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item subItem;

        [Token(Token = "0x600E49A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E49A token=0x600E49A RVA=0x6C2000");
        }

        [Token(Token = "0x600E49B")]
        [Address(RVA = "0xCAF4B0", Offset = "0xCADEB0", VA = "0x180CAF4B0")]
        internal bool _003CIsBeingSold_003Eb__1(Item sellableItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E49B token=0x600E49B RVA=0xCAF4B0");
        }
    }

    [Token(Token = "0x2002433")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass73_0
    {
        [Token(Token = "0x400CD4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Assortment _003C_003E4__this;

        [Token(Token = "0x400CD4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TradingItemReference[] itemReferences;

        [Token(Token = "0x600E49C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass73_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E49C token=0x600E49C RVA=0x6C2000");
        }

        [Token(Token = "0x600E49D")]
        [Address(RVA = "0xCAF530", Offset = "0xCADF30", VA = "0x180CAF530")]
        internal void _003CSell_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E49D token=0x600E49D RVA=0xCAF530");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002434")]
    [CompilerGenerated]
    private struct _003CPurchase_003Ed__72 : IAsyncStateMachine
    {
        [Token(Token = "0x400CD4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CD4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400CD50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Assortment _003C_003E4__this;

        [Token(Token = "0x400CD51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Item _003CselectedItem_003E5__2;

        [Token(Token = "0x400CD52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IResult _003CpurchaseResult_003E5__3;

        [Token(Token = "0x400CD53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x400CD54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600E49E")]
        [Address(RVA = "0xCAF650", Offset = "0xCAE050", VA = "0x180CAF650", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E49E token=0x600E49E RVA=0xCAF650");
        }

        [Token(Token = "0x600E49F")]
        [Address(RVA = "0xCB00E0", Offset = "0xCAEAE0", VA = "0x180CB00E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E49F token=0x600E49F RVA=0xCB00E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002435")]
    [CompilerGenerated]
    private struct _003CSellAsSavage_003Ed__74 : IAsyncStateMachine
    {
        [Token(Token = "0x400CD55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CD56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400CD57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Assortment _003C_003E4__this;

        [Token(Token = "0x400CD58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string playerId;

        [Token(Token = "0x400CD59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string petId;

        [Token(Token = "0x400CD5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TradingItemReference[] _003CitemReferences_003E5__2;

        [Token(Token = "0x400CD5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E4A0")]
        [Address(RVA = "0xCB0150", Offset = "0xCAEB50", VA = "0x180CB0150", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A0 token=0x600E4A0 RVA=0xCB0150");
        }

        [Token(Token = "0x600E4A1")]
        [Address(RVA = "0xCB0630", Offset = "0xCAF030", VA = "0x180CB0630", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A1 token=0x600E4A1 RVA=0xCB0630");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002436")]
    [CompilerGenerated]
    private struct _003CUpdateAssortment_003Ed__53 : IAsyncStateMachine
    {
        [Token(Token = "0x400CD5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CD5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CD5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Assortment _003C_003E4__this;

        [Token(Token = "0x400CD5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool ignoreTimeout;

        [Token(Token = "0x400CD60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass53_0 _003C_003E8__1;

        [Token(Token = "0x400CD61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Result<TraderAssortment> _003Cresult_003E5__2;

        [Token(Token = "0x400CD62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private List<string> _003CtopLevelItems_003E5__3;

        [Token(Token = "0x400CD63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<Result<TraderAssortment>> _003C_003Eu__1;

        [Token(Token = "0x400CD64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<Dictionary<string, Item>> _003C_003Eu__2;

        [Token(Token = "0x600E4A2")]
        [Address(RVA = "0xCB06A0", Offset = "0xCAF0A0", VA = "0x180CB06A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A2 token=0x600E4A2 RVA=0xCB06A0");
        }

        [Token(Token = "0x600E4A3")]
        [Address(RVA = "0xCB1C00", Offset = "0xCB0600", VA = "0x180CB1C00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A3 token=0x600E4A3 RVA=0xCB1C00");
        }
    }

    [Token(Token = "0x400CD26")]
    private const string ERROR_HEADER = "Error";

    [Token(Token = "0x400CD27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly ITradingSession _trading;

    [Token(Token = "0x400CD28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Grid _stashGrid;

    [Token(Token = "0x400CD29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly ItemFactory _itemFactory;

    [Token(Token = "0x400CD2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Trader _trader;

    [Token(Token = "0x400CD2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly string _traderId;

    [Token(Token = "0x400CD2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Dictionary<Item, Item> _clones;

    [Token(Token = "0x400CD2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Dictionary<string, BarterScheme> _schemes;

    [Token(Token = "0x400CD2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public readonly BindableEvent SelectedItemChanged;

    [Token(Token = "0x400CD2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public readonly BindableEvent ValidityChanged;

    [Token(Token = "0x400CD30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public readonly BindableEvent QuantityChanged;

    [Token(Token = "0x400CD31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public readonly BindableEvent PreparedSumChanged;

    [Token(Token = "0x400CD32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public readonly BindableEvent AssortmentUpdated;

    [Token(Token = "0x400CD33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public readonly BindableEvent TransactionChanged;

    [Token(Token = "0x400CD34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public readonly BindableEvent PreparedItemsChanged;

    [Token(Token = "0x400CD35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action m_RequisiteChanged;

    [Token(Token = "0x400CD36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<Item> m_ItemPrepared;

    [Token(Token = "0x400CD37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public readonly ItemController TraderController;

    [Token(Token = "0x400CD38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public readonly Stash SellingStash;

    [Token(Token = "0x400CD39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public readonly Grid SellingTableGrid;

    [Token(Token = "0x400CD3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public readonly List<Requisite> CurrentRequisites;

    [Token(Token = "0x400CD3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private int _currentQuantity;

    [Token(Token = "0x400CD3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Item SelectedItem__BackingField;

    [Token(Token = "0x400CD3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Dictionary<string, int> LoyalLevelItems__BackingField;

    [Token(Token = "0x400CD3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Trader.ItemPrice PreparedSum__BackingField;

    [Token(Token = "0x400CD3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _transactionInProgress;

    [Token(Token = "0x400CD40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    private float _buyRestrictionMul;

    [Token(Token = "0x400CD41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private bool IsValid__BackingField;

    [Token(Token = "0x170020F5")]
    public int CurrentQuantity
    {
        [Token(Token = "0x600E467")]
        [Address(RVA = "0x729930", Offset = "0x728330", VA = "0x180729930")]
        get
        {
            // Reimplemented token=0x0600E467 nativeRVA=0x729930.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentQuantity;
        }
        [Token(Token = "0x600E468")]
        [Address(RVA = "0xCAADA0", Offset = "0xCA97A0", VA = "0x180CAADA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E468 token=0x600E468 RVA=0xCAADA0"); }
    }

    [Token(Token = "0x170020F6")]
    public int SelectedItemBuyRestrictionMax
    {
        [Token(Token = "0x600E469")]
        [Address(RVA = "0xCAAFA0", Offset = "0xCA99A0", VA = "0x180CAAFA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E469 token=0x600E469 RVA=0xCAAFA0"); }
    }

    [Token(Token = "0x170020F7")]
    public Item SelectedItem
    {
        [Token(Token = "0x600E46A")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E46A nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedItem__BackingField;
        }
        [Token(Token = "0x600E46B")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E46B token=0x600E46B RVA=0x722C40"); }
    }

    [Token(Token = "0x170020F8")]
    public Dictionary<string, int> LoyalLevelItems
    {
        [Token(Token = "0x600E46C")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E46C nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LoyalLevelItems__BackingField;
        }
        [Token(Token = "0x600E46D")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E46D token=0x600E46D RVA=0x722CB0"); }
    }

    [Token(Token = "0x170020F9")]
    public Trader.ItemPrice PreparedSum
    {
        [Token(Token = "0x600E46E")]
        [Address(RVA = "0xCAAFD0", Offset = "0xCA99D0", VA = "0x180CAAFD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E46E token=0x600E46E RVA=0xCAAFD0"); }
        [Token(Token = "0x600E46F")]
        [Address(RVA = "0xCAB000", Offset = "0xCA9A00", VA = "0x180CAB000")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E46F token=0x600E46F RVA=0xCAB000"); }
    }

    [Token(Token = "0x170020FA")]
    public bool TransactionInProgress
    {
        [Token(Token = "0x600E470")]
        [Address(RVA = "0xCAB080", Offset = "0xCA9A80", VA = "0x180CAB080")]
        get
        {
            // Reimplemented token=0x0600E470 nativeRVA=0xCAB080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._transactionInProgress;
        }
        [Token(Token = "0x600E471")]
        [Address(RVA = "0xCAB090", Offset = "0xCA9A90", VA = "0x180CAB090")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E471 token=0x600E471 RVA=0xCAB090"); }
    }

    [Token(Token = "0x170020FB")]
    public bool IsValid
    {
        [Token(Token = "0x600E472")]
        [Address(RVA = "0x777450", Offset = "0x775E50", VA = "0x180777450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E472 nativeRVA=0x777450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsValid__BackingField;
        }
        [Token(Token = "0x600E473")]
        [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E473 nativeRVA=0x7C3D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsValid__BackingField = value;
        }
    }

    [Token(Token = "0x170020FC")]
    private CompoundItem[] GetTraderCollections
    {
        [Token(Token = "0x600E47A")]
        [Address(RVA = "0xCAC5A0", Offset = "0xCAAFA0", VA = "0x180CAC5A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E47A token=0x600E47A RVA=0xCAC5A0"); }
    }

    [Token(Token = "0x1400028E")]
    public event Action RequisiteChanged
    {
        [Token(Token = "0x600E463")]
        [Address(RVA = "0xCAA960", Offset = "0xCA9360", VA = "0x180CAA960")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E463 token=0x600E463 RVA=0xCAA960"); }
        [Token(Token = "0x600E464")]
        [Address(RVA = "0xCAAA60", Offset = "0xCA9460", VA = "0x180CAAA60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E464 token=0x600E464 RVA=0xCAAA60"); }
    }

    [Token(Token = "0x1400028F")]
    public event Action<Item> ItemPrepared
    {
        [Token(Token = "0x600E465")]
        [Address(RVA = "0xCAAB60", Offset = "0xCA9560", VA = "0x180CAAB60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E465 token=0x600E465 RVA=0xCAAB60"); }
        [Token(Token = "0x600E466")]
        [Address(RVA = "0xCAAC80", Offset = "0xCA9680", VA = "0x180CAAC80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E466 token=0x600E466 RVA=0xCAAC80"); }
    }

    [Token(Token = "0x600E474")]
    [Address(RVA = "0xCAB0C0", Offset = "0xCA9AC0", VA = "0x180CAB0C0")]
    public Assortment(
        Trader trader,
        ITradingSession trading,
        ItemController traderController,
        TraderAssortment traderAssortment,
        string traderId,
        string traderNickname
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E474 token=0x600E474 RVA=0xCAB0C0");
    }

    [Token(Token = "0x600E475")]
    [Address(RVA = "0xCABD70", Offset = "0xCAA770", VA = "0x180CABD70")]
    [AsyncStateMachine(typeof(_003CUpdateAssortment_003Ed__53))]
    public Task UpdateAssortment(bool ignoreTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E475 token=0x600E475 RVA=0xCABD70");
    }

    [Token(Token = "0x600E476")]
    [Address(RVA = "0xCABF50", Offset = "0xCAA950", VA = "0x180CABF50")]
    public void PrepareToSell(Item item, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E476 token=0x600E476 RVA=0xCABF50");
    }

    [Token(Token = "0x600E477")]
    [Address(RVA = "0xCAC220", Offset = "0xCAAC20", VA = "0x180CAC220")]
    public bool IsBeingSold(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E477 token=0x600E477 RVA=0xCAC220");
    }

    [Token(Token = "0x600E478")]
    [Address(RVA = "0xCAC2D0", Offset = "0xCAACD0", VA = "0x180CAC2D0")]
    [CanBeNull]
    private GridItemAddress QuickFindTradingLocation(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E478 token=0x600E478 RVA=0xCAC2D0");
    }

    [Token(Token = "0x600E479")]
    [Address(RVA = "0xCAC300", Offset = "0xCAAD00", VA = "0x180CAC300")]
    public bool QuickFindTradingAppropriatePlace(Item item, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E479 token=0x600E479 RVA=0xCAC300");
    }

    [Token(Token = "0x600E47B")]
    [Address(RVA = "0xCAC6E0", Offset = "0xCAB0E0", VA = "0x180CAC6E0")]
    public bool CanPrepareItemToSell(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E47B token=0x600E47B RVA=0xCAC6E0");
    }

    [Token(Token = "0x600E47C")]
    [Address(RVA = "0xCAC7A0", Offset = "0xCAB1A0", VA = "0x180CAC7A0")]
    [CanBeNull]
    public BarterScheme GetSchemeForItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E47C token=0x600E47C RVA=0xCAC7A0");
    }

    [Token(Token = "0x600E47D")]
    [Address(RVA = "0xCAC8D0", Offset = "0xCAB2D0", VA = "0x180CAC8D0")]
    [CanBeNull]
    public BarterScheme GetSchemeForClone(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E47D token=0x600E47D RVA=0xCAC8D0");
    }

    [Token(Token = "0x600E47E")]
    [Address(RVA = "0xCAC9F0", Offset = "0xCAB3F0", VA = "0x180CAC9F0")]
    public Trader.ItemPrice? GetBarterPrice(params Item[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E47E token=0x600E47E RVA=0xCAC9F0");
    }

    [Token(Token = "0x600E47F")]
    [Address(RVA = "0xCACE90", Offset = "0xCAB890", VA = "0x180CACE90")]
    public void SelectItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E47F token=0x600E47F RVA=0xCACE90");
    }

    [Token(Token = "0x600E480")]
    [Address(RVA = "0xCACFC0", Offset = "0xCAB9C0", VA = "0x180CACFC0")]
    private void ClearRequisitesList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E480 token=0x600E480 RVA=0xCACFC0");
    }

    [Token(Token = "0x600E481")]
    [Address(RVA = "0xCAD2E0", Offset = "0xCABCE0", VA = "0x180CAD2E0")]
    private void SelectScheme([CanBeNull] Item selectedItem, int schemeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E481 token=0x600E481 RVA=0xCAD2E0");
    }

    [Token(Token = "0x600E482")]
    [Address(RVA = "0xCAD750", Offset = "0xCAC150", VA = "0x180CAD750")]
    private void OnRequisiteChanged(Requisite requisite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E482 token=0x600E482 RVA=0xCAD750");
    }

    [Token(Token = "0x600E483")]
    [Address(RVA = "0xCAD790", Offset = "0xCAC190", VA = "0x180CAD790")]
    public void ClearSellItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E483 token=0x600E483 RVA=0xCAD790");
    }

    [Token(Token = "0x600E484")]
    [Address(RVA = "0xCADD40", Offset = "0xCAC740", VA = "0x180CADD40")]
    public void UnprepareSellItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E484 token=0x600E484 RVA=0xCADD40");
    }

    [Token(Token = "0x600E485")]
    [Address(RVA = "0xCAE040", Offset = "0xCACA40", VA = "0x180CAE040")]
    public void ClearPreparedItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E485 token=0x600E485 RVA=0xCAE040");
    }

    [Token(Token = "0x600E486")]
    [Address(RVA = "0xCAE1B0", Offset = "0xCACBB0", VA = "0x180CAE1B0")]
    public void SetValidity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E486 token=0x600E486 RVA=0xCAE1B0");
    }

    [Token(Token = "0x600E487")]
    [Address(RVA = "0xCAE350", Offset = "0xCACD50", VA = "0x180CAE350")]
    [AsyncStateMachine(typeof(_003CPurchase_003Ed__72))]
    public Task<IResult> Purchase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E487 token=0x600E487 RVA=0xCAE350");
    }

    [Token(Token = "0x600E488")]
    [Address(RVA = "0xCAE4F0", Offset = "0xCACEF0", VA = "0x180CAE4F0")]
    public void Sell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E488 token=0x600E488 RVA=0xCAE4F0");
    }

    [Token(Token = "0x600E489")]
    [Address(RVA = "0xCAE750", Offset = "0xCAD150", VA = "0x180CAE750")]
    [AsyncStateMachine(typeof(_003CSellAsSavage_003Ed__74))]
    public Task<IResult> SellAsSavage(string playerId, string petId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E489 token=0x600E489 RVA=0xCAE750");
    }

    [Token(Token = "0x600E48A")]
    [Address(RVA = "0xCAE9A0", Offset = "0xCAD3A0", VA = "0x180CAE9A0")]
    private TradingItemReference[] GetTradingItemReferences()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E48A token=0x600E48A RVA=0xCAE9A0");
    }

    [Token(Token = "0x600E48B")]
    [Address(RVA = "0xCAEC10", Offset = "0xCAD610", VA = "0x180CAEC10")]
    private void UpdateQuestsBackendCounters(TradingItemReference[] itemReferences)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E48B token=0x600E48B RVA=0xCAEC10");
    }

    [Token(Token = "0x600E48C")]
    [Address(RVA = "0xCAED90", Offset = "0xCAD790", VA = "0x180CAED90")]
    [CompilerGenerated]
    private bool _003CIsBeingSold_003Eb__55_0(Item subItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E48C token=0x600E48C RVA=0xCAED90");
    }

    [Token(Token = "0x600E48D")]
    [Address(RVA = "0xCAEF10", Offset = "0xCAD910", VA = "0x180CAEF10")]
    [CompilerGenerated]
    private Requisite _003CSelectScheme_003Eb__66_0(BarterTemplate x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E48D token=0x600E48D RVA=0xCAEF10");
    }

    [Token(Token = "0x600E48E")]
    [Address(RVA = "0xCAEFE0", Offset = "0xCAD9E0", VA = "0x180CAEFE0")]
    [CompilerGenerated]
    private OperationResult<DiscardResult> _003CClearSellItems_003Eb__68_0(KeyValuePair<Item, LocationInGrid> item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E48E token=0x600E48E RVA=0xCAEFE0");
    }
}
