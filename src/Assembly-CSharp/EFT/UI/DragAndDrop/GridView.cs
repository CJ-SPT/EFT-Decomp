// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EB5")]
public class GridView : UIElement, IContainerView, IAddHandler, IItemRelatedView, IRemoveHandler, IRefreshHandler
{
    [Serializable]
    [Token(Token = "0x2003EB6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40144B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40144BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Predicate<ItemView> _003C_003E9__35_0;

        [Token(Token = "0x40144BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<Item, LocationInGrid>, Item> _003C_003E9__42_0;

        [Token(Token = "0x40144BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<Item, LocationInGrid>, LocationInGrid> _003C_003E9__42_1;

        [Token(Token = "0x40144BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Predicate<ItemView> _003C_003E9__45_0;

        [Token(Token = "0x40144BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Predicate<ItemView> _003C_003E9__45_1;

        [Token(Token = "0x40144BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Predicate<ItemView> _003C_003E9__46_0;

        [Token(Token = "0x40144C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Predicate<ItemView> _003C_003E9__46_1;

        [Token(Token = "0x6017E0E")]
        [Address(RVA = "0x1840560", Offset = "0x183EF60", VA = "0x181840560")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E0E token=0x6017E0E RVA=0x1840560");
        }

        [Token(Token = "0x6017E0F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E0F token=0x6017E0F RVA=0x6C2000");
        }

        [Token(Token = "0x6017E10")]
        [Address(RVA = "0x1840600", Offset = "0x183F000", VA = "0x181840600")]
        internal bool _003CItemFoundHandler_003Eb__35_0(ItemView iv)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E10 token=0x6017E10 RVA=0x1840600");
        }

        [Token(Token = "0x6017E11")]
        [Address(RVA = "0x1840620", Offset = "0x183F020", VA = "0x181840620")]
        internal Item _003CMagnifyIfPossible_003Eb__42_0(KeyValuePair<Item, LocationInGrid> elem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E11 token=0x6017E11 RVA=0x1840620");
        }

        [Token(Token = "0x6017E12")]
        [Address(RVA = "0x1840660", Offset = "0x183F060", VA = "0x181840660")]
        internal LocationInGrid _003CMagnifyIfPossible_003Eb__42_1(KeyValuePair<Item, LocationInGrid> elem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E12 token=0x6017E12 RVA=0x1840660");
        }

        [Token(Token = "0x6017E13")]
        [Address(RVA = "0x18406A0", Offset = "0x183F0A0", VA = "0x1818406A0")]
        internal bool _003CEFT_002EIAddHandler_002EOnItemAdded_003Eb__45_0(ItemView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E13 token=0x6017E13 RVA=0x18406A0");
        }

        [Token(Token = "0x6017E14")]
        [Address(RVA = "0x18406A0", Offset = "0x183F0A0", VA = "0x1818406A0")]
        internal bool _003CEFT_002EIAddHandler_002EOnItemAdded_003Eb__45_1(ItemView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E14 token=0x6017E14 RVA=0x18406A0");
        }

        [Token(Token = "0x6017E15")]
        [Address(RVA = "0x18406E0", Offset = "0x183F0E0", VA = "0x1818406E0")]
        internal bool _003CEFT_002EIRemoveHandler_002EOnItemRemoved_003Eb__46_0(ItemView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E15 token=0x6017E15 RVA=0x18406E0");
        }

        [Token(Token = "0x6017E16")]
        [Address(RVA = "0x18406E0", Offset = "0x183F0E0", VA = "0x1818406E0")]
        internal bool _003CEFT_002EIRemoveHandler_002EOnItemRemoved_003Eb__46_1(ItemView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E16 token=0x6017E16 RVA=0x18406E0");
        }
    }

    [Token(Token = "0x2003EB7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x40144C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IItemOwner itemOwner;

        [Token(Token = "0x40144C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GridView _003C_003E4__this;

        [Token(Token = "0x40144C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IPlayerSearchController playerSearchController;

        [Token(Token = "0x6017E17")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E17 token=0x6017E17 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E18")]
        [Address(RVA = "0x1840720", Offset = "0x183F120", VA = "0x181840720")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E18 token=0x6017E18 RVA=0x1840720");
        }

        [Token(Token = "0x6017E19")]
        [Address(RVA = "0x1840780", Offset = "0x183F180", VA = "0x181840780")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E19 token=0x6017E19 RVA=0x1840780");
        }

        [Token(Token = "0x6017E1A")]
        [Address(RVA = "0x1840910", Offset = "0x183F310", VA = "0x181840910")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E1A token=0x6017E1A RVA=0x1840910");
        }

        [Token(Token = "0x6017E1B")]
        [Address(RVA = "0x1840990", Offset = "0x183F390", VA = "0x181840990")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E1B token=0x6017E1B RVA=0x1840990");
        }
    }

    [Token(Token = "0x2003EB8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x40144C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GridItemAddress gridItemAddress;

        [Token(Token = "0x40144C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GridView _003C_003E4__this;

        [Token(Token = "0x6017E1C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E1C token=0x6017E1C RVA=0x6C2000");
        }

        [Token(Token = "0x6017E1D")]
        [Address(RVA = "0x1840A40", Offset = "0x183F440", VA = "0x181840A40")]
        internal bool _003CManageActiveEvents_003Eb__0(ItemView x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E1D token=0x6017E1D RVA=0x1840A40");
        }
    }

    [Token(Token = "0x2003EB9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_1
    {
        [Token(Token = "0x40144C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GridItemAddress gridItemAddress;

        [Token(Token = "0x40144C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public GridView _003C_003E4__this;

        [Token(Token = "0x6017E1E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E1E token=0x6017E1E RVA=0x6C2000");
        }

        [Token(Token = "0x6017E1F")]
        [Address(RVA = "0x1840A40", Offset = "0x183F440", VA = "0x181840A40")]
        internal bool _003CManageActiveEvents_003Eb__1(ItemView x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E1F token=0x6017E1F RVA=0x1840A40");
        }
    }

    [Token(Token = "0x2003EBA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass62_0
    {
        [Token(Token = "0x40144C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DragItemContext itemContext;

        [Token(Token = "0x6017E20")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass62_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E20 token=0x6017E20 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E21")]
        [Address(RVA = "0x1840AD0", Offset = "0x183F4D0", VA = "0x181840AD0")]
        internal DragItemContext _003CAcceptItem_003Eb__0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E21 token=0x6017E21 RVA=0x1840AD0");
        }
    }

    [Token(Token = "0x2003EBB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass63_0
    {
        [Token(Token = "0x40144C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SplitResult _003CsplitResult_003E5__2;

        [Token(Token = "0x40144CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TransferResult _003CtransferResult_003E5__3;

        [Token(Token = "0x40144CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GridView _003C_003E4__this;

        [Token(Token = "0x6017E22")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass63_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E22 token=0x6017E22 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E23")]
        [Address(RVA = "0x1840C00", Offset = "0x183F600", VA = "0x181840C00")]
        internal void _003CAcceptOnce_003Eb__1(int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E23 token=0x6017E23 RVA=0x1840C00");
        }

        [Token(Token = "0x6017E24")]
        [Address(RVA = "0x1840C80", Offset = "0x183F680", VA = "0x181840C80")]
        internal void _003CAcceptOnce_003Eb__3(int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E24 token=0x6017E24 RVA=0x1840C80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EBC")]
    [CompilerGenerated]
    private struct _003CAcceptItem_003Ed__62 : IAsyncStateMachine
    {
        [Token(Token = "0x40144CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40144CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40144CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DragItemContext itemContext;

        [Token(Token = "0x40144CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GridView _003C_003E4__this;

        [Token(Token = "0x40144D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemContext targetItemContext;

        [Token(Token = "0x40144D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass62_0 _003C_003E8__1;

        [Token(Token = "0x40144D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private bool _003CctrlPressed_003E5__2;

        [Token(Token = "0x40144D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private IEnumerator<DragItemContext> _003C_003E7__wrap2;

        [Token(Token = "0x40144D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private DragItemContext _003CtempContext_003E5__4;

        [Token(Token = "0x40144D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private bool _003CcontinueOperation_003E5__5;

        [Token(Token = "0x40144D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
        private bool _003Cexit_003E5__6;

        [Token(Token = "0x40144D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<OperationResult> _003C_003Eu__1;

        [Token(Token = "0x6017E25")]
        [Address(RVA = "0x1840E90", Offset = "0x183F890", VA = "0x181840E90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E25 token=0x6017E25 RVA=0x1840E90");
        }

        [Token(Token = "0x6017E26")]
        [Address(RVA = "0x1841EA0", Offset = "0x18408A0", VA = "0x181841EA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E26 token=0x6017E26 RVA=0x1841EA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EBD")]
    [CompilerGenerated]
    private struct _003CAcceptOnce_003Ed__63 : IAsyncStateMachine
    {
        [Token(Token = "0x40144D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40144D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<OperationResult> _003C_003Et__builder;

        [Token(Token = "0x40144DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GridView _003C_003E4__this;

        [Token(Token = "0x40144DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DragItemContext itemContext;

        [Token(Token = "0x40144DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemContext targetItemContext;

        [Token(Token = "0x40144DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool ctrlPressed;

        [Token(Token = "0x40144DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private OperationResult _003CpossibleOperation_003E5__2;

        [Token(Token = "0x40144DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x40144E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6017E27")]
        [Address(RVA = "0x1841F00", Offset = "0x1840900", VA = "0x181841F00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E27 token=0x6017E27 RVA=0x1841F00");
        }

        [Token(Token = "0x6017E28")]
        [Address(RVA = "0x1842B60", Offset = "0x1841560", VA = "0x181842B60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E28 token=0x6017E28 RVA=0x1842B60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EBE")]
    [CompilerGenerated]
    private struct _003CMagnifyIfPossible_003Ed__42 : IAsyncStateMachine
    {
        [Token(Token = "0x40144E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40144E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40144E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GridView _003C_003E4__this;

        [Token(Token = "0x40144E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Rect rect;

        [Token(Token = "0x40144E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool force;

        [Token(Token = "0x40144E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CancellationToken _003CcurrentCancellation_003E5__2;

        [Token(Token = "0x40144E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private bool _003CisAsync_003E5__3;

        [Token(Token = "0x40144E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private int _003CcreatedItems_003E5__4;

        [Token(Token = "0x40144E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Dictionary<Item, LocationInGrid>.Enumerator _003C_003E7__wrap4;

        [Token(Token = "0x40144EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017E29")]
        [Address(RVA = "0x1842BD0", Offset = "0x18415D0", VA = "0x181842BD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E29 token=0x6017E29 RVA=0x1842BD0");
        }

        [Token(Token = "0x6017E2A")]
        [Address(RVA = "0x1843F90", Offset = "0x1842990", VA = "0x181843F90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E2A token=0x6017E2A RVA=0x1843F90");
        }
    }

    [Token(Token = "0x40144A1")]
    private const int CELL_SIZE = 63;

    [Token(Token = "0x40144A2")]
    private const int ASYNC_ITEM_BATCH_SIZE = 8;

    [Token(Token = "0x40144A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _highlightPanel;

    [Token(Token = "0x40144A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private bool _nonInteractable;

    [Token(Token = "0x40144A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    [SerializeField]
    private bool _isAsyncAllowed;

    [Token(Token = "0x40144A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private FilterPanel _filterPanel;

    [Token(Token = "0x40144A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private bool _drawDebugGizmos;

    [Token(Token = "0x40144A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x89")]
    private bool _asyncCreationAllowed;

    [Token(Token = "0x40144A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private ItemContext SourceContext__BackingField;

    [Token(Token = "0x40144AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private bool _isMagnified;

    [NonSerialized]
    [Token(Token = "0x40144AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public Grid Grid;

    [Token(Token = "0x40144AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    protected readonly Dictionary<string, ItemView> ItemViews;

    [Token(Token = "0x40144AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private IItemOwner _itemOwner;

    [Token(Token = "0x40144AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    protected ItemController _itemController;

    [Token(Token = "0x40144AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x40144B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private IntRect? _visibleLocalRect;

    [NonSerialized]
    [Token(Token = "0x40144B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private RectTransform _rectTransform;

    [Token(Token = "0x40144B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected static readonly Color InvalidOperationColor;

    [Token(Token = "0x40144B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected static readonly Color ValidMoveColor;

    [Token(Token = "0x40144B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static readonly Color _swapColor;

    [Token(Token = "0x40144B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private static readonly Color _splitMergeColor;

    [Token(Token = "0x40144B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x40144B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private Rect _cachedRect;

    [Token(Token = "0x40144B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private IntVec2 _gridSize;

    [Token(Token = "0x17003C35")]
    protected FilterPanel FilterPanel
    {
        [Token(Token = "0x6017DE1")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x06017DE1 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._filterPanel;
        }
    }

    [Token(Token = "0x17003C36")]
    public ItemContext SourceContext
    {
        [Token(Token = "0x6017DE2")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017DE2 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SourceContext__BackingField;
        }
        [Token(Token = "0x6017DE3")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DE3 token=0x6017DE3 RVA=0x722A40"); }
    }

    [Token(Token = "0x17003C37")]
    public bool IsMagnified
    {
        [Token(Token = "0x6017DE4")]
        [Address(RVA = "0x183A340", Offset = "0x1838D40", VA = "0x18183A340")]
        private get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DE4 token=0x6017DE4 RVA=0x183A340"); }
        [Token(Token = "0x6017DE5")]
        [Address(RVA = "0x72C1D0", Offset = "0x72ABD0", VA = "0x18072C1D0")]
        set
        {
            // Reimplemented token=0x06017DE5 nativeRVA=0x72C1D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._isMagnified = value;
        }
    }

    [Token(Token = "0x17003C38")]
    public IEnumerable<ItemView> GridItemViews
    {
        [Token(Token = "0x6017DE6")]
        [Address(RVA = "0x183A3A0", Offset = "0x1838DA0", VA = "0x18183A3A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DE6 token=0x6017DE6 RVA=0x183A3A0"); }
    }

    [Token(Token = "0x6017DE7")]
    [Address(RVA = "0x183A3F0", Offset = "0x1838DF0", VA = "0x18183A3F0")]
    public void Show(
        Grid grid,
        [NotNull] ItemContext parentContext,
        [NotNull] ItemController itemController,
        ItemUiContext itemUiContext,
        [Optional] FilterPanel filterPanel,
        bool magnify = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DE7 token=0x6017DE7 RVA=0x183A3F0");
    }

    [Token(Token = "0x6017DE8")]
    [Address(RVA = "0x183AEE0", Offset = "0x18398E0", VA = "0x18183AEE0")]
    private void ItemFoundHandler(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DE8 token=0x6017DE8 RVA=0x183AEE0");
    }

    [Token(Token = "0x6017DE9")]
    [Address(RVA = "0x183B330", Offset = "0x1839D30", VA = "0x18183B330")]
    private void OnGridResized(int gridWidth, int gridHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DE9 token=0x6017DE9 RVA=0x183B330");
    }

    [Token(Token = "0x6017DEA")]
    [Address(RVA = "0x183B340", Offset = "0x1839D40", VA = "0x18183B340")]
    protected bool TrySetGridSize(int gridWidth, int gridHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DEA token=0x6017DEA RVA=0x183B340");
    }

    [Token(Token = "0x6017DEB")]
    [Address(RVA = "0x183B540", Offset = "0x1839F40", VA = "0x18183B540")]
    private void PrepareView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DEB token=0x6017DEB RVA=0x183B540");
    }

    [Token(Token = "0x6017DEC")]
    [Address(RVA = "0x183B5A0", Offset = "0x1839FA0", VA = "0x18183B5A0", Slot = "29")]
    protected virtual void PrepareItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DEC token=0x6017DEC RVA=0x183B5A0");
    }

    [Token(Token = "0x6017DED")]
    [Address(RVA = "0x183B910", Offset = "0x183A310", VA = "0x18183B910")]
    private void ManageActiveEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DED token=0x6017DED RVA=0x183B910");
    }

    [Token(Token = "0x6017DEE")]
    [Address(RVA = "0x183C6B0", Offset = "0x183B0B0", VA = "0x18183C6B0")]
    protected void MagnifyIfPossible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DEE token=0x6017DEE RVA=0x183C6B0");
    }

    [Token(Token = "0x6017DEF")]
    [Address(RVA = "0x183C780", Offset = "0x183B180", VA = "0x18183C780")]
    [AsyncStateMachine(typeof(_003CMagnifyIfPossible_003Ed__42))]
    public Task MagnifyIfPossible(Rect rect, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DEF token=0x6017DEF RVA=0x183C780");
    }

    [Token(Token = "0x6017DF0")]
    [Address(RVA = "0x183C980", Offset = "0x183B380", VA = "0x18183C980")]
    public void SetAsyncCreationAllowed(bool allowed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF0 token=0x6017DF0 RVA=0x183C980");
    }

    [Token(Token = "0x6017DF1")]
    [Address(RVA = "0x183C990", Offset = "0x183B390", VA = "0x18183C990")]
    [UsedImplicitly]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF1 token=0x6017DF1 RVA=0x183C990");
    }

    [Token(Token = "0x6017DF2")]
    [Address(RVA = "0x183CC20", Offset = "0x183B620", VA = "0x18183CC20", Slot = "26")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF2 token=0x6017DF2 RVA=0x183CC20");
    }

    [Token(Token = "0x6017DF3")]
    [Address(RVA = "0x183D200", Offset = "0x183BC00", VA = "0x18183D200", Slot = "27")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF3 token=0x6017DF3 RVA=0x183D200");
    }

    [Token(Token = "0x6017DF4")]
    [Address(RVA = "0x183D7F0", Offset = "0x183C1F0", VA = "0x18183D7F0", Slot = "28")]
    private void EFT_002EIRefreshHandler_002EOnRefreshItem(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF4 token=0x6017DF4 RVA=0x183D7F0");
    }

    [Token(Token = "0x6017DF5")]
    [Address(RVA = "0x183DA60", Offset = "0x183C460", VA = "0x18183DA60")]
    protected void SetItemViewPosition(ItemView itemView, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF5 token=0x6017DF5 RVA=0x183DA60");
    }

    [Token(Token = "0x6017DF6")]
    [Address(RVA = "0x183DD00", Offset = "0x183C700", VA = "0x18183DD00")]
    private ItemView CreateItemView(Item item, LocationInGrid location, ItemUiContext itemUiContext, [Optional] IItemOwner itemOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF6 token=0x6017DF6 RVA=0x183DD00");
    }

    [Token(Token = "0x6017DF7")]
    [Address(RVA = "0x183DF10", Offset = "0x183C910", VA = "0x18183DF10")]
    private void AddItemView(ItemView itemView, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF7 token=0x6017DF7 RVA=0x183DF10");
    }

    [Token(Token = "0x6017DF8")]
    [Address(RVA = "0x183E0C0", Offset = "0x183CAC0", VA = "0x18183E0C0")]
    private void ShowHighlightPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF8 token=0x6017DF8 RVA=0x183E0C0");
    }

    [Token(Token = "0x6017DF9")]
    [Address(RVA = "0x1670B20", Offset = "0x166F520", VA = "0x181670B20")]
    private void HideHighlightPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DF9 token=0x6017DF9 RVA=0x1670B20");
    }

    [Token(Token = "0x6017DFA")]
    [Address(RVA = "0x183E1B0", Offset = "0x183CBB0", VA = "0x18183E1B0", Slot = "30")]
    protected virtual Color GetHighlightColor(
        DragItemContext itemContext,
        OperationResult possibleOperation,
        [CanBeNull] ItemContext targetItemContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DFA token=0x6017DFA RVA=0x183E1B0");
    }

    [Token(Token = "0x6017DFB")]
    [Address(RVA = "0x183E3E0", Offset = "0x183CDE0", VA = "0x18183E3E0", Slot = "19")]
    public void HighlightItemViewPosition(DragItemContext itemContext, ItemContext targetItemContext, bool preview)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DFB token=0x6017DFB RVA=0x183E3E0");
    }

    [Token(Token = "0x6017DFC")]
    [Address(RVA = "0x183ED10", Offset = "0x183D710", VA = "0x18183ED10", Slot = "31")]
    public virtual bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DFC token=0x6017DFC RVA=0x183ED10");
    }

    [Token(Token = "0x6017DFD")]
    [Address(RVA = "0x183F120", Offset = "0x183DB20", VA = "0x18183F120", Slot = "20")]
    public void DisableHighlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DFD token=0x6017DFD RVA=0x183F120");
    }

    [Token(Token = "0x6017DFE")]
    [Address(RVA = "0x183F270", Offset = "0x183DC70", VA = "0x18183F270")]
    public LocationInGrid CalculateItemLocation(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DFE token=0x6017DFE RVA=0x183F270");
    }

    [Token(Token = "0x6017DFF")]
    [Address(RVA = "0x183F610", Offset = "0x183E010", VA = "0x18183F610")]
    private Item GetTargetItem(ItemContext targetItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DFF token=0x6017DFF RVA=0x183F610");
    }

    [Token(Token = "0x6017E00")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void DragStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E00 token=0x6017E00 RVA=0x6C2000");
    }

    [Token(Token = "0x6017E01")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public void DragCancelled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E01 token=0x6017E01 RVA=0x6C2000");
    }

    [Token(Token = "0x6017E02")]
    [Address(RVA = "0x183F630", Offset = "0x183E030", VA = "0x18183F630", Slot = "24")]
    public bool CanDrag(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E02 token=0x6017E02 RVA=0x183F630");
    }

    [Token(Token = "0x6017E03")]
    [Address(RVA = "0x183F6F0", Offset = "0x183E0F0", VA = "0x18183F6F0", Slot = "32")]
    [AsyncStateMachine(typeof(_003CAcceptItem_003Ed__62))]
    public virtual Task AcceptItem(DragItemContext itemContext, ItemContext targetItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E03 token=0x6017E03 RVA=0x183F6F0");
    }

    [Token(Token = "0x6017E04")]
    [Address(RVA = "0x183F980", Offset = "0x183E380", VA = "0x18183F980")]
    [AsyncStateMachine(typeof(_003CAcceptOnce_003Ed__63))]
    private Task<OperationResult> AcceptOnce(DragItemContext itemContext, ItemContext targetItemContext, bool ctrlPressed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E04 token=0x6017E04 RVA=0x183F980");
    }

    [Token(Token = "0x6017E05")]
    [Address(RVA = "0x183FBF0", Offset = "0x183E5F0", VA = "0x18183FBF0")]
    [CanBeNull]
    private ItemView FindItemView(Item item, [Optional] Predicate<ItemView> predicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E05 token=0x6017E05 RVA=0x183FBF0");
    }

    [Token(Token = "0x6017E06")]
    [Address(RVA = "0x183FCB0", Offset = "0x183E6B0", VA = "0x18183FCB0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E06 token=0x6017E06 RVA=0x183FCB0");
    }

    [Token(Token = "0x6017E07")]
    [Address(RVA = "0x1840140", Offset = "0x183EB40", VA = "0x181840140")]
    public GridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E07 token=0x6017E07 RVA=0x1840140");
    }

    [Token(Token = "0x6017E08")]
    [Address(RVA = "0x1840210", Offset = "0x183EC10", VA = "0x181840210")]
    static GridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E08 token=0x6017E08 RVA=0x1840210");
    }

    [Token(Token = "0x6017E09")]
    [Address(RVA = "0x18402B0", Offset = "0x183ECB0", VA = "0x1818402B0")]
    [CompilerGenerated]
    internal static int _003CAcceptItem_003Eg__GetAmmoCapacity_007C62_1(Magazine mag, Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E09 token=0x6017E09 RVA=0x18402B0");
    }

    [Token(Token = "0x6017E0A")]
    [Address(RVA = "0x1840330", Offset = "0x183ED30", VA = "0x181840330")]
    [CompilerGenerated]
    internal static int _003CAcceptItem_003Eg__GetAmmoCapacityForMultiBarrel_007C62_2(Weapon weapon, Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E0A token=0x6017E0A RVA=0x1840330");
    }

    [Token(Token = "0x6017E0B")]
    [Address(RVA = "0x1840370", Offset = "0x183ED70", VA = "0x181840370")]
    [CompilerGenerated]
    private void _003CAcceptOnce_003Eb__63_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E0B token=0x6017E0B RVA=0x1840370");
    }

    [Token(Token = "0x6017E0C")]
    [Address(RVA = "0x1840370", Offset = "0x183ED70", VA = "0x181840370")]
    [CompilerGenerated]
    private void _003CAcceptOnce_003Eb__63_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E0C token=0x6017E0C RVA=0x1840370");
    }

    [Token(Token = "0x6017E0D")]
    [Address(RVA = "0x18403C0", Offset = "0x183EDC0", VA = "0x1818403C0")]
    [CompilerGenerated]
    private Task _003CAcceptOnce_003Eg__RunNetworkTransaction_007C63_0(IOperationResult operationResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E0D token=0x6017E0D RVA=0x18403C0");
    }
}
