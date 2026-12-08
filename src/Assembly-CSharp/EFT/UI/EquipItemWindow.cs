// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CC1")]
public sealed class EquipItemWindow : Window<WindowContext>, SelectableItemContext.ISelectionContext
{
    [Token(Token = "0x2003CC2")]
    private readonly struct EquipItemsGridParameters
    {
        [Token(Token = "0x40139F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly Vector2 CellSize;

        [Token(Token = "0x40139FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly Vector2 Spacing;

        [Token(Token = "0x40139FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly int MaxColumnsCount;

        [Token(Token = "0x40139FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public readonly int MinColumnsCount;

        [Token(Token = "0x40139FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly EItemViewType ViewType;

        [Token(Token = "0x601718E")]
        [Address(RVA = "0x1765F70", Offset = "0x1764970", VA = "0x181765F70")]
        public EquipItemsGridParameters(Vector2 cellSize, Vector2 spacing, int maxColumnsCount, int minColumnsCount, EItemViewType viewType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601718E token=0x601718E RVA=0x1765F70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003CC3")]
    [CompilerGenerated]
    private struct _003CApplyDogTagCustomization_003Ed__41 : IAsyncStateMachine
    {
        [Token(Token = "0x40139FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40139FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013A00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EquipItemWindow _003C_003E4__this;

        [Token(Token = "0x4013A01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID itemId;

        [Token(Token = "0x4013A02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x601718F")]
        [Address(RVA = "0x1765F90", Offset = "0x1764990", VA = "0x181765F90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601718F token=0x601718F RVA=0x1765F90");
        }

        [Token(Token = "0x6017190")]
        [Address(RVA = "0x1766510", Offset = "0x1764F10", VA = "0x181766510", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017190 token=0x6017190 RVA=0x1766510");
        }
    }

    [Token(Token = "0x40139DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x40139E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly EquipItemsGridParameters _defaultTextOnlyGridParams;

    [Token(Token = "0x40139E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private static readonly EquipItemsGridParameters _defaultGridParams;

    [Token(Token = "0x40139E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private static readonly EquipItemsGridParameters _weaponGridParams;

    [Token(Token = "0x40139E3")]
    private const string WINDOW_CAPTION = "EquipItemWindow/Caption";

    [Token(Token = "0x40139E4")]
    private const string TEXT_ONLY_PREFS_KEY = "EquipWindowTextOnly";

    [Token(Token = "0x40139E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TMP_InputField _inputField;

    [Token(Token = "0x40139E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Button _toggleViewButton;

    [Token(Token = "0x40139E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Image _viewTypeImage;

    [Token(Token = "0x40139E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private RectTransform _viewsContainer;

    [Token(Token = "0x40139E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GridLayoutGroup _gridLayoutGroup;

    [Token(Token = "0x40139EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _placeHolder;

    [Token(Token = "0x40139EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Vector3 _windowOffset;

    [Token(Token = "0x40139EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private SelectableItemContext _itemContext;

    [Token(Token = "0x40139ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private InventoryController _inventoryController;

    [Token(Token = "0x40139EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private ViewList<Item, ItemView> _viewList;

    [Token(Token = "0x40139EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x40139F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private ItemAddress _itemAddress;

    [Token(Token = "0x40139F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private EquipmentSlot _equipmentSlot;

    [Token(Token = "0x40139F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private SkillManager _sills;

    [Token(Token = "0x40139F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private bool _refreshRequired;

    [Token(Token = "0x40139F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private string _filter;

    [Token(Token = "0x40139F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private Slot _slot;

    [Token(Token = "0x40139F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private EquipmentSlot _slotType;

    [Token(Token = "0x40139F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private bool _isTextOnly;

    [Token(Token = "0x40139F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private IEftSession _session;

    [Token(Token = "0x17003AA5")]
    protected override RectTransform RectTransform
    {
        [Token(Token = "0x6017177")]
        [Address(RVA = "0x1762AF0", Offset = "0x17614F0", VA = "0x181762AF0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017177 token=0x6017177 RVA=0x1762AF0"); }
    }

    [Token(Token = "0x140004A3")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x6017175")]
        [Address(RVA = "0x17628B0", Offset = "0x17612B0", VA = "0x1817628B0", Slot = "41")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017175 token=0x6017175 RVA=0x17628B0"); }
        [Token(Token = "0x6017176")]
        [Address(RVA = "0x17629D0", Offset = "0x17613D0", VA = "0x1817629D0", Slot = "42")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017176 token=0x6017176 RVA=0x17629D0"); }
    }

    [Token(Token = "0x6017178")]
    [Address(RVA = "0x1762B40", Offset = "0x1761540", VA = "0x181762B40", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017178 token=0x6017178 RVA=0x1762B40");
    }

    [Token(Token = "0x6017179")]
    [Address(RVA = "0x1762D50", Offset = "0x1761750", VA = "0x181762D50")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017179 token=0x6017179 RVA=0x1762D50");
    }

    [Token(Token = "0x601717A")]
    [Address(RVA = "0x1762D80", Offset = "0x1761780", VA = "0x181762D80")]
    public WindowContext Show(
        Slot slot,
        InventoryController inventoryController,
        IEftSession session,
        SkillManager skills,
        Vector3 position
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601717A token=0x601717A RVA=0x1762D80");
    }

    [Token(Token = "0x601717B")]
    [Address(RVA = "0x1763580", Offset = "0x1761F80", VA = "0x181763580")]
    private void UpdateViewTypeIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601717B token=0x601717B RVA=0x1763580");
    }

    [Token(Token = "0x601717C")]
    [Address(RVA = "0x1763670", Offset = "0x1762070", VA = "0x181763670")]
    private void ToggleView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601717C token=0x601717C RVA=0x1763670");
    }

    [Token(Token = "0x601717D")]
    [Address(RVA = "0x1763710", Offset = "0x1762110", VA = "0x181763710")]
    private IEnumerable<Item> GetAvailableItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601717D token=0x601717D RVA=0x1763710");
    }

    [Token(Token = "0x601717E")]
    [Address(RVA = "0x1763800", Offset = "0x1762200", VA = "0x181763800")]
    private void ItemRemovedHandler(RemoveItemEventArgs itemEventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601717E token=0x601717E RVA=0x1763800");
    }

    [Token(Token = "0x601717F")]
    [Address(RVA = "0x1763800", Offset = "0x1762200", VA = "0x181763800")]
    private void ItemAddedHandler(AddItemEventArgs itemEventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601717F token=0x601717F RVA=0x1763800");
    }

    [Token(Token = "0x6017180")]
    [Address(RVA = "0x1763830", Offset = "0x1762230", VA = "0x181763830")]
    private void RefreshItemViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017180 token=0x6017180 RVA=0x1763830");
    }

    [Token(Token = "0x6017181")]
    [Address(RVA = "0x1764280", Offset = "0x1762C80", VA = "0x181764280")]
    private void CreateItemViews(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017181 token=0x6017181 RVA=0x1764280");
    }

    [Token(Token = "0x6017182")]
    [Address(RVA = "0x1764470", Offset = "0x1762E70", VA = "0x181764470")]
    [AsyncStateMachine(typeof(_003CApplyDogTagCustomization_003Ed__41))]
    private Task ApplyDogTagCustomization(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017182 token=0x6017182 RVA=0x1764470");
    }

    [Token(Token = "0x6017183")]
    [Address(RVA = "0x1764690", Offset = "0x1763090", VA = "0x181764690")]
    private void ItemSelectedHandler(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017183 token=0x6017183 RVA=0x1764690");
    }

    [Token(Token = "0x6017184")]
    [Address(RVA = "0x1764AB0", Offset = "0x17634B0", VA = "0x181764AB0")]
    private void CheckFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017184 token=0x6017184 RVA=0x1764AB0");
    }

    [Token(Token = "0x6017185")]
    [Address(RVA = "0x1765920", Offset = "0x1764320", VA = "0x181765920", Slot = "43")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
        ItemContext context,
        out string tooltip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017185 token=0x6017185 RVA=0x1765920");
    }

    [Token(Token = "0x6017186")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "44")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017186 token=0x6017186 RVA=0x6C3680");
    }

    [Token(Token = "0x6017187")]
    [Address(RVA = "0x1765B50", Offset = "0x1764550", VA = "0x181765B50", Slot = "45")]
    private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017187 token=0x6017187 RVA=0x1765B50");
    }

    [Token(Token = "0x6017188")]
    [Address(RVA = "0x1765B70", Offset = "0x1764570", VA = "0x181765B70")]
    public EquipItemWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017188 token=0x6017188 RVA=0x1765B70");
    }

    [Token(Token = "0x6017189")]
    [Address(RVA = "0x1765BD0", Offset = "0x17645D0", VA = "0x181765BD0")]
    static EquipItemWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017189 token=0x6017189 RVA=0x1765BD0");
    }

    [Token(Token = "0x601718A")]
    [Address(RVA = "0x1765D00", Offset = "0x1764700", VA = "0x181765D00")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__31_0(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601718A token=0x601718A RVA=0x1765D00");
    }

    [Token(Token = "0x601718B")]
    [Address(RVA = "0x1765D60", Offset = "0x1764760", VA = "0x181765D60")]
    [CompilerGenerated]
    private void _003CShow_003Eb__33_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601718B token=0x601718B RVA=0x1765D60");
    }

    [Token(Token = "0x601718C")]
    [Address(RVA = "0x1765E80", Offset = "0x1764880", VA = "0x181765E80")]
    [CompilerGenerated]
    private ItemView _003CCreateItemViews_003Eb__40_0(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601718C token=0x601718C RVA=0x1765E80");
    }

    [Token(Token = "0x601718D")]
    [Address(RVA = "0x1765ED0", Offset = "0x17648D0", VA = "0x181765ED0")]
    [CompilerGenerated]
    private void _003CCreateItemViews_003Eb__40_1(Item item, ItemView itemView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601718D token=0x601718D RVA=0x1765ED0");
    }
}
