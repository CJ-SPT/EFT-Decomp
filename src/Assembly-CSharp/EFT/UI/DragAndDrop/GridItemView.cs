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
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using TMPro;
using UI.DragAndDrop.ItemViews;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EEC")]
public class GridItemView
    : ItemView,
        IAddHandler,
        IItemRelatedView,
        IRemoveHandler,
        IMagazineChangedHandler,
        ILoadMagazineHandler,
        IUnloadMagazineHandler,
        IInventoryMagazineCheckHandler,
        IRefreshHandler,
        IDrainHandler,
        IBindHandler,
        IUnbindHandler
{
    [Token(Token = "0x2003EED")]
    protected enum EItemValueFormat
    {
        [Token(Token = "0x40145D8")]
        OneValue,

        [Token(Token = "0x40145D9")]
        TwoValues,

        [Token(Token = "0x40145DA")]
        Other,
    }

    [Serializable]
    [Token(Token = "0x2003EEE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40145DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40145DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<BuffComponent, int> _003C_003E9__74_0;

        [Token(Token = "0x40145DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Slot, Item> _003C_003E9__104_0;

        [Token(Token = "0x6017FB8")]
        [Address(RVA = "0x1867E60", Offset = "0x1866860", VA = "0x181867E60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB8 token=0x6017FB8 RVA=0x1867E60");
        }

        [Token(Token = "0x6017FB9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB9 token=0x6017FB9 RVA=0x6C2000");
        }

        [Token(Token = "0x6017FBA")]
        [Address(RVA = "0x1867F00", Offset = "0x1866900", VA = "0x181867F00")]
        internal int _003CTryGetBuff_003Eb__74_0(BuffComponent subBuff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FBA token=0x6017FBA RVA=0x1867F00");
        }

        [Token(Token = "0x6017FBB")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CUpdateInfo_003Eb__104_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FBB token=0x6017FBB RVA=0x7BF060");
        }
    }

    [Token(Token = "0x2003EEF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass120_0
    {
        [Token(Token = "0x40145DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RectTransform customObject;

        [Token(Token = "0x6017FBC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass120_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FBC token=0x6017FBC RVA=0x6C2000");
        }

        [Token(Token = "0x6017FBD")]
        [Address(RVA = "0x1867F30", Offset = "0x1866930", VA = "0x181867F30")]
        internal void _003CAddCustomObjectToInfoPanel_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FBD token=0x6017FBD RVA=0x1867F30");
        }
    }

    [Token(Token = "0x2003EF0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x40145DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GridItemView _003C_003E4__this;

        [Token(Token = "0x40145E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Weapon weapon;

        [Token(Token = "0x40145E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SelectableItemContext selectableContext;

        [Token(Token = "0x40145E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public FilterPanel filterPanel;

        [Token(Token = "0x6017FBE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FBE token=0x6017FBE RVA=0x6C2000");
        }

        [Token(Token = "0x6017FBF")]
        [Address(RVA = "0x1867FE0", Offset = "0x18669E0", VA = "0x181867FE0")]
        internal void _003CNewGridItemView_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FBF token=0x6017FBF RVA=0x1867FE0");
        }

        [Token(Token = "0x6017FC0")]
        [Address(RVA = "0x1868110", Offset = "0x1866B10", VA = "0x181868110")]
        internal void _003CNewGridItemView_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC0 token=0x6017FC0 RVA=0x1868110");
        }

        [Token(Token = "0x6017FC1")]
        [Address(RVA = "0x18681C0", Offset = "0x1866BC0", VA = "0x1818681C0")]
        internal void _003CNewGridItemView_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC1 token=0x6017FC1 RVA=0x18681C0");
        }

        [Token(Token = "0x6017FC2")]
        [Address(RVA = "0x1868270", Offset = "0x1866C70", VA = "0x181868270")]
        internal void _003CNewGridItemView_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC2 token=0x6017FC2 RVA=0x1868270");
        }

        [Token(Token = "0x6017FC3")]
        [Address(RVA = "0x18682D0", Offset = "0x1866CD0", VA = "0x1818682D0")]
        internal void _003CNewGridItemView_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC3 token=0x6017FC3 RVA=0x18682D0");
        }

        [Token(Token = "0x6017FC4")]
        [Address(RVA = "0x1868340", Offset = "0x1866D40", VA = "0x181868340")]
        internal void _003CNewGridItemView_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC4 token=0x6017FC4 RVA=0x1868340");
        }

        [Token(Token = "0x6017FC5")]
        [Address(RVA = "0x18683F0", Offset = "0x1866DF0", VA = "0x1818683F0")]
        internal void _003CNewGridItemView_003Eb__7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC5 token=0x6017FC5 RVA=0x18683F0");
        }

        [Token(Token = "0x6017FC6")]
        [Address(RVA = "0x1868490", Offset = "0x1866E90", VA = "0x181868490")]
        internal void _003CNewGridItemView_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC6 token=0x6017FC6 RVA=0x1868490");
        }
    }

    [Token(Token = "0x2003EF1")]
    [CompilerGenerated]
    private sealed class _003CGetActiveBuffs_003Ed__75
        : IEnumerable<BuffComponent>,
            IEnumerable,
            IEnumerator<BuffComponent>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40145E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40145E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private BuffComponent _003C_003E2__current;

        [Token(Token = "0x40145E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40145E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GridItemView _003C_003E4__this;

        [Token(Token = "0x40145E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEnumerator<BuffComponent> _003C_003E7__wrap1;

        [Token(Token = "0x17003C52")]
        private BuffComponent System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EBuffComponent_003E_002ECurrent
        {
            [Token(Token = "0x6017FCB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FCB token=0x6017FCB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003C53")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6017FCD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FCD token=0x6017FCD RVA=0x765DD0"); }
        }

        [Token(Token = "0x6017FC7")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetActiveBuffs_003Ed__75(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC7 token=0x6017FC7 RVA=0x76B320");
        }

        [Token(Token = "0x6017FC8")]
        [Address(RVA = "0x18685D0", Offset = "0x1866FD0", VA = "0x1818685D0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC8 token=0x6017FC8 RVA=0x18685D0");
        }

        [Token(Token = "0x6017FC9")]
        [Address(RVA = "0x18686A0", Offset = "0x18670A0", VA = "0x1818686A0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FC9 token=0x6017FC9 RVA=0x18686A0");
        }

        [Token(Token = "0x6017FCA")]
        [Address(RVA = "0x1868A80", Offset = "0x1867480", VA = "0x181868A80")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FCA token=0x6017FCA RVA=0x1868A80");
        }

        [Token(Token = "0x6017FCC")]
        [Address(RVA = "0x1868AE0", Offset = "0x18674E0", VA = "0x181868AE0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FCC token=0x6017FCC RVA=0x1868AE0");
        }

        [Token(Token = "0x6017FCE")]
        [Address(RVA = "0x1868B20", Offset = "0x1867520", VA = "0x181868B20", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<BuffComponent> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EBuffComponent_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FCE token=0x6017FCE RVA=0x1868B20");
        }

        [Token(Token = "0x6017FCF")]
        [Address(RVA = "0x1868B20", Offset = "0x1867520", VA = "0x181868B20", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FCF token=0x6017FCF RVA=0x1868B20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EF2")]
    [CompilerGenerated]
    private struct _003CResizeTag_003Ed__79 : IAsyncStateMachine
    {
        [Token(Token = "0x40145E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40145E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40145EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GridItemView _003C_003E4__this;

        [Token(Token = "0x40145EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017FD0")]
        [Address(RVA = "0x1868BF0", Offset = "0x18675F0", VA = "0x181868BF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FD0 token=0x6017FD0 RVA=0x1868BF0");
        }

        [Token(Token = "0x6017FD1")]
        [Address(RVA = "0x1869000", Offset = "0x1867A00", VA = "0x181869000", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FD1 token=0x6017FD1 RVA=0x1869000");
        }
    }

    [Token(Token = "0x40145BA")]
    private const float MIN_ALLOWED_TAG_SIZE = 40f;

    [Token(Token = "0x40145BB")]
    private const float TAG_TEXT_SIDE_MARGIN = 12f;

    [Token(Token = "0x40145BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static Color ACCEPT_COLOR;

    [Token(Token = "0x40145BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static Color MERGE_COLOR;

    [Token(Token = "0x40145BE")]
    protected const int OVERLAP_LENGTH = 6;

    [Token(Token = "0x40145BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    [SerializeField]
    private Image _unsearchedBackground;

    [Token(Token = "0x40145C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    [SerializeField]
    private Image _secureIcon;

    [Token(Token = "0x40145C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    [SerializeField]
    private Image _lockedIcon;

    [Token(Token = "0x40145C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    [SerializeField]
    private Image _togglableIcon;

    [Token(Token = "0x40145C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    [SerializeField]
    private Image _tagColor;

    [Token(Token = "0x40145C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    [SerializeField]
    private Image _missingLayout;

    [Token(Token = "0x40145C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    [SerializeField]
    protected TextMeshProUGUI Caption;

    [Token(Token = "0x40145C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    [SerializeField]
    private TextMeshProUGUI TagName;

    [Token(Token = "0x40145C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    [SerializeField]
    private BindPanel _bindPanel;

    [Token(Token = "0x40145C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    [SerializeField]
    private RectTransform _infoPanel;

    [Token(Token = "0x40145C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    [SerializeField]
    private GameObject _resizeRectPanelTemplate;

    [Token(Token = "0x40145CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    [SerializeField]
    private WishlistGridView _wishlistView;

    [Token(Token = "0x40145CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    [SerializeField]
    private GameObject _pinBackground;

    [Token(Token = "0x40145CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    [SerializeField]
    private GameObject _lockIcon;

    [Token(Token = "0x40145CD")]
    public const float TOOLTIP_DELAY = 0.6f;

    [Token(Token = "0x40145CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    private RectTransform _resizeRectPanel;

    [Token(Token = "0x40145CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    private FilterPanel _filterPanel;

    [Token(Token = "0x40145D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x40145D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    private bool _hasResizeConflict;

    [Token(Token = "0x40145D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C1")]
    private bool _inRaid;

    [Token(Token = "0x40145D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C2")]
    private bool _isValueProxyActive;

    [Token(Token = "0x40145D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    private SelectableItemContext _selectableContext;

    [Token(Token = "0x40145D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    private WishlistManager _wishlistManager;

    [Token(Token = "0x40145D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    private string _currentItemValue;

    [Token(Token = "0x17003C47")]
    protected ItemViewStats ItemViewStats
    {
        [Token(Token = "0x6017F65")]
        [Address(RVA = "0x185EC10", Offset = "0x185D610", VA = "0x18185EC10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F65 token=0x6017F65 RVA=0x185EC10"); }
    }

    [Token(Token = "0x17003C48")]
    private TextMeshProUGUI ItemInscription
    {
        [Token(Token = "0x6017F66")]
        [Address(RVA = "0x185EC30", Offset = "0x185D630", VA = "0x18185EC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F66 token=0x6017F66 RVA=0x185EC30"); }
    }

    [Token(Token = "0x17003C49")]
    protected TextMeshProUGUI ItemValue
    {
        [Token(Token = "0x6017F67")]
        [Address(RVA = "0x185EC50", Offset = "0x185D650", VA = "0x18185EC50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F67 token=0x6017F67 RVA=0x185EC50"); }
    }

    [Token(Token = "0x17003C4A")]
    private PointerEventsProxy ValuePointerEventsProxy
    {
        [Token(Token = "0x6017F68")]
        [Address(RVA = "0x185EC70", Offset = "0x185D670", VA = "0x18185EC70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F68 token=0x6017F68 RVA=0x185EC70"); }
    }

    [Token(Token = "0x17003C4B")]
    protected virtual string ValueFormat
    {
        [Token(Token = "0x6017F69")]
        [Address(RVA = "0x185EC90", Offset = "0x185D690", VA = "0x18185EC90", Slot = "59")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F69 token=0x6017F69 RVA=0x185EC90"); }
    }

    [Token(Token = "0x17003C4C")]
    private InsuredItem InsuredItem
    {
        [Token(Token = "0x6017F6A")]
        [Address(RVA = "0x185ECD0", Offset = "0x185D6D0", VA = "0x18185ECD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F6A token=0x6017F6A RVA=0x185ECD0"); }
    }

    [Token(Token = "0x17003C4D")]
    protected Image SecureIcon
    {
        [Token(Token = "0x6017F6B")]
        [Address(RVA = "0x80A230", Offset = "0x808C30", VA = "0x18080A230")]
        get
        {
            // Reimplemented token=0x06017F6B nativeRVA=0x80A230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._secureIcon;
        }
    }

    [Token(Token = "0x17003C4E")]
    protected Image LockedIcon
    {
        [Token(Token = "0x6017F6C")]
        [Address(RVA = "0x80A2A0", Offset = "0x808CA0", VA = "0x18080A2A0")]
        get
        {
            // Reimplemented token=0x06017F6C nativeRVA=0x80A2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lockedIcon;
        }
    }

    [Token(Token = "0x17003C4F")]
    protected Image TogglableIcon
    {
        [Token(Token = "0x6017F6D")]
        [Address(RVA = "0x80A310", Offset = "0x808D10", VA = "0x18080A310")]
        get
        {
            // Reimplemented token=0x06017F6D nativeRVA=0x80A310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._togglableIcon;
        }
    }

    [Token(Token = "0x17003C50")]
    protected override bool IsInteractable
    {
        [Token(Token = "0x6017F6E")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "22")]
        get
        {
            // Reimplemented token=0x06017F6E nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003C51")]
    protected string CurrentItemValue
    {
        [Token(Token = "0x6017F6F")]
        [Address(RVA = "0x80AA80", Offset = "0x809480", VA = "0x18080AA80")]
        get
        {
            // Reimplemented token=0x06017F6F nativeRVA=0x80AA80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentItemValue;
        }
        [Token(Token = "0x6017F70")]
        [Address(RVA = "0x185ECE0", Offset = "0x185D6E0", VA = "0x18185ECE0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F70 token=0x6017F70 RVA=0x185ECE0"); }
    }

    [Token(Token = "0x6017F71")]
    [Address(RVA = "0x185ED70", Offset = "0x185D770", VA = "0x18185ED70", Slot = "30")]
    protected override void OnBeingExaminedChanged(bool isBeingExamined)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F71 token=0x6017F71 RVA=0x185ED70");
    }

    [Token(Token = "0x6017F72")]
    [Address(RVA = "0x185EE10", Offset = "0x185D810", VA = "0x18185EE10")]
    public static GridItemView Create(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        [CanBeNull] FilterPanel filterPanel,
        [CanBeNull] IContainerView container,
        [CanBeNull] ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        WishlistManager wishlistManager
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F72 token=0x6017F72 RVA=0x185EE10");
    }

    [Token(Token = "0x6017F73")]
    [Address(RVA = "0x185EF50", Offset = "0x185D950", VA = "0x18185EF50")]
    protected GridItemView NewGridItemView(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        [CanBeNull] FilterPanel filterPanel,
        [CanBeNull] IContainerView container,
        [CanBeNull] ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        [Optional] [CanBeNull] WishlistManager wishlistManger
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F73 token=0x6017F73 RVA=0x185EF50");
    }

    [Token(Token = "0x6017F74")]
    [Address(RVA = "0x18602D0", Offset = "0x185ECD0", VA = "0x1818602D0", Slot = "6")]
    public override void Init(ResourceTypeInfo resourceType, bool isStub = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F74 token=0x6017F74 RVA=0x18602D0");
    }

    [Token(Token = "0x6017F75")]
    [Address(RVA = "0x18603D0", Offset = "0x185EDD0", VA = "0x1818603D0")]
    private void UpdateValueText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F75 token=0x6017F75 RVA=0x18603D0");
    }

    [Token(Token = "0x6017F76")]
    [Address(RVA = "0x1860490", Offset = "0x185EE90", VA = "0x181860490")]
    protected void SetValueVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F76 token=0x6017F76 RVA=0x1860490");
    }

    [Token(Token = "0x6017F77")]
    [Address(RVA = "0x18604E0", Offset = "0x185EEE0", VA = "0x1818604E0", Slot = "60")]
    protected virtual void SetInscription(string inscription)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F77 token=0x6017F77 RVA=0x18604E0");
    }

    [Token(Token = "0x6017F78")]
    [Address(RVA = "0x1860520", Offset = "0x185EF20", VA = "0x181860520", Slot = "61")]
    protected virtual void SetInscriptionVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F78 token=0x6017F78 RVA=0x1860520");
    }

    [Token(Token = "0x6017F79")]
    [Address(RVA = "0x1860570", Offset = "0x185EF70", VA = "0x181860570", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F79 token=0x6017F79 RVA=0x1860570");
    }

    [Token(Token = "0x6017F7A")]
    [Address(RVA = "0x1860650", Offset = "0x185F050", VA = "0x181860650", Slot = "62")]
    protected virtual void ChangeSelectedStatus(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F7A token=0x6017F7A RVA=0x1860650");
    }

    [Token(Token = "0x6017F7B")]
    [Address(RVA = "0x1860760", Offset = "0x185F160", VA = "0x181860760")]
    private void FilterChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F7B token=0x6017F7B RVA=0x1860760");
    }

    [Token(Token = "0x6017F7C")]
    [Address(RVA = "0x18607E0", Offset = "0x185F1E0", VA = "0x1818607E0")]
    private void InventoryErrorHandler(InventoryError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F7C token=0x6017F7C RVA=0x18607E0");
    }

    [Token(Token = "0x6017F7D")]
    [Address(RVA = "0x1860C50", Offset = "0x185F650", VA = "0x181860C50")]
    private void ShowAcceptHighlight(DragItemContext dragItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F7D token=0x6017F7D RVA=0x1860C50");
    }

    [Token(Token = "0x6017F7E")]
    [Address(RVA = "0x1860EC0", Offset = "0x185F8C0", VA = "0x181860EC0")]
    private void HideAcceptHighlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F7E token=0x6017F7E RVA=0x1860EC0");
    }

    [Token(Token = "0x6017F7F")]
    [Address(RVA = "0x1860F70", Offset = "0x185F970", VA = "0x181860F70", Slot = "27")]
    protected override void CheckAcceptHandler(DragItemContext dragItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F7F token=0x6017F7F RVA=0x1860F70");
    }

    [Token(Token = "0x6017F80")]
    [Address(RVA = "0x18610C0", Offset = "0x185FAC0", VA = "0x1818610C0")]
    private void DraggedHandler(bool dragged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F80 token=0x6017F80 RVA=0x18610C0");
    }

    [Token(Token = "0x6017F81")]
    [Address(RVA = "0x1861100", Offset = "0x185FB00", VA = "0x181861100")]
    private void OnHoverEnd(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F81 token=0x6017F81 RVA=0x1861100");
    }

    [Token(Token = "0x6017F82")]
    [Address(RVA = "0x1861160", Offset = "0x185FB60", VA = "0x181861160")]
    private void OnHoverStart(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F82 token=0x6017F82 RVA=0x1861160");
    }

    [Token(Token = "0x6017F83")]
    [Address(RVA = "0x1861480", Offset = "0x185FE80", VA = "0x181861480")]
    protected void ChangeInsuredStatus(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F83 token=0x6017F83 RVA=0x1861480");
    }

    [Token(Token = "0x6017F84")]
    [Address(RVA = "0x1861530", Offset = "0x185FF30", VA = "0x181861530")]
    private void EnableInsuranceIcons(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F84 token=0x6017F84 RVA=0x1861530");
    }

    [Token(Token = "0x6017F85")]
    [Address(RVA = "0x18616F0", Offset = "0x18600F0", VA = "0x1818616F0")]
    protected void ChangeRepairBuffStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F85 token=0x6017F85 RVA=0x18616F0");
    }

    [Token(Token = "0x6017F86")]
    [Address(RVA = "0x1861940", Offset = "0x1860340", VA = "0x181861940")]
    private bool TryGetBuff(out BuffComponent buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F86 token=0x6017F86 RVA=0x1861940");
    }

    [Token(Token = "0x6017F87")]
    [Address(RVA = "0x1861C20", Offset = "0x1860620", VA = "0x181861C20")]
    [IteratorStateMachine(typeof(_003CGetActiveBuffs_003Ed__75))]
    private IEnumerable<BuffComponent> GetActiveBuffs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F87 token=0x6017F87 RVA=0x1861C20");
    }

    [Token(Token = "0x6017F88")]
    [Address(RVA = "0x1861CD0", Offset = "0x18606D0", VA = "0x181861CD0", Slot = "55")]
    private void EFT_002EIRefreshHandler_002EOnRefreshItem(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F88 token=0x6017F88 RVA=0x1861CD0");
    }

    [Token(Token = "0x6017F89")]
    [Address(RVA = "0x1861CF0", Offset = "0x18606F0", VA = "0x181861CF0", Slot = "63")]
    protected virtual void OnRefreshItem(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F89 token=0x6017F89 RVA=0x1861CF0");
    }

    [Token(Token = "0x6017F8A")]
    [Address(RVA = "0x1861EA0", Offset = "0x18608A0", VA = "0x181861EA0")]
    private void UpdateTag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F8A token=0x6017F8A RVA=0x1861EA0");
    }

    [Token(Token = "0x6017F8B")]
    [Address(RVA = "0x1862380", Offset = "0x1860D80", VA = "0x181862380")]
    [AsyncStateMachine(typeof(_003CResizeTag_003Ed__79))]
    private Task ResizeTag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F8B token=0x6017F8B RVA=0x1862380");
    }

    [Token(Token = "0x6017F8C")]
    [Address(RVA = "0x1862530", Offset = "0x1860F30", VA = "0x181862530", Slot = "49")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F8C token=0x6017F8C RVA=0x1862530");
    }

    [Token(Token = "0x6017F8D")]
    [Address(RVA = "0x1862550", Offset = "0x1860F50", VA = "0x181862550", Slot = "64")]
    protected virtual void OnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F8D token=0x6017F8D RVA=0x1862550");
    }

    [Token(Token = "0x6017F8E")]
    [Address(RVA = "0x1862610", Offset = "0x1861010", VA = "0x181862610", Slot = "50")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F8E token=0x6017F8E RVA=0x1862610");
    }

    [Token(Token = "0x6017F8F")]
    [Address(RVA = "0x1862630", Offset = "0x1861030", VA = "0x181862630", Slot = "65")]
    protected virtual void OnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F8F token=0x6017F8F RVA=0x1862630");
    }

    [Token(Token = "0x6017F90")]
    [Address(RVA = "0x18626A0", Offset = "0x18610A0", VA = "0x1818626A0", Slot = "51")]
    private void EFT_002EIMagazineChangedHandler_002EOnMagazineChange(Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F90 token=0x6017F90 RVA=0x18626A0");
    }

    [Token(Token = "0x6017F91")]
    [Address(RVA = "0x18626C0", Offset = "0x18610C0", VA = "0x1818626C0", Slot = "54")]
    private void EFT_002EIInventoryMagazineCheckHandler_002EOnInventoryMagazineCheck(Magazine magazine, float speed, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F91 token=0x6017F91 RVA=0x18626C0");
    }

    [Token(Token = "0x6017F92")]
    [Address(RVA = "0x1862790", Offset = "0x1861190", VA = "0x181862790")]
    private void CheckSlot([CanBeNull] ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F92 token=0x6017F92 RVA=0x1862790");
    }

    [Token(Token = "0x6017F93")]
    [Address(RVA = "0x1862970", Offset = "0x1861370", VA = "0x181862970", Slot = "58")]
    private void EFT_002EIUnbindHandler_002EOnUnbindItem(UnbindItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F93 token=0x6017F93 RVA=0x1862970");
    }

    [Token(Token = "0x6017F94")]
    [Address(RVA = "0x18629C0", Offset = "0x18613C0", VA = "0x1818629C0", Slot = "57")]
    private void EFT_002EIBindHandler_002EOnBindItem(BindItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F94 token=0x6017F94 RVA=0x18629C0");
    }

    [Token(Token = "0x6017F95")]
    [Address(RVA = "0x1862A50", Offset = "0x1861450", VA = "0x181862A50", Slot = "56")]
    private void EFT_002EIDrainHandler_002EOnDrain(DrainItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F95 token=0x6017F95 RVA=0x1862A50");
    }

    [Token(Token = "0x6017F96")]
    [Address(RVA = "0x1862AA0", Offset = "0x18614A0", VA = "0x181862AA0")]
    private void OnExamine(ExamineItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F96 token=0x6017F96 RVA=0x1862AA0");
    }

    [Token(Token = "0x6017F97")]
    [Address(RVA = "0x1862CE0", Offset = "0x18616E0", VA = "0x181862CE0", Slot = "52")]
    private void EFT_002EILoadMagazineHandler_002EOnLoadMagazine(LoadMagazineEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F97 token=0x6017F97 RVA=0x1862CE0");
    }

    [Token(Token = "0x6017F98")]
    [Address(RVA = "0x1862D60", Offset = "0x1861760", VA = "0x181862D60", Slot = "53")]
    private void EFT_002EIUnloadMagazineHandler_002EOnUnloadMagazine(UnloadMagazineEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F98 token=0x6017F98 RVA=0x1862D60");
    }

    [Token(Token = "0x6017F99")]
    [Address(RVA = "0x1862DD0", Offset = "0x18617D0", VA = "0x181862DD0", Slot = "66")]
    [CanBeNull]
    protected virtual string GetErrorText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F99 token=0x6017F99 RVA=0x1862DD0");
    }

    [Token(Token = "0x6017F9A")]
    [Address(RVA = "0x1863040", Offset = "0x1861A40", VA = "0x181863040")]
    private void ShowTooltipArmorPlate(ArmorPlate armorPlate, ArmorSlot armorSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F9A token=0x6017F9A RVA=0x1863040");
    }

    [Token(Token = "0x6017F9B")]
    [Address(RVA = "0x18630F0", Offset = "0x1861AF0", VA = "0x1818630F0", Slot = "36")]
    protected override Action GetQuestTooltipRestore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F9B token=0x6017F9B RVA=0x18630F0");
    }

    [Token(Token = "0x6017F9C")]
    [Address(RVA = "0x1863170", Offset = "0x1861B70", VA = "0x181863170", Slot = "67")]
    protected virtual void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F9C token=0x6017F9C RVA=0x1863170");
    }

    [Token(Token = "0x6017F9D")]
    [Address(RVA = "0x1863880", Offset = "0x1862280", VA = "0x181863880")]
    private string GetItemName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F9D token=0x6017F9D RVA=0x1863880");
    }

    [Token(Token = "0x6017F9E")]
    [Address(RVA = "0x18639E0", Offset = "0x18623E0", VA = "0x1818639E0", Slot = "68")]
    protected virtual void HideTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F9E token=0x6017F9E RVA=0x18639E0");
    }

    [Token(Token = "0x6017F9F")]
    [Address(RVA = "0x1863A80", Offset = "0x1862480", VA = "0x181863A80", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F9F token=0x6017F9F RVA=0x1863A80");
    }

    [Token(Token = "0x6017FA0")]
    [Address(RVA = "0x1863B60", Offset = "0x1862560", VA = "0x181863B60", Slot = "44")]
    public override void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA0 token=0x6017FA0 RVA=0x1863B60");
    }

    [Token(Token = "0x6017FA1")]
    [Address(RVA = "0x1863C90", Offset = "0x1862690", VA = "0x181863C90", Slot = "35")]
    protected override void UpdateStaticInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA1 token=0x6017FA1 RVA=0x1863C90");
    }

    [Token(Token = "0x6017FA2")]
    [Address(RVA = "0x1863EC0", Offset = "0x18628C0", VA = "0x181863EC0")]
    protected static string GetStackColor(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA2 token=0x6017FA2 RVA=0x1863EC0");
    }

    [Token(Token = "0x6017FA3")]
    [Address(RVA = "0x1863FB0", Offset = "0x18629B0", VA = "0x181863FB0")]
    private string ItemShortName(ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA3 token=0x6017FA3 RVA=0x1863FB0");
    }

    [Token(Token = "0x6017FA4")]
    [Address(RVA = "0x1864180", Offset = "0x1862B80", VA = "0x181864180", Slot = "37")]
    public override void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA4 token=0x6017FA4 RVA=0x1864180");
    }

    [Token(Token = "0x6017FA5")]
    [Address(RVA = "0x1865F40", Offset = "0x1864940", VA = "0x181865F40")]
    private void UpdateItemName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA5 token=0x6017FA5 RVA=0x1865F40");
    }

    [Token(Token = "0x6017FA6")]
    [Address(RVA = "0x1865FB0", Offset = "0x18649B0", VA = "0x181865FB0")]
    private string GetItemName(ItemAddress nextAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA6 token=0x6017FA6 RVA=0x1865FB0");
    }

    [Token(Token = "0x6017FA7")]
    [Address(RVA = "0x1866190", Offset = "0x1864B90", VA = "0x181866190", Slot = "69")]
    protected virtual void SetCountValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA7 token=0x6017FA7 RVA=0x1866190");
    }

    [Token(Token = "0x6017FA8")]
    [Address(RVA = "0x1866310", Offset = "0x1864D10", VA = "0x181866310")]
    private bool CanHaveMalfunctions(Item item, out Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA8 token=0x6017FA8 RVA=0x1866310");
    }

    [Token(Token = "0x6017FA9")]
    [Address(RVA = "0x18665A0", Offset = "0x1864FA0", VA = "0x1818665A0")]
    private bool IsFailedToFeedMagazine(Magazine magazine, IMalfunctionController malfunctionController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FA9 token=0x6017FA9 RVA=0x18665A0");
    }

    [Token(Token = "0x6017FAA")]
    [Address(RVA = "0x18666A0", Offset = "0x18650A0", VA = "0x1818666A0")]
    private bool IsFailedToFeedAmmo(Ammo ammo, IMalfunctionController malfunctionController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FAA token=0x6017FAA RVA=0x18666A0");
    }

    [Token(Token = "0x6017FAB")]
    [Address(RVA = "0x1866770", Offset = "0x1865170", VA = "0x181866770")]
    private bool UnusableDueToMalfunction(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FAB token=0x6017FAB RVA=0x1866770");
    }

    [Token(Token = "0x6017FAC")]
    [Address(RVA = "0x1866A30", Offset = "0x1865430", VA = "0x181866A30", Slot = "70")]
    protected virtual void SetItemValue(
        EItemValueFormat format,
        bool display,
        string color,
        object arg1,
        [Optional] [CanBeNull] object arg2,
        [Optional] [CanBeNull] string color2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FAC token=0x6017FAC RVA=0x1866A30");
    }

    [Token(Token = "0x6017FAD")]
    [Address(RVA = "0x185ECE0", Offset = "0x185D6E0", VA = "0x18185ECE0")]
    protected void UpdateItemValue(string newValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FAD token=0x6017FAD RVA=0x185ECE0");
    }

    [Token(Token = "0x6017FAE")]
    [Address(RVA = "0x1867160", Offset = "0x1865B60", VA = "0x181867160")]
    private void ValueProxyPointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FAE token=0x6017FAE RVA=0x1867160");
    }

    [Token(Token = "0x6017FAF")]
    [Address(RVA = "0x1867300", Offset = "0x1865D00", VA = "0x181867300")]
    private void ValueProxyPointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FAF token=0x6017FAF RVA=0x1867300");
    }

    [Token(Token = "0x6017FB0")]
    [Address(RVA = "0x1867380", Offset = "0x1865D80", VA = "0x181867380")]
    private bool IsValueProxyActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB0 token=0x6017FB0 RVA=0x1867380");
    }

    [Token(Token = "0x6017FB1")]
    [Address(RVA = "0x18674B0", Offset = "0x1865EB0", VA = "0x1818674B0", Slot = "32")]
    protected override void UpdateInfoVisibility(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB1 token=0x6017FB1 RVA=0x18674B0");
    }

    [Token(Token = "0x6017FB2")]
    [Address(RVA = "0x1867610", Offset = "0x1866010", VA = "0x181867610", Slot = "71")]
    protected virtual void SetItemBinding(EBoundItem? slotName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB2 token=0x6017FB2 RVA=0x1867610");
    }

    [Token(Token = "0x6017FB3")]
    [Address(RVA = "0x1867770", Offset = "0x1866170", VA = "0x181867770", Slot = "47")]
    public override void ValidateWishlistView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB3 token=0x6017FB3 RVA=0x1867770");
    }

    [Token(Token = "0x6017FB4")]
    [Address(RVA = "0x1867900", Offset = "0x1866300", VA = "0x181867900")]
    public void AddCustomObjectToInfoPanel(RectTransform customObject, Vector2 anchoredPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB4 token=0x6017FB4 RVA=0x1867900");
    }

    [Token(Token = "0x6017FB5")]
    [Address(RVA = "0x1867A50", Offset = "0x1866450", VA = "0x181867A50", Slot = "48")]
    public override void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB5 token=0x6017FB5 RVA=0x1867A50");
    }

    [Token(Token = "0x6017FB6")]
    [Address(RVA = "0x1867D40", Offset = "0x1866740", VA = "0x181867D40")]
    public GridItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB6 token=0x6017FB6 RVA=0x1867D40");
    }

    [Token(Token = "0x6017FB7")]
    [Address(RVA = "0x1867E00", Offset = "0x1866800", VA = "0x181867E00")]
    static GridItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FB7 token=0x6017FB7 RVA=0x1867E00");
    }
}
