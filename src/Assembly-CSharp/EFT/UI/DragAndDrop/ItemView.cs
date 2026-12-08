// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EF4")]
public abstract class ItemView
    : AssetPoolObject,
        IDragHandler,
        IEventSystemHandler,
        IBeginDragHandler,
        IEndDragHandler,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerClickHandler,
        IPointerDownHandler,
        IUIView,
        IDisposable
{
    [Serializable]
    [Token(Token = "0x2003EF5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014625")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014626")]
        [FieldOffset(Offset = "0x8")]
        public static Func<bool, bool, bool> _003C_003E9__126_1;

        [Token(Token = "0x4014627")]
        [FieldOffset(Offset = "0x10")]
        public static Func<bool, bool, bool, bool, bool> _003C_003E9__126_2;

        [Token(Token = "0x4014628")]
        [FieldOffset(Offset = "0x18")]
        public static Func<bool, bool, bool, bool, bool, bool, bool, bool> _003C_003E9__133_0;

        [Token(Token = "0x6018036")]
        [Address(RVA = "0x1871650", Offset = "0x1870050", VA = "0x181871650")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018036 token=0x6018036 RVA=0x1871650");
        }

        [Token(Token = "0x6018037")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018037 token=0x6018037 RVA=0x6C2000");
        }

        [Token(Token = "0x6018038")]
        [Address(RVA = "0x18716F0", Offset = "0x18700F0", VA = "0x1818716F0")]
        internal bool _003CNewItemView_003Eb__126_1(bool dragged, bool removed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018038 token=0x6018038 RVA=0x18716F0");
        }

        [Token(Token = "0x6018039")]
        [Address(RVA = "0x1871700", Offset = "0x1870100", VA = "0x181871700")]
        internal bool _003CNewItemView_003Eb__126_2(bool added, bool removed, bool examined, bool loaded)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018039 token=0x6018039 RVA=0x1871700");
        }

        [Token(Token = "0x601803A")]
        [Address(RVA = "0x1871710", Offset = "0x1870110", VA = "0x181871710")]
        internal bool _003CInitInteractiveBinding_003Eb__133_0(
            bool filtered,
            bool dragged,
            bool added,
            bool drained,
            bool removed,
            bool searched,
            bool loadAmmo
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601803A token=0x601803A RVA=0x1871710");
        }
    }

    [Token(Token = "0x2003EF6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass117_0
    {
        [Token(Token = "0x4014629")]
        [FieldOffset(Offset = "0x10")]
        public float minAlpha;

        [Token(Token = "0x401462A")]
        [FieldOffset(Offset = "0x14")]
        public float maxAlpha;

        [Token(Token = "0x601803B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass117_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601803B token=0x601803B RVA=0x6C2000");
        }

        [Token(Token = "0x601803C")]
        [Address(RVA = "0x1871750", Offset = "0x1870150", VA = "0x181871750")]
        internal float _003Cget_Transparency_003Eb__0(bool dragDisabled, Error removeError)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601803C token=0x601803C RVA=0x1871750");
        }
    }

    [Token(Token = "0x2003EF7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass126_0
    {
        [Token(Token = "0x401462B")]
        [FieldOffset(Offset = "0x10")]
        public ItemView _003C_003E4__this;

        [Token(Token = "0x401462C")]
        [FieldOffset(Offset = "0x18")]
        public IFavoriteContextComponent favoriteContext;

        [Token(Token = "0x601803D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass126_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601803D token=0x601803D RVA=0x6C2000");
        }

        [Token(Token = "0x601803E")]
        [Address(RVA = "0x18717F0", Offset = "0x18701F0", VA = "0x1818717F0")]
        internal void _003CNewItemView_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601803E token=0x601803E RVA=0x18717F0");
        }

        [Token(Token = "0x601803F")]
        [Address(RVA = "0x1871B30", Offset = "0x1870530", VA = "0x181871B30")]
        internal void _003CNewItemView_003Eb__3(bool drained)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601803F token=0x601803F RVA=0x1871B30");
        }

        [Token(Token = "0x6018040")]
        [Address(RVA = "0x1871B60", Offset = "0x1870560", VA = "0x181871B60")]
        internal void _003CNewItemView_003Eb__4(float transparency)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018040 token=0x6018040 RVA=0x1871B60");
        }

        [Token(Token = "0x6018041")]
        [Address(RVA = "0x1871B90", Offset = "0x1870590", VA = "0x181871B90")]
        internal void _003CNewItemView_003Eb__5(bool isInteractive)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018041 token=0x6018041 RVA=0x1871B90");
        }

        [Token(Token = "0x6018042")]
        [Address(RVA = "0x1871BF0", Offset = "0x18705F0", VA = "0x181871BF0")]
        internal void _003CNewItemView_003Eb__6(Item item1)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018042 token=0x6018042 RVA=0x1871BF0");
        }
    }

    [Token(Token = "0x2003EF8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass129_0
    {
        [Token(Token = "0x401462D")]
        [FieldOffset(Offset = "0x10")]
        public RepairKit repairKit;

        [Token(Token = "0x6018043")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass129_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018043 token=0x6018043 RVA=0x6C2000");
        }

        [Token(Token = "0x6018044")]
        [Address(RVA = "0x1871C20", Offset = "0x1870620", VA = "0x181871C20")]
        internal bool _003CCanInteract_003Eb__0(RepairableComponent subRepairable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018044 token=0x6018044 RVA=0x1871C20");
        }
    }

    [Token(Token = "0x2003EF9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass172_0
    {
        [Token(Token = "0x401462E")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x401462F")]
        [FieldOffset(Offset = "0x18")]
        public SlotItemAddress address;

        [Token(Token = "0x6018045")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass172_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018045 token=0x6018045 RVA=0x6C2000");
        }

        [Token(Token = "0x6018046")]
        [Address(RVA = "0x1871C50", Offset = "0x1870650", VA = "0x181871C50")]
        internal bool _003CGetBindingForItem_003Eb__0(KeyValuePair<EBoundItem, Item> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018046 token=0x6018046 RVA=0x1871C50");
        }

        [Token(Token = "0x6018047")]
        [Address(RVA = "0x1871CA0", Offset = "0x18706A0", VA = "0x181871CA0")]
        internal bool _003CGetBindingForItem_003Eb__1(KeyValuePair<EBoundItem, Slot> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018047 token=0x6018047 RVA=0x1871CA0");
        }
    }

    [Token(Token = "0x40145ED")]
    protected const int HIGHLIGHT_ALPHA = 50;

    [Token(Token = "0x40145EE")]
    protected const int BACKGROUND_ALPHA = 77;

    [Token(Token = "0x40145EF")]
    private const float DOUBLE_CLICK_DELAY = 0.3f;

    [Token(Token = "0x40145F0")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    protected ItemViewAnimation Animator;

    [Token(Token = "0x40145F1")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    protected Image MainImage;

    [Token(Token = "0x40145F2")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    protected Image ColorPanel;

    [Token(Token = "0x40145F3")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    protected Image _border;

    [Token(Token = "0x40145F4")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _drainLoader;

    [Token(Token = "0x40145F5")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _iconLoader;

    [Token(Token = "0x40145F6")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    protected CanvasGroup CanvasGroup;

    [Token(Token = "0x40145F7")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    protected GameObject InsuredItemBorder;

    [Token(Token = "0x40145F8")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private float _mainImageAlpha;

    [Token(Token = "0x40145F9")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Image _favoriteImage;

    [Token(Token = "0x40145FA")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Image _unFavoriteImage;

    [Token(Token = "0x40145FB")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    protected ItemViewBottomPanel BottomPanel;

    [Token(Token = "0x40145FC")]
    [FieldOffset(Offset = "0x0")]
    public static readonly Color DefaultSelectedColor;

    [Token(Token = "0x40145FD")]
    [FieldOffset(Offset = "0xF0")]
    protected Color SelectedColor;

    [Token(Token = "0x40145FE")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingDragged__BackingField;

    [Token(Token = "0x40145FF")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingRemoved__BackingField;

    [Token(Token = "0x4014600")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingAdded__BackingField;

    [Token(Token = "0x4014601")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingDrained__BackingField;

    [Token(Token = "0x4014602")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsFilteredOut__BackingField;

    [Token(Token = "0x4014603")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsDisabledDrag__BackingField;

    [Token(Token = "0x4014604")]
    [FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingSearched__BackingField;

    [Token(Token = "0x4014605")]
    [FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingExamined__BackingField;

    [Token(Token = "0x4014606")]
    [FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingLoadedMagazine__BackingField;

    [Token(Token = "0x4014607")]
    [FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingUnloadedMagazine__BackingField;

    [Token(Token = "0x4014608")]
    [FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsBeingLoadedAmmo__BackingField;

    [Token(Token = "0x4014609")]
    [FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private readonly BindableState<Error> RemoveError__BackingField;

    [Token(Token = "0x401460A")]
    [FieldOffset(Offset = "0x160")]
    public IContainerView Container;

    [Token(Token = "0x401460B")]
    [FieldOffset(Offset = "0x168")]
    private bool _isSearched;

    [NonSerialized]
    [Token(Token = "0x401460C")]
    [FieldOffset(Offset = "0x169")]
    public bool IsConflicting;

    [Token(Token = "0x401460D")]
    [FieldOffset(Offset = "0x170")]
    protected ItemUiContext ItemUiContext;

    [Token(Token = "0x401460E")]
    [FieldOffset(Offset = "0x178")]
    private IBindable<bool> Blinking;

    [Token(Token = "0x401460F")]
    [FieldOffset(Offset = "0x180")]
    private IBindable<bool> InfoVisibility;

    [Token(Token = "0x4014610")]
    [FieldOffset(Offset = "0x188")]
    protected IBindable<bool> IsInteractive;

    [Token(Token = "0x4014611")]
    [FieldOffset(Offset = "0x190")]
    private bool Highlighted;

    [Token(Token = "0x4014612")]
    [FieldOffset(Offset = "0x191")]
    protected bool HighlightedGlobally;

    [Token(Token = "0x4014613")]
    [FieldOffset(Offset = "0x192")]
    protected bool IsKilled;

    [Token(Token = "0x4014614")]
    [FieldOffset(Offset = "0x194")]
    protected ItemRotation _itemRotation;

    [Token(Token = "0x4014615")]
    [FieldOffset(Offset = "0x198")]
    protected Color OriginalBackgroundColor;

    [Token(Token = "0x4014616")]
    [FieldOffset(Offset = "0x1A8")]
    protected Color BackgroundColor;

    [Token(Token = "0x4014617")]
    [FieldOffset(Offset = "0x1B8")]
    protected ItemController ItemController;

    [Token(Token = "0x4014618")]
    [FieldOffset(Offset = "0x1C0")]
    protected IItemOwner ItemOwner;

    [Token(Token = "0x4014619")]
    [FieldOffset(Offset = "0x1C8")]
    protected bool IsTeammateDogtag;

    [Token(Token = "0x401461A")]
    [FieldOffset(Offset = "0x1CC")]
    private float _previousMainImageAlpha;

    [Token(Token = "0x401461B")]
    [FieldOffset(Offset = "0x1D0")]
    private RectTransform _rectTransform;

    [Token(Token = "0x401461C")]
    [FieldOffset(Offset = "0x1D8")]
    protected readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x401461D")]
    [FieldOffset(Offset = "0x1E0")]
    private ItemIcon _itemIcon;

    [Token(Token = "0x401461E")]
    [FieldOffset(Offset = "0x1E8")]
    private Vector2? _iconScale;

    [Token(Token = "0x401461F")]
    [FieldOffset(Offset = "0x1F8")]
    private Action _iconSubscription;

    [Token(Token = "0x4014620")]
    [FieldOffset(Offset = "0x200")]
    private PointerEventData _lastKnownMouseEvent;

    [Token(Token = "0x4014621")]
    [FieldOffset(Offset = "0x208")]
    private Color? _defaultBorderColor;

    [Token(Token = "0x4014622")]
    [FieldOffset(Offset = "0x220")]
    [CompilerGenerated]
    private ItemContext ItemContext__BackingField;

    [Token(Token = "0x4014623")]
    [FieldOffset(Offset = "0x228")]
    [CompilerGenerated]
    private Item Item__BackingField;

    [Token(Token = "0x4014624")]
    [FieldOffset(Offset = "0x230")]
    [CompilerGenerated]
    private DraggedItemView DraggedItemView__BackingField;

    [Token(Token = "0x17003C55")]
    private QuestItemViewPanel QuestsItemViewPanel
    {
        [Token(Token = "0x6017FDC")]
        [Address(RVA = "0x1869AA0", Offset = "0x18684A0", VA = "0x181869AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FDC token=0x6017FDC RVA=0x1869AA0"); }
    }

    [Token(Token = "0x17003C56")]
    protected GameObject InsuredIcon
    {
        [Token(Token = "0x6017FDD")]
        [Address(RVA = "0x1869AC0", Offset = "0x18684C0", VA = "0x181869AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FDD token=0x6017FDD RVA=0x1869AC0"); }
    }

    [Token(Token = "0x17003C57")]
    protected Image RepairBuffIcon
    {
        [Token(Token = "0x6017FDE")]
        [Address(RVA = "0x1869AE0", Offset = "0x18684E0", VA = "0x181869AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FDE token=0x6017FDE RVA=0x1869AE0"); }
    }

    [Token(Token = "0x17003C58")]
    protected HoverTrigger HoverTrigger
    {
        [Token(Token = "0x6017FDF")]
        [Address(RVA = "0x1869B00", Offset = "0x1868500", VA = "0x181869B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FDF token=0x6017FDF RVA=0x1869B00"); }
    }

    [Token(Token = "0x17003C59")]
    protected BindableState<bool> IsBeingDragged
    {
        [Token(Token = "0x6017FE0")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE0 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingDragged__BackingField;
        }
    }

    [Token(Token = "0x17003C5A")]
    public BindableState<bool> IsBeingRemoved
    {
        [Token(Token = "0x6017FE1")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE1 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingRemoved__BackingField;
        }
    }

    [Token(Token = "0x17003C5B")]
    public BindableState<bool> IsBeingAdded
    {
        [Token(Token = "0x6017FE2")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE2 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingAdded__BackingField;
        }
    }

    [Token(Token = "0x17003C5C")]
    public BindableState<bool> IsBeingDrained
    {
        [Token(Token = "0x6017FE3")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE3 nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingDrained__BackingField;
        }
    }

    [Token(Token = "0x17003C5D")]
    public BindableState<bool> IsFilteredOut
    {
        [Token(Token = "0x6017FE4")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE4 nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFilteredOut__BackingField;
        }
    }

    [Token(Token = "0x17003C5E")]
    public BindableState<bool> IsDisabledDrag
    {
        [Token(Token = "0x6017FE5")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE5 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDisabledDrag__BackingField;
        }
    }

    [Token(Token = "0x17003C5F")]
    public BindableState<bool> IsBeingSearched
    {
        [Token(Token = "0x6017FE6")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE6 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingSearched__BackingField;
        }
    }

    [Token(Token = "0x17003C60")]
    public BindableState<bool> IsBeingExamined
    {
        [Token(Token = "0x6017FE7")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE7 nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingExamined__BackingField;
        }
    }

    [Token(Token = "0x17003C61")]
    public BindableState<bool> IsBeingLoadedMagazine
    {
        [Token(Token = "0x6017FE8")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE8 nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingLoadedMagazine__BackingField;
        }
    }

    [Token(Token = "0x17003C62")]
    public BindableState<bool> IsBeingUnloadedMagazine
    {
        [Token(Token = "0x6017FE9")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FE9 nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingUnloadedMagazine__BackingField;
        }
    }

    [Token(Token = "0x17003C63")]
    public BindableState<bool> IsBeingLoadedAmmo
    {
        [Token(Token = "0x6017FEA")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FEA nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBeingLoadedAmmo__BackingField;
        }
    }

    [Token(Token = "0x17003C64")]
    public BindableState<Error> RemoveError
    {
        [Token(Token = "0x6017FEB")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FEB nativeRVA=0x809690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RemoveError__BackingField;
        }
    }

    [Token(Token = "0x17003C65")]
    protected virtual bool PropagateClicks
    {
        [Token(Token = "0x6017FEC")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "21")]
        get
        {
            // Reimplemented token=0x06017FEC nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003C66")]
    private GameObject EFT_002EUI_002EIUIView_002EGameObject
    {
        [Token(Token = "0x6017FED")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FED token=0x6017FED RVA=0x1229920"); }
    }

    [Token(Token = "0x17003C67")]
    private Transform EFT_002EUI_002EIUIView_002ETransform
    {
        [Token(Token = "0x6017FEE")]
        [Address(RVA = "0x80BD20", Offset = "0x80A720", VA = "0x18080BD20", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FEE token=0x6017FEE RVA=0x80BD20"); }
    }

    [Token(Token = "0x17003C68")]
    public ItemContext ItemContext
    {
        [Token(Token = "0x6017FEF")]
        [Address(RVA = "0x80A070", Offset = "0x808A70", VA = "0x18080A070")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FEF nativeRVA=0x80A070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemContext__BackingField;
        }
        [Token(Token = "0x6017FF0")]
        [Address(RVA = "0x80A080", Offset = "0x808A80", VA = "0x18080A080")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FF0 token=0x6017FF0 RVA=0x80A080"); }
    }

    [Token(Token = "0x17003C69")]
    public bool BeingDragged
    {
        [Token(Token = "0x6017FF1")]
        [Address(RVA = "0x16AB3F0", Offset = "0x16A9DF0", VA = "0x1816AB3F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FF1 token=0x6017FF1 RVA=0x16AB3F0"); }
    }

    [Token(Token = "0x17003C6A")]
    public Color BorderColor
    {
        [Token(Token = "0x6017FF2")]
        [Address(RVA = "0x1869B20", Offset = "0x1868520", VA = "0x181869B20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FF2 token=0x6017FF2 RVA=0x1869B20"); }
    }

    [Token(Token = "0x17003C6B")]
    public Vector2? IconScale
    {
        [Token(Token = "0x6017FF3")]
        [Address(RVA = "0x1869CC0", Offset = "0x18686C0", VA = "0x181869CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FF3 token=0x6017FF3 RVA=0x1869CC0"); }
        [Token(Token = "0x6017FF4")]
        [Address(RVA = "0x1869CE0", Offset = "0x18686E0", VA = "0x181869CE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FF4 token=0x6017FF4 RVA=0x1869CE0"); }
    }

    [Token(Token = "0x17003C6C")]
    public Item Item
    {
        [Token(Token = "0x6017FF5")]
        [Address(RVA = "0x80A0E0", Offset = "0x808AE0", VA = "0x18080A0E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FF5 nativeRVA=0x80A0E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item__BackingField;
        }
        [Token(Token = "0x6017FF6")]
        [Address(RVA = "0x80A0F0", Offset = "0x808AF0", VA = "0x18080A0F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FF6 token=0x6017FF6 RVA=0x80A0F0"); }
    }

    [Token(Token = "0x17003C6D")]
    public bool IsSearched
    {
        [Token(Token = "0x6017FF7")]
        [Address(RVA = "0x1869D10", Offset = "0x1868710", VA = "0x181869D10")]
        get
        {
            // Reimplemented token=0x06017FF7 nativeRVA=0x1869D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isSearched;
        }
        [Token(Token = "0x6017FF8")]
        [Address(RVA = "0x1869D20", Offset = "0x1868720", VA = "0x181869D20")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FF8 token=0x6017FF8 RVA=0x1869D20"); }
    }

    [Token(Token = "0x17003C6E")]
    protected abstract bool IsInteractable
    {
        [Token(Token = "0x6017FF9")]
        get;
    }

    [Token(Token = "0x17003C6F")]
    public virtual ItemRotation ItemRotation
    {
        [Token(Token = "0x6017FFA")]
        [Address(RVA = "0x109BF10", Offset = "0x109A910", VA = "0x18109BF10", Slot = "23")]
        get
        {
            // Reimplemented token=0x06017FFA nativeRVA=0x109BF10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._itemRotation;
        }
        [Token(Token = "0x6017FFB")]
        [Address(RVA = "0x1869D50", Offset = "0x1868750", VA = "0x181869D50", Slot = "24")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FFB token=0x6017FFB RVA=0x1869D50"); }
    }

    [Token(Token = "0x17003C70")]
    protected RectTransform RectTransform
    {
        [Token(Token = "0x6017FFC")]
        [Address(RVA = "0x1869FD0", Offset = "0x18689D0", VA = "0x181869FD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FFC token=0x6017FFC RVA=0x1869FD0"); }
    }

    [Token(Token = "0x17003C71")]
    protected virtual IBindable<float> Transparency
    {
        [Token(Token = "0x6017FFD")]
        [Address(RVA = "0x186A170", Offset = "0x1868B70", VA = "0x18186A170", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FFD token=0x6017FFD RVA=0x186A170"); }
    }

    [Token(Token = "0x17003C72")]
    protected virtual bool Examined
    {
        [Token(Token = "0x6017FFE")]
        [Address(RVA = "0x186A380", Offset = "0x1868D80", VA = "0x18186A380", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017FFE token=0x6017FFE RVA=0x186A380"); }
    }

    [Token(Token = "0x17003C73")]
    [CanBeNull]
    protected DraggedItemView DraggedItemView
    {
        [Token(Token = "0x6017FFF")]
        [Address(RVA = "0x80A150", Offset = "0x808B50", VA = "0x18080A150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017FFF nativeRVA=0x80A150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DraggedItemView__BackingField;
        }
        [Token(Token = "0x6018000")]
        [Address(RVA = "0x80A160", Offset = "0x808B60", VA = "0x18080A160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018000 token=0x6018000 RVA=0x80A160"); }
    }

    [Token(Token = "0x17003C74")]
    protected ContextInteractions<EItemInfoButton> NewContextInteractions
    {
        [Token(Token = "0x6018001")]
        [Address(RVA = "0x186A3C0", Offset = "0x1868DC0", VA = "0x18186A3C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018001 token=0x6018001 RVA=0x186A3C0"); }
    }

    [Token(Token = "0x6018002")]
    [Address(RVA = "0x186A3F0", Offset = "0x1868DF0", VA = "0x18186A3F0")]
    protected void NewItemView(
        Item item,
        ItemContext sourceItemContext,
        ItemRotation rotation,
        ItemController itemController,
        IContainerView container,
        IItemOwner itemOwner,
        [CanBeNull] ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018002 token=0x6018002 RVA=0x186A3F0");
    }

    [Token(Token = "0x6018003")]
    [Address(RVA = "0x186B9E0", Offset = "0x186A3E0", VA = "0x18186B9E0")]
    private void IsFilteredOutHandler(bool filterState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018003 token=0x6018003 RVA=0x186B9E0");
    }

    [Token(Token = "0x6018004")]
    [Address(RVA = "0x186BAF0", Offset = "0x186A4F0", VA = "0x18186BAF0")]
    private void ChangeFavoriteStatus(Item item, IFavoriteContextComponent favoriteComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018004 token=0x6018004 RVA=0x186BAF0");
    }

    [Token(Token = "0x6018005")]
    [Address(RVA = "0x186BDA0", Offset = "0x186A7A0", VA = "0x18186BDA0")]
    protected bool CanInteract(DragItemContext dragItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018005 token=0x6018005 RVA=0x186BDA0");
    }

    [Token(Token = "0x6018006")]
    [Address(RVA = "0x186C0E0", Offset = "0x186AAE0", VA = "0x18186C0E0")]
    private void DragStateHandler(bool isBeingDragged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018006 token=0x6018006 RVA=0x186C0E0");
    }

    [Token(Token = "0x6018007")]
    [Address(RVA = "0x186C170", Offset = "0x186AB70", VA = "0x18186C170", Slot = "27")]
    protected virtual void CheckAcceptHandler(DragItemContext dragItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018007 token=0x6018007 RVA=0x186C170");
    }

    [Token(Token = "0x6018008")]
    [Address(RVA = "0x186C230", Offset = "0x186AC30", VA = "0x18186C230", Slot = "28")]
    protected virtual ItemContext CreateNewItemContext(ItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018008 token=0x6018008 RVA=0x186C230");
    }

    [Token(Token = "0x6018009")]
    [Address(RVA = "0x186C270", Offset = "0x186AC70", VA = "0x18186C270", Slot = "29")]
    protected virtual void InitInteractiveBinding()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018009 token=0x6018009 RVA=0x186C270");
    }

    [Token(Token = "0x601800A")]
    [Address(RVA = "0x186C4C0", Offset = "0x186AEC0", VA = "0x18186C4C0")]
    public void Rotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601800A token=0x601800A RVA=0x186C4C0");
    }

    [Token(Token = "0x601800B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    protected virtual void OnBeingExaminedChanged(bool isBeingExamined)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601800B token=0x601800B RVA=0x6C2000");
    }

    [Token(Token = "0x601800C")]
    [Address(RVA = "0x186C4F0", Offset = "0x186AEF0", VA = "0x18186C4F0", Slot = "31")]
    public virtual void UpdateRemoveError(bool ignoreMalfunctions = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601800C token=0x601800C RVA=0x186C4F0");
    }

    [Token(Token = "0x601800D")]
    [Address(RVA = "0x186C730", Offset = "0x186B130", VA = "0x18186C730", Slot = "32")]
    protected virtual void UpdateInfoVisibility(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601800D token=0x601800D RVA=0x186C730");
    }

    [Token(Token = "0x601800E")]
    [Address(RVA = "0x186C860", Offset = "0x186B260", VA = "0x18186C860")]
    protected internal void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601800E token=0x601800E RVA=0x186C860");
    }

    [Token(Token = "0x601800F")]
    [Address(RVA = "0x186CA50", Offset = "0x186B450", VA = "0x18186CA50", Slot = "33")]
    protected virtual void RegisterItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601800F token=0x601800F RVA=0x186CA50");
    }

    [Token(Token = "0x6018010")]
    [Address(RVA = "0x186CBC0", Offset = "0x186B5C0", VA = "0x18186CBC0", Slot = "34")]
    protected virtual void RefreshIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018010 token=0x6018010 RVA=0x186CBC0");
    }

    [Token(Token = "0x6018011")]
    [Address(RVA = "0x186CE10", Offset = "0x186B810", VA = "0x18186CE10", Slot = "35")]
    protected virtual void UpdateStaticInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018011 token=0x6018011 RVA=0x186CE10");
    }

    [Token(Token = "0x6018012")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "36")]
    protected virtual Action GetQuestTooltipRestore()
    {
        // Reimplemented token=0x06018012 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6018013")]
    [Address(RVA = "0x186CFB0", Offset = "0x186B9B0", VA = "0x18186CFB0")]
    protected void SetQuestItemViewPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018013 token=0x6018013 RVA=0x186CFB0");
    }

    [Token(Token = "0x6018014")]
    [Address(RVA = "0x186D370", Offset = "0x186BD70", VA = "0x18186D370")]
    private void IconChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018014 token=0x6018014 RVA=0x186D370");
    }

    [Token(Token = "0x6018015")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    public virtual void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018015 token=0x6018015 RVA=0x6C2000");
    }

    [Token(Token = "0x6018016")]
    [Address(RVA = "0x186D6E0", Offset = "0x186C0E0", VA = "0x18186D6E0")]
    private void UpdateDogtagInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018016 token=0x6018016 RVA=0x186D6E0");
    }

    [Token(Token = "0x6018017")]
    [Address(RVA = "0x186D730", Offset = "0x186C130", VA = "0x18186D730")]
    private void UpdateCompoundItemInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018017 token=0x6018017 RVA=0x186D730");
    }

    [Token(Token = "0x6018018")]
    [Address(RVA = "0x186D870", Offset = "0x186C270", VA = "0x18186D870", Slot = "38")]
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018018 token=0x6018018 RVA=0x186D870");
    }

    [Token(Token = "0x6018019")]
    [Address(RVA = "0x186D8B0", Offset = "0x186C2B0", VA = "0x18186D8B0", Slot = "39")]
    public virtual void OnBeginDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018019 token=0x6018019 RVA=0x186D8B0");
    }

    [Token(Token = "0x601801A")]
    [Address(RVA = "0x186DD10", Offset = "0x186C710", VA = "0x18186DD10")]
    private bool CanDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601801A token=0x601801A RVA=0x186DD10");
    }

    [Token(Token = "0x601801B")]
    [Address(RVA = "0x186DF20", Offset = "0x186C920", VA = "0x18186DF20", Slot = "40")]
    public virtual void OnDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601801B token=0x601801B RVA=0x186DF20");
    }

    [Token(Token = "0x601801C")]
    [Address(RVA = "0x186E130", Offset = "0x186CB30", VA = "0x18186E130", Slot = "41")]
    public virtual void OnEndDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601801C token=0x601801C RVA=0x186E130");
    }

    [Token(Token = "0x601801D")]
    [Address(RVA = "0x186E330", Offset = "0x186CD30", VA = "0x18186E330")]
    protected void OnApplicationFocus(bool hasFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601801D token=0x601801D RVA=0x186E330");
    }

    [Token(Token = "0x601801E")]
    [Address(RVA = "0x186E360", Offset = "0x186CD60", VA = "0x18186E360")]
    private void ProcessItem(DragItemContext dragItemContext, PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601801E token=0x601801E RVA=0x186E360");
    }

    [Token(Token = "0x601801F")]
    [Address(RVA = "0x186EA30", Offset = "0x186D430", VA = "0x18186EA30")]
    private void TryStrictCheckMagazineOnFailedDrop(
        DragItemContext dragItemContext,
        ItemContext itemUnderCursor,
        OperationResult possibleOperation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601801F token=0x601801F RVA=0x186EA30");
    }

    [Token(Token = "0x6018020")]
    [Address(RVA = "0x186EBA0", Offset = "0x186D5A0", VA = "0x18186EBA0", Slot = "42")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018020 token=0x6018020 RVA=0x186EBA0");
    }

    [Token(Token = "0x6018021")]
    [Address(RVA = "0x186ED80", Offset = "0x186D780", VA = "0x18186ED80", Slot = "43")]
    public virtual void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018021 token=0x6018021 RVA=0x186ED80");
    }

    [Token(Token = "0x6018022")]
    [Address(RVA = "0x186EE40", Offset = "0x186D840", VA = "0x18186EE40", Slot = "44")]
    public virtual void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018022 token=0x6018022 RVA=0x186EE40");
    }

    [Token(Token = "0x6018023")]
    [Address(RVA = "0x186EF20", Offset = "0x186D920", VA = "0x18186EF20")]
    public void Highlight(bool highlight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018023 token=0x6018023 RVA=0x186EF20");
    }

    [Token(Token = "0x6018024")]
    [Address(RVA = "0x186EF80", Offset = "0x186D980", VA = "0x18186EF80")]
    protected void UpdateColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018024 token=0x6018024 RVA=0x186EF80");
    }

    [Token(Token = "0x6018025")]
    [Address(RVA = "0x186EFE0", Offset = "0x186D9E0", VA = "0x18186EFE0")]
    public void SetBeingExaminedState(ExamineItemEventArgs activeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018025 token=0x6018025 RVA=0x186EFE0");
    }

    [Token(Token = "0x6018026")]
    [Address(RVA = "0x186F180", Offset = "0x186DB80", VA = "0x18186F180")]
    public void SetLoadMagazineStatus(LoadMagazineEventArgs activeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018026 token=0x6018026 RVA=0x186F180");
    }

    [Token(Token = "0x6018027")]
    [Address(RVA = "0x186F250", Offset = "0x186DC50", VA = "0x18186F250")]
    public void SetUnloadMagazineStatus(UnloadMagazineEventArgs activeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018027 token=0x6018027 RVA=0x186F250");
    }

    [Token(Token = "0x6018028")]
    [Address(RVA = "0x186F320", Offset = "0x186DD20", VA = "0x18186F320")]
    protected void SetInventoryCheckMagazineStatus(float time, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018028 token=0x6018028 RVA=0x186F320");
    }

    [Token(Token = "0x6018029")]
    [Address(RVA = "0x186F3E0", Offset = "0x186DDE0", VA = "0x18186F3E0")]
    public void SetLoadAmmoStatus(ItemEventArgs activeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018029 token=0x6018029 RVA=0x186F3E0");
    }

    [Token(Token = "0x601802A")]
    [Address(RVA = "0x186F420", Offset = "0x186DE20", VA = "0x18186F420", Slot = "16")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601802A token=0x601802A RVA=0x186F420");
    }

    [Token(Token = "0x601802B")]
    [Address(RVA = "0x186F560", Offset = "0x186DF60", VA = "0x18186F560", Slot = "45")]
    protected virtual void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601802B token=0x601802B RVA=0x186F560");
    }

    [Token(Token = "0x601802C")]
    [Address(RVA = "0x186FE50", Offset = "0x186E850", VA = "0x18186FE50")]
    protected bool ExecuteMiddleClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601802C token=0x601802C RVA=0x186FE50");
    }

    [Token(Token = "0x601802D")]
    [Address(RVA = "0x186FF50", Offset = "0x186E950", VA = "0x18186FF50")]
    protected void ShowContextMenu(Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601802D token=0x601802D RVA=0x186FF50");
    }

    [Token(Token = "0x601802E")]
    [Address(RVA = "0x186FF80", Offset = "0x186E980", VA = "0x18186FF80", Slot = "46")]
    protected virtual void UpdateScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601802E token=0x601802E RVA=0x186FF80");
    }

    [Token(Token = "0x601802F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    public virtual void ValidateWishlistView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601802F token=0x601802F RVA=0x6C2000");
    }

    [Token(Token = "0x6018030")]
    [Address(RVA = "0x18702D0", Offset = "0x186ECD0", VA = "0x1818702D0")]
    protected static EBoundItem? GetBindingForItem([CanBeNull] ItemController itemController, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018030 token=0x6018030 RVA=0x18702D0");
    }

    [Token(Token = "0x6018031")]
    [Address(RVA = "0x1870740", Offset = "0x186F140", VA = "0x181870740", Slot = "48")]
    public virtual void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018031 token=0x6018031 RVA=0x1870740");
    }

    [Token(Token = "0x6018032")]
    [Address(RVA = "0x1870D70", Offset = "0x186F770", VA = "0x181870D70", Slot = "20")]
    private void System_002EIDisposable_002EDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018032 token=0x6018032 RVA=0x1870D70");
    }

    [Token(Token = "0x6018033")]
    [Address(RVA = "0x1870D90", Offset = "0x186F790", VA = "0x181870D90")]
    protected ItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018033 token=0x6018033 RVA=0x1870D90");
    }

    [Token(Token = "0x6018034")]
    [Address(RVA = "0x1871560", Offset = "0x186FF60", VA = "0x181871560")]
    static ItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018034 token=0x6018034 RVA=0x1871560");
    }

    [Token(Token = "0x6018035")]
    [Address(RVA = "0x1871620", Offset = "0x1870020", VA = "0x181871620")]
    [CompilerGenerated]
    private void _003CRegisterItemView_003Eb__139_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018035 token=0x6018035 RVA=0x1871620");
    }
}
