// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.WeaponModding;

[Token(Token = "0x2003E00")]
public sealed class DropDownMenu : UIElement
{
    [Token(Token = "0x2003E01")]
    [CompilerGenerated]
    private sealed class _003C_003CShow_003Eg__CrtDelayOverlap_007C24_0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4014058")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4014059")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401405A")]
        [FieldOffset(Offset = "0x20")]
        public DropDownMenu _003C_003E4__this;

        [Token(Token = "0x17003B88")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60178C7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C7 token=0x60178C7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003B89")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60178C9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C9 token=0x60178C9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60178C4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003C_003CShow_003Eg__CrtDelayOverlap_007C24_0_003Ed(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C4 token=0x60178C4 RVA=0x6C2010");
        }

        [Token(Token = "0x60178C5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C5 token=0x60178C5 RVA=0x6C2000");
        }

        [Token(Token = "0x60178C6")]
        [Address(RVA = "0x17E23F0", Offset = "0x17E0DF0", VA = "0x1817E23F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C6 token=0x60178C6 RVA=0x17E23F0");
        }

        [Token(Token = "0x60178C8")]
        [Address(RVA = "0x17E24A0", Offset = "0x17E0EA0", VA = "0x1817E24A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C8 token=0x60178C8 RVA=0x17E24A0");
        }
    }

    [Token(Token = "0x2003E02")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x401405B")]
        [FieldOffset(Offset = "0x10")]
        public ItemView itemView;

        [Token(Token = "0x60178CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178CA token=0x60178CA RVA=0x6C2000");
        }

        [Token(Token = "0x60178CB")]
        [Address(RVA = "0x89FA60", Offset = "0x89E460", VA = "0x18089FA60")]
        internal void _003CCreateDropdownModdingItemView_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178CB token=0x60178CB RVA=0x89FA60");
        }
    }

    [Token(Token = "0x401404A")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _noneItemContainer;

    [Token(Token = "0x401404B")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private EmptyItemView _emptyItemViewTemplate;

    [Token(Token = "0x401404C")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _itemsContainer;

    [Token(Token = "0x401404D")]
    [FieldOffset(Offset = "0x88")]
    private float _bottomMargin;

    [Token(Token = "0x401404E")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<ModdingScreenSlotView> m_OnMenuOpen;

    [Token(Token = "0x401404F")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<ModdingScreenSlotView> m_OnMenuClosed;

    [Token(Token = "0x4014050")]
    [FieldOffset(Offset = "0xA0")]
    private ModdingScreenSlotView _slotView;

    [Token(Token = "0x4014051")]
    [FieldOffset(Offset = "0xA8")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4014052")]
    [FieldOffset(Offset = "0xB0")]
    private readonly List<Item> _itemsCollection;

    [Token(Token = "0x4014053")]
    [FieldOffset(Offset = "0xB8")]
    private bool _overlapping;

    [Token(Token = "0x4014054")]
    [FieldOffset(Offset = "0xBC")]
    private Vector2 _cachedViewPosition;

    [Token(Token = "0x4014055")]
    [FieldOffset(Offset = "0xC4")]
    private readonly Vector2 _overlapDelta;

    [Token(Token = "0x4014056")]
    [FieldOffset(Offset = "0xCC")]
    [CompilerGenerated]
    private bool Open__BackingField;

    [Token(Token = "0x4014057")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private ModdingSelectableItemContext ItemContext__BackingField;

    [Token(Token = "0x17003B86")]
    public bool Open
    {
        [Token(Token = "0x60178B7")]
        [Address(RVA = "0x17E0D40", Offset = "0x17DF740", VA = "0x1817E0D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060178B7 nativeRVA=0x17E0D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Open__BackingField;
        }
        [Token(Token = "0x60178B8")]
        [Address(RVA = "0x17E0D50", Offset = "0x17DF750", VA = "0x1817E0D50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060178B8 nativeRVA=0x17E0D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Open__BackingField = value;
        }
    }

    [Token(Token = "0x17003B87")]
    public ModdingSelectableItemContext ItemContext
    {
        [Token(Token = "0x60178B9")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060178B9 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemContext__BackingField;
        }
        [Token(Token = "0x60178BA")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178BA token=0x60178BA RVA=0x722D80"); }
    }

    [Token(Token = "0x140004B7")]
    public event Action<ModdingScreenSlotView> OnMenuOpen
    {
        [Token(Token = "0x60178B3")]
        [Address(RVA = "0x17E08C0", Offset = "0x17DF2C0", VA = "0x1817E08C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178B3 token=0x60178B3 RVA=0x17E08C0"); }
        [Token(Token = "0x60178B4")]
        [Address(RVA = "0x17E09E0", Offset = "0x17DF3E0", VA = "0x1817E09E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178B4 token=0x60178B4 RVA=0x17E09E0"); }
    }

    [Token(Token = "0x140004B8")]
    public event Action<ModdingScreenSlotView> OnMenuClosed
    {
        [Token(Token = "0x60178B5")]
        [Address(RVA = "0x17E0B00", Offset = "0x17DF500", VA = "0x1817E0B00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178B5 token=0x60178B5 RVA=0x17E0B00"); }
        [Token(Token = "0x60178B6")]
        [Address(RVA = "0x17E0C20", Offset = "0x17DF620", VA = "0x1817E0C20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178B6 token=0x60178B6 RVA=0x17E0C20"); }
    }

    [Token(Token = "0x60178BB")]
    [Address(RVA = "0x17E0D60", Offset = "0x17DF760", VA = "0x1817E0D60")]
    public void Show(ModdingSelectableItemContext itemContext, ModdingScreenSlotView slotView, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178BB token=0x60178BB RVA=0x17E0D60");
    }

    [Token(Token = "0x60178BC")]
    [Address(RVA = "0x17E1630", Offset = "0x17E0030", VA = "0x1817E1630")]
    public void ValidateOverlapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178BC token=0x60178BC RVA=0x17E1630");
    }

    [Token(Token = "0x60178BD")]
    [Address(RVA = "0x17E1870", Offset = "0x17E0270", VA = "0x1817E1870")]
    public bool TryGetOverlappedSlot(out ModdingScreenSlotView lockedSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178BD token=0x60178BD RVA=0x17E1870");
    }

    [Token(Token = "0x60178BE")]
    [Address(RVA = "0x17E19E0", Offset = "0x17E03E0", VA = "0x1817E19E0")]
    private void CreateDropdownModdingItemView(
        SelectableItemContext sourceContext,
        Item item,
        ItemController itemController,
        RectTransform container
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178BE token=0x60178BE RVA=0x17E19E0");
    }

    [Token(Token = "0x60178BF")]
    [Address(RVA = "0x17E1DD0", Offset = "0x17E07D0", VA = "0x1817E1DD0")]
    private void UpdatePosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178BF token=0x60178BF RVA=0x17E1DD0");
    }

    [Token(Token = "0x60178C0")]
    [Address(RVA = "0x17E2070", Offset = "0x17E0A70", VA = "0x1817E2070")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C0 token=0x60178C0 RVA=0x17E2070");
    }

    [Token(Token = "0x60178C1")]
    [Address(RVA = "0x17E2080", Offset = "0x17E0A80", VA = "0x1817E2080", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C1 token=0x60178C1 RVA=0x17E2080");
    }

    [Token(Token = "0x60178C2")]
    [Address(RVA = "0x17E2270", Offset = "0x17E0C70", VA = "0x1817E2270")]
    public DropDownMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C2 token=0x60178C2 RVA=0x17E2270");
    }

    [Token(Token = "0x60178C3")]
    [Address(RVA = "0x17E2350", Offset = "0x17E0D50", VA = "0x1817E2350")]
    [IteratorStateMachine(typeof(_003C_003CShow_003Eg__CrtDelayOverlap_007C24_0_003Ed))]
    [CompilerGenerated]
    private IEnumerator _003CShow_003Eg__CrtDelayOverlap_007C24_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178C3 token=0x60178C3 RVA=0x17E2350");
    }
}
