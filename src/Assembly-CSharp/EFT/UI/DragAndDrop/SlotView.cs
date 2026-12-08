// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003ECF")]
public class SlotView
    : UIElement,
        IContainerView,
        IAddHandler,
        IItemRelatedView,
        IRemoveHandler,
        ISetInHandsHandler,
        IRemoveFromHandsHandler
{
    [Token(Token = "0x2003ED0")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x401454E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Callback _003C0_003E__InventoryOperationHandler;
    }

    [Token(Token = "0x2003ED1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass73_0
    {
        [Token(Token = "0x401454F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SplitResult _003CsplitResult_003E5__2;

        [Token(Token = "0x4014550")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TransferResult _003CtransferResult_003E5__3;

        [Token(Token = "0x4014551")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SlotView _003C_003E4__this;

        [Token(Token = "0x6017EB6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass73_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB6 token=0x6017EB6 RVA=0x6C2000");
        }

        [Token(Token = "0x6017EB7")]
        [Address(RVA = "0x1850130", Offset = "0x184EB30", VA = "0x181850130")]
        internal void _003CAcceptItem_003Eb__0(int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB7 token=0x6017EB7 RVA=0x1850130");
        }

        [Token(Token = "0x6017EB8")]
        [Address(RVA = "0x18501B0", Offset = "0x184EBB0", VA = "0x1818501B0")]
        internal void _003CAcceptItem_003Eb__2(int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB8 token=0x6017EB8 RVA=0x18501B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003ED2")]
    [CompilerGenerated]
    private struct _003CAcceptItem_003Ed__73 : IAsyncStateMachine
    {
        [Token(Token = "0x4014552")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014553")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014554")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SlotView _003C_003E4__this;

        [Token(Token = "0x4014555")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DragItemContext itemContext;

        [Token(Token = "0x4014556")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemContext targetItemContext;

        [Token(Token = "0x4014557")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private OperationResult _003CpossibleOperation_003E5__2;

        [Token(Token = "0x4014558")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6017EB9")]
        [Address(RVA = "0x18503C0", Offset = "0x184EDC0", VA = "0x1818503C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB9 token=0x6017EB9 RVA=0x18503C0");
        }

        [Token(Token = "0x6017EBA")]
        [Address(RVA = "0x18514C0", Offset = "0x184FEC0", VA = "0x1818514C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EBA token=0x6017EBA RVA=0x18514C0");
        }
    }

    [Token(Token = "0x2003ED3")]
    [CompilerGenerated]
    private sealed class _003CSetItemScale_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4014559")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401455A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401455B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SlotView _003C_003E4__this;

        [Token(Token = "0x17003C3E")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6017EBE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EBE token=0x6017EBE RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003C3F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6017EC0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC0 token=0x6017EC0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6017EBB")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSetItemScale_003Ed__57(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EBB token=0x6017EBB RVA=0x6C2010");
        }

        [Token(Token = "0x6017EBC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EBC token=0x6017EBC RVA=0x6C2000");
        }

        [Token(Token = "0x6017EBD")]
        [Address(RVA = "0x1851520", Offset = "0x184FF20", VA = "0x181851520", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EBD token=0x6017EBD RVA=0x1851520");
        }

        [Token(Token = "0x6017EBF")]
        [Address(RVA = "0x18517B0", Offset = "0x18501B0", VA = "0x1818517B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EBF token=0x6017EBF RVA=0x18517B0");
        }
    }

    [Token(Token = "0x401452B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly WaitForEndOfFrame _waitForEndOfFrame;

    [Token(Token = "0x401452C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    protected Image FullBorder;

    [Token(Token = "0x401452D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected GameObject SearchIcon;

    [Token(Token = "0x401452E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    protected Image SlotBackImage;

    [Token(Token = "0x401452F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    protected Image ActiveCamoraImage;

    [Token(Token = "0x4014530")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RectTransform _slotPlace;

    [Token(Token = "0x4014531")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _slotBackground;

    [Token(Token = "0x4014532")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _emptyBorder;

    [Token(Token = "0x4014533")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _selectedBorder;

    [Token(Token = "0x4014534")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _selectedCorner;

    [Token(Token = "0x4014535")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _headerText;

    [Token(Token = "0x4014536")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SlotViewHeader _slotHeader;

    [Token(Token = "0x4014537")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Action<DragItemContext> m_OnItemHover;

    [Token(Token = "0x4014538")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Action m_OnDragStarted;

    [Token(Token = "0x4014539")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private Action m_OnDragCancelled;

    [Token(Token = "0x401453A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly Color _invalidOperationColor;

    [Token(Token = "0x401453B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly Color _validMoveColor;

    [Token(Token = "0x401453C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static readonly Color _swapColor;

    [Token(Token = "0x401453D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private static readonly Color _splitMergeColor;

    [Token(Token = "0x401453E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    internal ItemView ItemView;

    [Token(Token = "0x401453F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private ItemContext ParentItemContext__BackingField;

    [Token(Token = "0x4014540")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    protected IItemOwner ItemOwner;

    [Token(Token = "0x4014541")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    protected ItemController ItemController;

    [Token(Token = "0x4014542")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    protected SkillManager Skills;

    [Token(Token = "0x4014543")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    protected InsuranceCompany InsuranceCompany;

    [Token(Token = "0x4014544")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    protected Sprite CachedSprite;

    [Token(Token = "0x4014545")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    protected ItemUiContext ItemUiContext;

    [Token(Token = "0x4014546")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    protected bool HighlightedGlobally;

    [Token(Token = "0x4014547")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    private Color _emptyBorderColor;

    [Token(Token = "0x4014548")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
    private Color _fullBorderColor;

    [Token(Token = "0x4014549")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
    private Color _selectedBorderColor;

    [Token(Token = "0x401454A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
    private bool _isOpen;

    [Token(Token = "0x401454B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private Action _itemContextUnbind;

    [Token(Token = "0x401454C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private WindowContext _equipWindowContext;

    [Token(Token = "0x401454D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Slot Slot__BackingField;

    [Token(Token = "0x17003C3C")]
    protected ItemContext ParentItemContext
    {
        [Token(Token = "0x6017E8D")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017E8D nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParentItemContext__BackingField;
        }
        [Token(Token = "0x6017E8E")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E8E token=0x6017E8E RVA=0x722ED0"); }
    }

    [Token(Token = "0x17003C3D")]
    public Slot Slot
    {
        [Token(Token = "0x6017E8F")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017E8F nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Slot__BackingField;
        }
        [Token(Token = "0x6017E90")]
        [Address(RVA = "0x809780", Offset = "0x808180", VA = "0x180809780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E90 token=0x6017E90 RVA=0x809780"); }
    }

    [Token(Token = "0x140004DC")]
    public event Action<DragItemContext> OnItemHover
    {
        [Token(Token = "0x6017E87")]
        [Address(RVA = "0x184AB30", Offset = "0x1849530", VA = "0x18184AB30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E87 token=0x6017E87 RVA=0x184AB30"); }
        [Token(Token = "0x6017E88")]
        [Address(RVA = "0x184AC50", Offset = "0x1849650", VA = "0x18184AC50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E88 token=0x6017E88 RVA=0x184AC50"); }
    }

    [Token(Token = "0x140004DD")]
    public event Action OnDragStarted
    {
        [Token(Token = "0x6017E89")]
        [Address(RVA = "0x184AD70", Offset = "0x1849770", VA = "0x18184AD70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E89 token=0x6017E89 RVA=0x184AD70"); }
        [Token(Token = "0x6017E8A")]
        [Address(RVA = "0x184AE70", Offset = "0x1849870", VA = "0x18184AE70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E8A token=0x6017E8A RVA=0x184AE70"); }
    }

    [Token(Token = "0x140004DE")]
    public event Action OnDragCancelled
    {
        [Token(Token = "0x6017E8B")]
        [Address(RVA = "0x184AF70", Offset = "0x1849970", VA = "0x18184AF70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E8B token=0x6017E8B RVA=0x184AF70"); }
        [Token(Token = "0x6017E8C")]
        [Address(RVA = "0x184B070", Offset = "0x1849A70", VA = "0x18184B070")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E8C token=0x6017E8C RVA=0x184B070"); }
    }

    [Token(Token = "0x6017E91")]
    [Address(RVA = "0x184B170", Offset = "0x1849B70", VA = "0x18184B170")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E91 token=0x6017E91 RVA=0x184B170");
    }

    [Token(Token = "0x6017E92")]
    [Address(RVA = "0x184B400", Offset = "0x1849E00", VA = "0x18184B400", Slot = "30")]
    public virtual void Show(
        Slot slot,
        ItemContext parentItemContext,
        ItemController itemController,
        ItemUiContext itemUiContext,
        SkillManager skills,
        InsuranceCompany insurance,
        bool canClickOnHeader = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E92 token=0x6017E92 RVA=0x184B400");
    }

    [Token(Token = "0x6017E93")]
    [Address(RVA = "0x184C3D0", Offset = "0x184ADD0", VA = "0x18184C3D0")]
    private void HeaderClickHandler(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E93 token=0x6017E93 RVA=0x184C3D0");
    }

    [Token(Token = "0x6017E94")]
    [Address(RVA = "0x184C7B0", Offset = "0x184B1B0", VA = "0x18184C7B0", Slot = "31")]
    protected virtual ItemView CreateItemViewKernel(Item item, IItemOwner itemOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E94 token=0x6017E94 RVA=0x184C7B0");
    }

    [Token(Token = "0x6017E95")]
    [Address(RVA = "0x184C800", Offset = "0x184B200", VA = "0x18184C800")]
    protected void SetSlotBackImage([CanBeNull] Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E95 token=0x6017E95 RVA=0x184C800");
    }

    [Token(Token = "0x6017E96")]
    [Address(RVA = "0x184C8B0", Offset = "0x184B2B0", VA = "0x18184C8B0", Slot = "26")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E96 token=0x6017E96 RVA=0x184C8B0");
    }

    [Token(Token = "0x6017E97")]
    [Address(RVA = "0x184C960", Offset = "0x184B360", VA = "0x18184C960", Slot = "27")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E97 token=0x6017E97 RVA=0x184C960");
    }

    [Token(Token = "0x6017E98")]
    [Address(RVA = "0x184CA10", Offset = "0x184B410", VA = "0x18184CA10", Slot = "32")]
    protected virtual void SetupItemView(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E98 token=0x6017E98 RVA=0x184CA10");
    }

    [Token(Token = "0x6017E99")]
    [Address(RVA = "0x184CCE0", Offset = "0x184B6E0", VA = "0x18184CCE0")]
    private void CheckAcceptHandler(DragItemContext dragItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E99 token=0x6017E99 RVA=0x184CCE0");
    }

    [Token(Token = "0x6017E9A")]
    [Address(RVA = "0x184CD70", Offset = "0x184B770", VA = "0x18184CD70")]
    private void InventoryErrorHandler(InventoryError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E9A token=0x6017E9A RVA=0x184CD70");
    }

    [Token(Token = "0x6017E9B")]
    [Address(RVA = "0x184CFB0", Offset = "0x184B9B0", VA = "0x18184CFB0")]
    [IteratorStateMachine(typeof(_003CSetItemScale_003Ed__57))]
    private IEnumerator SetItemScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E9B token=0x6017E9B RVA=0x184CFB0");
    }

    [Token(Token = "0x6017E9C")]
    [Address(RVA = "0x184D050", Offset = "0x184BA50", VA = "0x18184D050")]
    private void CreateItemView(Item item, [Optional] IItemOwner itemOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E9C token=0x6017E9C RVA=0x184D050");
    }

    [Token(Token = "0x6017E9D")]
    [Address(RVA = "0x184D710", Offset = "0x184C110", VA = "0x18184D710", Slot = "33")]
    protected virtual void OnAddToSlot(Item item, AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E9D token=0x6017E9D RVA=0x184D710");
    }

    [Token(Token = "0x6017E9E")]
    [Address(RVA = "0x184D7F0", Offset = "0x184C1F0", VA = "0x18184D7F0")]
    private void RemoveItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E9E token=0x6017E9E RVA=0x184D7F0");
    }

    [Token(Token = "0x6017E9F")]
    [Address(RVA = "0x184D960", Offset = "0x184C360", VA = "0x18184D960", Slot = "34")]
    protected virtual void OnRemoveFromSlot(Item item, RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E9F token=0x6017E9F RVA=0x184D960");
    }

    [Token(Token = "0x6017EA0")]
    [Address(RVA = "0x184DAF0", Offset = "0x184C4F0", VA = "0x18184DAF0", Slot = "28")]
    private void EFT_002EISetInHandsHandler_002EOnSetInHands(SetInHandsEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA0 token=0x6017EA0 RVA=0x184DAF0");
    }

    [Token(Token = "0x6017EA1")]
    [Address(RVA = "0x184DB60", Offset = "0x184C560", VA = "0x18184DB60", Slot = "29")]
    private void EFT_002EIRemoveFromHandsHandler_002EOnRemoveFromHands(RemoveFromHandsEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA1 token=0x6017EA1 RVA=0x184DB60");
    }

    [Token(Token = "0x6017EA2")]
    [Address(RVA = "0x184DBD0", Offset = "0x184C5D0", VA = "0x18184DBD0")]
    protected void ScaleItem(Vector2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA2 token=0x6017EA2 RVA=0x184DBD0");
    }

    [Token(Token = "0x6017EA3")]
    [Address(RVA = "0x184DD10", Offset = "0x184C710", VA = "0x18184DD10")]
    protected void SetSlotGraphics(bool fullSlot, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA3 token=0x6017EA3 RVA=0x184DD10");
    }

    [Token(Token = "0x6017EA4")]
    [Address(RVA = "0x184E220", Offset = "0x184CC20", VA = "0x18184E220", Slot = "23")]
    public bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA4 token=0x6017EA4 RVA=0x184E220");
    }

    [Token(Token = "0x6017EA5")]
    [Address(RVA = "0x184E370", Offset = "0x184CD70", VA = "0x18184E370", Slot = "19")]
    public void HighlightItemViewPosition(DragItemContext itemContext, ItemContext targetItemContext, bool preview)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA5 token=0x6017EA5 RVA=0x184E370");
    }

    [Token(Token = "0x6017EA6")]
    [Address(RVA = "0x184EE30", Offset = "0x184D830", VA = "0x18184EE30")]
    private static Color GetHighlightColor(OperationResult possibleAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA6 token=0x6017EA6 RVA=0x184EE30");
    }

    [Token(Token = "0x6017EA7")]
    [Address(RVA = "0x184F060", Offset = "0x184DA60", VA = "0x18184F060")]
    private void DisableHighlightSilent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA7 token=0x6017EA7 RVA=0x184F060");
    }

    [Token(Token = "0x6017EA8")]
    [Address(RVA = "0x184F440", Offset = "0x184DE40", VA = "0x18184F440", Slot = "20")]
    public void DisableHighlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA8 token=0x6017EA8 RVA=0x184F440");
    }

    [Token(Token = "0x6017EA9")]
    [Address(RVA = "0x184F480", Offset = "0x184DE80", VA = "0x18184F480", Slot = "35")]
    public virtual void DragStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EA9 token=0x6017EA9 RVA=0x184F480");
    }

    [Token(Token = "0x6017EAA")]
    [Address(RVA = "0x184F4A0", Offset = "0x184DEA0", VA = "0x18184F4A0", Slot = "36")]
    public virtual void DragCancelled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EAA token=0x6017EAA RVA=0x184F4A0");
    }

    [Token(Token = "0x6017EAB")]
    [Address(RVA = "0x184F4C0", Offset = "0x184DEC0", VA = "0x18184F4C0", Slot = "37")]
    [AsyncStateMachine(typeof(_003CAcceptItem_003Ed__73))]
    public virtual Task AcceptItem(DragItemContext itemContext, ItemContext targetItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EAB token=0x6017EAB RVA=0x184F4C0");
    }

    [Token(Token = "0x6017EAC")]
    [Address(RVA = "0x184F740", Offset = "0x184E140", VA = "0x18184F740", Slot = "24")]
    public bool CanDrag(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EAC token=0x6017EAC RVA=0x184F740");
    }

    [Token(Token = "0x6017EAD")]
    [Address(RVA = "0x184F800", Offset = "0x184E200", VA = "0x18184F800", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EAD token=0x6017EAD RVA=0x184F800");
    }

    [Token(Token = "0x6017EAE")]
    [Address(RVA = "0x184FC40", Offset = "0x184E640", VA = "0x18184FC40")]
    private static void InventoryOperationHandler(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EAE token=0x6017EAE RVA=0x184FC40");
    }

    [Token(Token = "0x6017EAF")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SlotView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EAF token=0x6017EAF RVA=0xBD6320");
    }

    [Token(Token = "0x6017EB0")]
    [Address(RVA = "0x184FD40", Offset = "0x184E740", VA = "0x18184FD40")]
    static SlotView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB0 token=0x6017EB0 RVA=0x184FD40");
    }

    [Token(Token = "0x6017EB1")]
    [Address(RVA = "0x184FE50", Offset = "0x184E850", VA = "0x18184FE50")]
    [CompilerGenerated]
    private void _003CShow_003Eb__48_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB1 token=0x6017EB1 RVA=0x184FE50");
    }

    [Token(Token = "0x6017EB2")]
    [Address(RVA = "0x184FF50", Offset = "0x184E950", VA = "0x18184FF50")]
    [CompilerGenerated]
    private void _003CShow_003Eb__48_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB2 token=0x6017EB2 RVA=0x184FF50");
    }

    [Token(Token = "0x6017EB3")]
    [Address(RVA = "0x184FFF0", Offset = "0x184E9F0", VA = "0x18184FFF0")]
    [CompilerGenerated]
    private void _003CHeaderClickHandler_003Eg__OnWindowClose_007C49_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB3 token=0x6017EB3 RVA=0x184FFF0");
    }

    [Token(Token = "0x6017EB4")]
    [Address(RVA = "0x18500E0", Offset = "0x184EAE0", VA = "0x1818500E0")]
    [CompilerGenerated]
    private void _003CAcceptItem_003Eb__73_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB4 token=0x6017EB4 RVA=0x18500E0");
    }

    [Token(Token = "0x6017EB5")]
    [Address(RVA = "0x18500E0", Offset = "0x184EAE0", VA = "0x1818500E0")]
    [CompilerGenerated]
    private void _003CAcceptItem_003Eb__73_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EB5 token=0x6017EB5 RVA=0x18500E0");
    }
}
