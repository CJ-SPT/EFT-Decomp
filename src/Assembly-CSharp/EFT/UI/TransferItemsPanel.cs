// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C22")]
[UsedImplicitly]
public sealed class TransferItemsPanel : UIElement
{
    [Token(Token = "0x2003C23")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x4013727")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InventoryController itemOwner;

        [Token(Token = "0x4013728")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TransferItemsPanel _003C_003E4__this;

        [Token(Token = "0x4013729")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IItemOwner rightController;

        [Token(Token = "0x6016E18")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E18 token=0x6016E18 RVA=0x6C2000");
        }

        [Token(Token = "0x6016E19")]
        [Address(RVA = "0x1735D70", Offset = "0x1734770", VA = "0x181735D70")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E19 token=0x6016E19 RVA=0x1735D70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C24")]
    [CompilerGenerated]
    private struct _003CTryToRemoveAllFromCurrentItem_003Ed__34 : IAsyncStateMachine
    {
        [Token(Token = "0x401372A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401372B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Option> _003C_003Et__builder;

        [Token(Token = "0x401372C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TransferItemsPanel _003C_003E4__this;

        [Token(Token = "0x401372D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool force;

        [Token(Token = "0x401372E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Option> _003C_003Eu__1;

        [Token(Token = "0x6016E1A")]
        [Address(RVA = "0x1735FA0", Offset = "0x17349A0", VA = "0x181735FA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E1A token=0x6016E1A RVA=0x1735FA0");
        }

        [Token(Token = "0x6016E1B")]
        [Address(RVA = "0x1736450", Offset = "0x1734E50", VA = "0x181736450", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E1B token=0x6016E1B RVA=0x1736450");
        }
    }

    [Token(Token = "0x4013712")]
    private const string BTR_CONTAINER_NAME_KEY = "TransferItemsScreen/BtrContainerName";

    [Token(Token = "0x4013713")]
    private const string TRANSFER_SCREEN_ERROR_MOVING_NOTIFICATION = "TransferScreen/ErrorMovingNotification";

    [Token(Token = "0x4013714")]
    private const string TRANSFER_SCREEN_PRICE_MESSAGE = "TransferScreen/PriceMessage";

    [Token(Token = "0x4013715")]
    private const string TRANSFER_SCREEN_NOT_ENOUGH_MONEY = "TransferScreen/NotEnoughMoney";

    [Token(Token = "0x4013716")]
    private const string TRANSFER_SCREEN_NOTHING_TO_TRANSFER = "TransferScreen/NothingToTransfer";

    [Token(Token = "0x4013717")]
    private const string TRANSFER_SCREEN_NOTHING_TO_REMOVE = "TransferScreen/NothingToRemove";

    [Token(Token = "0x4013718")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _containerName;

    [Token(Token = "0x4013719")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _totalPrice;

    [Token(Token = "0x401371A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private SearchableItemView _simplePanel;

    [Token(Token = "0x401371B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GridView _itemsToHandover;

    [Token(Token = "0x401371C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private DefaultUIButton _transferButton;

    [Token(Token = "0x401371D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private DefaultUIButton _cancelButton;

    [Token(Token = "0x401371E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x401371F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Stash _item;

    [Token(Token = "0x4013720")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool _needUpdateCounters;

    [Token(Token = "0x4013721")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Task<Option> _transferTask;

    [Token(Token = "0x4013722")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private TransferItemsController _transferItemsController;

    [Token(Token = "0x4013723")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly BindableEvent _onApplyTransfer;

    [Token(Token = "0x4013724")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private ItemContext ItemContext__BackingField;

    [Token(Token = "0x4013725")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private ItemUiContext ItemUiContext__BackingField;

    [Token(Token = "0x4013726")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private int SumItemsPrice__BackingField;

    [Token(Token = "0x17003A3A")]
    public IBindableEvent OnApplyTransfer
    {
        [Token(Token = "0x6016E07")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E07 token=0x6016E07 RVA=0x722D10"); }
    }

    [Token(Token = "0x17003A3B")]
    private ItemContext ItemContext
    {
        [Token(Token = "0x6016E08")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016E08 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemContext__BackingField;
        }
        [Token(Token = "0x6016E09")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E09 token=0x6016E09 RVA=0x722D80"); }
    }

    [Token(Token = "0x17003A3C")]
    private ItemUiContext ItemUiContext
    {
        [Token(Token = "0x6016E0A")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016E0A nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemUiContext__BackingField;
        }
        [Token(Token = "0x6016E0B")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E0B token=0x6016E0B RVA=0x722DF0"); }
    }

    [Token(Token = "0x17003A3D")]
    public int SumItemsPrice
    {
        [Token(Token = "0x6016E0C")]
        [Address(RVA = "0x729AB0", Offset = "0x7284B0", VA = "0x180729AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016E0C nativeRVA=0x729AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SumItemsPrice__BackingField;
        }
        [Token(Token = "0x6016E0D")]
        [Address(RVA = "0x729AC0", Offset = "0x7284C0", VA = "0x180729AC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016E0D nativeRVA=0x729AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SumItemsPrice__BackingField = value;
        }
    }

    [Token(Token = "0x6016E0E")]
    [Address(RVA = "0x1734BC0", Offset = "0x17335C0", VA = "0x181734BC0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E0E token=0x6016E0E RVA=0x1734BC0");
    }

    [Token(Token = "0x6016E0F")]
    [Address(RVA = "0x1734D70", Offset = "0x1733770", VA = "0x181734D70")]
    private void TransferItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E0F token=0x6016E0F RVA=0x1734D70");
    }

    [Token(Token = "0x6016E10")]
    [Address(RVA = "0x1734E00", Offset = "0x1733800", VA = "0x181734E00")]
    [AsyncStateMachine(typeof(_003CTryToRemoveAllFromCurrentItem_003Ed__34))]
    public Task<Option> TryToRemoveAllFromCurrentItem(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E10 token=0x6016E10 RVA=0x1734E00");
    }

    [Token(Token = "0x6016E11")]
    [Address(RVA = "0x1734F90", Offset = "0x1733990", VA = "0x181734F90")]
    public void Show(
        Stash item,
        ItemContext itemContext,
        InventoryController inventoryController,
        TransferItemsController transferItemsController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E11 token=0x6016E11 RVA=0x1734F90");
    }

    [Token(Token = "0x6016E12")]
    [Address(RVA = "0x17355F0", Offset = "0x1733FF0", VA = "0x1817355F0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E12 token=0x6016E12 RVA=0x17355F0");
    }

    [Token(Token = "0x6016E13")]
    [Address(RVA = "0x1735610", Offset = "0x1734010", VA = "0x181735610")]
    private void UpdateCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E13 token=0x6016E13 RVA=0x1735610");
    }

    [Token(Token = "0x6016E14")]
    [Address(RVA = "0x164EA70", Offset = "0x164D470", VA = "0x18164EA70")]
    private void OwnerUpdateHandler(EventArgs _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E14 token=0x6016E14 RVA=0x164EA70");
    }

    [Token(Token = "0x6016E15")]
    [Address(RVA = "0x1735AE0", Offset = "0x17344E0", VA = "0x181735AE0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E15 token=0x6016E15 RVA=0x1735AE0");
    }

    [Token(Token = "0x6016E16")]
    [Address(RVA = "0x1735C10", Offset = "0x1734610", VA = "0x181735C10")]
    public TransferItemsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E16 token=0x6016E16 RVA=0x1735C10");
    }

    [Token(Token = "0x6016E17")]
    [Address(RVA = "0x1735CB0", Offset = "0x17346B0", VA = "0x181735CB0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__32_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E17 token=0x6016E17 RVA=0x1735CB0");
    }
}
