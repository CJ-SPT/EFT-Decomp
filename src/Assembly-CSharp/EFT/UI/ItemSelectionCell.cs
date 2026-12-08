// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.HandBook;
using EFT.Hideout;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003882")]
public class ItemSelectionCell : UIElement
{
    [Token(Token = "0x2003883")]
    public interface IItemSelectionHandler
    {
        [Token(Token = "0x6015A2F")]
        bool CanSelect(Item item);

        [Token(Token = "0x6015A30")]
        void ItemSelectionHandler(Item selectedItem);

        [Token(Token = "0x6015A31")]
        IEnumerable<Item> GetAvailableItems();
    }

    [Token(Token = "0x2003884")]
    public delegate bool ItemSelectionHandler(Item selectedItem, bool selected);

    [Token(Token = "0x2003885")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x401233B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<Item, bool> _003C0_003E__AvailableItemPredicate;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003886")]
    [CompilerGenerated]
    private struct _003CDropdownButtonClickHandler_003Ed__41 : IAsyncStateMachine
    {
        [Token(Token = "0x401233C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401233D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401233E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemSelectionCell _003C_003E4__this;

        [Token(Token = "0x401233F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<(Item, bool)> _003C_003Eu__1;

        [Token(Token = "0x6015A36")]
        [Address(RVA = "0x151F5B0", Offset = "0x151DFB0", VA = "0x18151F5B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A36 token=0x6015A36 RVA=0x151F5B0");
        }

        [Token(Token = "0x6015A37")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A37 token=0x6015A37 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x4012328")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private IEnumerable<MongoID> _selectingItems;

    [Token(Token = "0x4012329")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private EntityIcon _selectedItemIcon;

    [Token(Token = "0x401232A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _emptyIcon;

    [Token(Token = "0x401232B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Button _dropdownButton;

    [Token(Token = "0x401232C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _closeButtonIcon;

    [Token(Token = "0x401232D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Sprite _openButtonIcon;

    [Token(Token = "0x401232E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SelectingItemView _itemViewPrefab;

    [Token(Token = "0x401232F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x4012330")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private RectTransform _mainTransform;

    [Token(Token = "0x4012331")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private bool _showEmptyCell;

    [Token(Token = "0x4012332")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    [SerializeField]
    private Vector2 _contextMenuOffset;

    [Token(Token = "0x4012333")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    [SerializeField]
    private EContextPriorDirection _contextPriorDirection;

    [Token(Token = "0x4012334")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    protected Item CurrentItem;

    [Token(Token = "0x4012335")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Func<Item, bool> _selectionChecker;

    [Token(Token = "0x4012336")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Action<Item> _selectionHandler;

    [Token(Token = "0x4012337")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Func<IEnumerable<Item>> _availableItemsGetter;

    [Token(Token = "0x4012338")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private bool _menuOpen;

    [Token(Token = "0x4012339")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE9")]
    private bool _menuOpeningInProgress;

    [Token(Token = "0x401233A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private ItemUiContext _context;

    [Token(Token = "0x1700382B")]
    protected virtual EContextPriorDirection Direction
    {
        [Token(Token = "0x6015A18")]
        [Address(RVA = "0x7299D0", Offset = "0x7283D0", VA = "0x1807299D0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06015A18 nativeRVA=0x7299D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._contextPriorDirection;
        }
    }

    [Token(Token = "0x1700382C")]
    private static HideoutRepresentation Hideout
    {
        [Token(Token = "0x6015A19")]
        [Address(RVA = "0x151E1D0", Offset = "0x151CBD0", VA = "0x18151E1D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A19 token=0x6015A19 RVA=0x151E1D0"); }
    }

    [Token(Token = "0x1700382D")]
    protected virtual IEnumerable<Item> AvailableItems
    {
        [Token(Token = "0x6015A1A")]
        [Address(RVA = "0x151E230", Offset = "0x151CC30", VA = "0x18151E230", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A1A token=0x6015A1A RVA=0x151E230"); }
    }

    [Token(Token = "0x1700382E")]
    protected IEnumerable<MongoID> SelectingItems
    {
        [Token(Token = "0x6015A1C")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06015A1C nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectingItems;
        }
        [Token(Token = "0x6015A1D")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A1D token=0x6015A1D RVA=0x7228A0"); }
    }

    [Token(Token = "0x1700382F")]
    protected Button DropdownButton
    {
        [Token(Token = "0x6015A1E")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x06015A1E nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dropdownButton;
        }
    }

    [Token(Token = "0x6015A1B")]
    [Address(RVA = "0x151E3D0", Offset = "0x151CDD0", VA = "0x18151E3D0")]
    private static bool AvailableItemPredicate(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A1B token=0x6015A1B RVA=0x151E3D0");
    }

    [Token(Token = "0x6015A1F")]
    [Address(RVA = "0x151E4E0", Offset = "0x151CEE0", VA = "0x18151E4E0", Slot = "21")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A1F token=0x6015A1F RVA=0x151E4E0");
    }

    [Token(Token = "0x6015A20")]
    [Address(RVA = "0x151E590", Offset = "0x151CF90", VA = "0x18151E590")]
    public void Show([CanBeNull] Item currentSelectedItem, IItemSelectionHandler selectionHandler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A20 token=0x6015A20 RVA=0x151E590");
    }

    [Token(Token = "0x6015A21")]
    [Address(RVA = "0x151E870", Offset = "0x151D270", VA = "0x18151E870")]
    protected void Show([CanBeNull] Item currentSelectedItem, Func<Item, bool> selectionChecker, Action<Item> selectionHandler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A21 token=0x6015A21 RVA=0x151E870");
    }

    [Token(Token = "0x6015A22")]
    [Address(RVA = "0x151EAF0", Offset = "0x151D4F0", VA = "0x18151EAF0")]
    public void Show(
        [CanBeNull] Item currentSelectedItem,
        Func<Item, bool> selectionChecker,
        Action<Item> selectionHandler,
        IEnumerable<MongoID> filter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A22 token=0x6015A22 RVA=0x151EAF0");
    }

    [Token(Token = "0x6015A23")]
    [Address(RVA = "0x151EB70", Offset = "0x151D570", VA = "0x18151EB70", Slot = "22")]
    public virtual void SetItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A23 token=0x6015A23 RVA=0x151EB70");
    }

    [Token(Token = "0x6015A24")]
    [Address(RVA = "0x151EC70", Offset = "0x151D670", VA = "0x18151EC70", Slot = "23")]
    public virtual void SetItemsSetAbility(bool canSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A24 token=0x6015A24 RVA=0x151EC70");
    }

    [Token(Token = "0x6015A25")]
    [Address(RVA = "0x151ECA0", Offset = "0x151D6A0", VA = "0x18151ECA0")]
    private void ItemSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A25 token=0x6015A25 RVA=0x151ECA0");
    }

    [Token(Token = "0x6015A26")]
    [Address(RVA = "0x151ED30", Offset = "0x151D730", VA = "0x18151ED30")]
    private void SetItemIcon([CanBeNull] Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A26 token=0x6015A26 RVA=0x151ED30");
    }

    [Token(Token = "0x6015A27")]
    [Address(RVA = "0x151F0B0", Offset = "0x151DAB0", VA = "0x18151F0B0")]
    [AsyncStateMachine(typeof(_003CDropdownButtonClickHandler_003Ed__41))]
    private void DropdownButtonClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A27 token=0x6015A27 RVA=0x151F0B0");
    }

    [Token(Token = "0x6015A28")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "24")]
    protected virtual bool IsDropdownItemsInteractable()
    {
        // Reimplemented token=0x06015A28 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6015A29")]
    [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "25")]
    protected virtual string GetDetails(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A29 token=0x6015A29 RVA=0xA8D1C0");
    }

    [Token(Token = "0x6015A2A")]
    [Address(RVA = "0x151F270", Offset = "0x151DC70", VA = "0x18151F270")]
    private void SetDropdownOpenStatus(bool isOpen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A2A token=0x6015A2A RVA=0x151F270");
    }

    [Token(Token = "0x6015A2B")]
    [Address(RVA = "0x151F2D0", Offset = "0x151DCD0", VA = "0x18151F2D0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A2B token=0x6015A2B RVA=0x151F2D0");
    }

    [Token(Token = "0x6015A2C")]
    [Address(RVA = "0x151F330", Offset = "0x151DD30", VA = "0x18151F330", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A2C token=0x6015A2C RVA=0x151F330");
    }

    [Token(Token = "0x6015A2D")]
    [Address(RVA = "0x151E160", Offset = "0x151CB60", VA = "0x18151E160")]
    public ItemSelectionCell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A2D token=0x6015A2D RVA=0x151E160");
    }

    [Token(Token = "0x6015A2E")]
    [Address(RVA = "0x10C4EE0", Offset = "0x10C38E0", VA = "0x1810C4EE0")]
    [CompilerGenerated]
    private IEnumerable<Item> _003CShow_003Eb__35_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A2E token=0x6015A2E RVA=0x10C4EE0");
    }
}
