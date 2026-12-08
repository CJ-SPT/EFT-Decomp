// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C25")]
[UsedImplicitly]
public sealed class TransferItemsScreen : EftScreen<TransferItemsScreen.TransferItemsScreenController, TransferItemsScreen>
{
    [Token(Token = "0x2003C26")]
    public sealed class TransferItemsScreenController
        : EftScreenManager.EftScreenController<TransferItemsScreenController, TransferItemsScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003C27")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__11 : IAsyncStateMachine
        {
            [Token(Token = "0x401374A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401374B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x401374C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public TransferItemsScreenController _003C_003E4__this;

            [Token(Token = "0x401374D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool moveForward;

            [Token(Token = "0x401374E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6016E2E")]
            [Address(RVA = "0x17389C0", Offset = "0x17373C0", VA = "0x1817389C0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E2E token=0x6016E2E RVA=0x17389C0");
            }

            [Token(Token = "0x6016E2F")]
            [Address(RVA = "0x1739060", Offset = "0x1737A60", VA = "0x181739060", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E2F token=0x6016E2F RVA=0x1739060");
            }
        }

        [Token(Token = "0x4013744")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly IEnumerable<DialogueChatMessage> Messages;

        [Token(Token = "0x4013745")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x4013746")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x4013747")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly Stash PlayerStash;

        [Token(Token = "0x4013748")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly IEftSession Session;

        [Token(Token = "0x4013749")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly DateTime? ExpirationTime;

        [Token(Token = "0x17003A3E")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016E29")]
            [Address(RVA = "0xF0A9D0", Offset = "0xF093D0", VA = "0x180F0A9D0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E29 token=0x6016E29 RVA=0xF0A9D0"); }
        }

        [Token(Token = "0x17003A3F")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016E2A")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E2A token=0x6016E2A RVA=0x90B070"); }
        }

        [Token(Token = "0x6016E2B")]
        [Address(RVA = "0x17385B0", Offset = "0x1736FB0", VA = "0x1817385B0")]
        public TransferItemsScreenController(
            IEnumerable<DialogueChatMessage> messages,
            IHealthController healthController,
            InventoryController inventoryController,
            Stash playerStash,
            IEftSession session,
            [Optional] DateTime? expirationTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E2B token=0x6016E2B RVA=0x17385B0");
        }

        [Token(Token = "0x6016E2C")]
        [Address(RVA = "0x17387B0", Offset = "0x17371B0", VA = "0x1817387B0", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__11))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E2C token=0x6016E2C RVA=0x17387B0");
        }

        [Token(Token = "0x6016E2D")]
        [Address(RVA = "0x1738940", Offset = "0x1737340", VA = "0x181738940")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E2D token=0x6016E2D RVA=0x1738940");
        }
    }

    [Serializable]
    [Token(Token = "0x2003C28")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401374F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013750")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<DialogueChatMessage, IEnumerable<Item>> _003C_003E9__25_0;

        [Token(Token = "0x4013751")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__25_1;

        [Token(Token = "0x6016E30")]
        [Address(RVA = "0x17390D0", Offset = "0x1737AD0", VA = "0x1817390D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E30 token=0x6016E30 RVA=0x17390D0");
        }

        [Token(Token = "0x6016E31")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E31 token=0x6016E31 RVA=0x6C2000");
        }

        [Token(Token = "0x6016E32")]
        [Address(RVA = "0x1739170", Offset = "0x1737B70", VA = "0x181739170")]
        internal IEnumerable<Item> _003CShow_003Eb__25_0(DialogueChatMessage message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E32 token=0x6016E32 RVA=0x1739170");
        }

        [Token(Token = "0x6016E33")]
        [Address(RVA = "0x17391D0", Offset = "0x1737BD0", VA = "0x1817391D0")]
        internal bool _003CShow_003Eb__25_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E33 token=0x6016E33 RVA=0x17391D0");
        }
    }

    [Token(Token = "0x2003C29")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x4013752")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> taskSource;

        [Token(Token = "0x6016E34")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E34 token=0x6016E34 RVA=0x6C2000");
        }

        [Token(Token = "0x6016E35")]
        [Address(RVA = "0x1739210", Offset = "0x1737C10", VA = "0x181739210")]
        internal void _003CTryCloseScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E35 token=0x6016E35 RVA=0x1739210");
        }

        [Token(Token = "0x6016E36")]
        [Address(RVA = "0x1739280", Offset = "0x1737C80", VA = "0x181739280")]
        internal void _003CTryCloseScreen_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E36 token=0x6016E36 RVA=0x1739280");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C2A")]
    [CompilerGenerated]
    private struct _003CReceiveAll_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x4013753")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013754")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013755")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TransferItemsScreen _003C_003E4__this;

        [Token(Token = "0x4013756")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016E37")]
        [Address(RVA = "0x17392F0", Offset = "0x1737CF0", VA = "0x1817392F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E37 token=0x6016E37 RVA=0x17392F0");
        }

        [Token(Token = "0x6016E38")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E38 token=0x6016E38 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C2B")]
    [CompilerGenerated]
    private struct _003CTransferAllItems_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x4013757")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013758")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013759")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TransferItemsScreen _003C_003E4__this;

        [Token(Token = "0x401375A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x401375B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6016E39")]
        [Address(RVA = "0x1739700", Offset = "0x1738100", VA = "0x181739700", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E39 token=0x6016E39 RVA=0x1739700");
        }

        [Token(Token = "0x6016E3A")]
        [Address(RVA = "0x1739C10", Offset = "0x1738610", VA = "0x181739C10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E3A token=0x6016E3A RVA=0x1739C10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C2C")]
    [CompilerGenerated]
    private struct _003CTryCloseScreen_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x401375C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401375D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x401375E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TransferItemsScreen _003C_003E4__this;

        [Token(Token = "0x401375F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

        [Token(Token = "0x4013760")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6016E3B")]
        [Address(RVA = "0x1739C70", Offset = "0x1738670", VA = "0x181739C70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E3B token=0x6016E3B RVA=0x1739C70");
        }

        [Token(Token = "0x6016E3C")]
        [Address(RVA = "0x173A330", Offset = "0x1738D30", VA = "0x18173A330", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E3C token=0x6016E3C RVA=0x173A330");
        }
    }

    [Token(Token = "0x401372F")]
    private const string PACKAGE_HAS_EXPIRED = "UI/TransferScreen/PackageHasExpired";

    [Token(Token = "0x4013730")]
    private const string TRANSFER_MESSAGE =
        "You still have untransfered items. Are you sure you want to end the transfer? You will be able to return to this process later.";

    [Token(Token = "0x4013731")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SimpleStashPanel _stashPanel;

    [Token(Token = "0x4013732")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GridView _itemsToTransferGridView;

    [Token(Token = "0x4013733")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _closeButton;

    [Token(Token = "0x4013734")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _acceptButton;

    [Token(Token = "0x4013735")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _receiveAllButton;

    [Token(Token = "0x4013736")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _expirationTimePanel;

    [Token(Token = "0x4013737")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TextMeshProUGUI _expirationLabel;

    [Token(Token = "0x4013738")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private BindableState<bool> _isReceivingItems;

    [Token(Token = "0x4013739")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x401373A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private IEnumerable<DialogueChatMessage> _messages;

    [Token(Token = "0x401373B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x401373C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private CompoundItem _lootItem;

    [Token(Token = "0x401373D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private DateTime? _expirationTime;

    [Token(Token = "0x401373E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x401373F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Grid _temporaryGrid;

    [Token(Token = "0x4013740")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Action _unbind;

    [Token(Token = "0x4013741")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private ItemContext _transferContext;

    [Token(Token = "0x4013742")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private ItemContext _stashContext;

    [Token(Token = "0x4013743")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Dictionary<Item, TimeSpan> _itemExpirationTimeDict;

    [Token(Token = "0x6016E1C")]
    [Address(RVA = "0x17364C0", Offset = "0x1734EC0", VA = "0x1817364C0")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E1C token=0x6016E1C RVA=0x17364C0");
    }

    [Token(Token = "0x6016E1D")]
    [Address(RVA = "0x17365D0", Offset = "0x1734FD0", VA = "0x1817365D0")]
    [UsedImplicitly]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E1D token=0x6016E1D RVA=0x17365D0");
    }

    [Token(Token = "0x6016E1E")]
    [Address(RVA = "0x17369C0", Offset = "0x17353C0", VA = "0x1817369C0", Slot = "25")]
    public override void Show(TransferItemsScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E1E token=0x6016E1E RVA=0x17369C0");
    }

    [Token(Token = "0x6016E1F")]
    [Address(RVA = "0x1736A20", Offset = "0x1735420", VA = "0x181736A20")]
    private void Show(
        IEnumerable<DialogueChatMessage> messages,
        IHealthController healthController,
        InventoryController controller,
        Stash playerStash,
        IEftSession session,
        DateTime? expirationTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E1F token=0x6016E1F RVA=0x1736A20");
    }

    [Token(Token = "0x6016E20")]
    [Address(RVA = "0x1737660", Offset = "0x1736060", VA = "0x181737660")]
    private void CollectExpiredItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E20 token=0x6016E20 RVA=0x1737660");
    }

    [Token(Token = "0x6016E21")]
    [Address(RVA = "0x1737B00", Offset = "0x1736500", VA = "0x181737B00")]
    private void ChangeReceivingItemsState(bool isReceiving)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E21 token=0x6016E21 RVA=0x1737B00");
    }

    [Token(Token = "0x6016E22")]
    [Address(RVA = "0x1737B70", Offset = "0x1736570", VA = "0x181737B70")]
    [AsyncStateMachine(typeof(_003CTryCloseScreen_003Ed__28))]
    private Task<bool> TryCloseScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E22 token=0x6016E22 RVA=0x1737B70");
    }

    [Token(Token = "0x6016E23")]
    [Address(RVA = "0x1737CF0", Offset = "0x17366F0", VA = "0x181737CF0")]
    [AsyncStateMachine(typeof(_003CReceiveAll_003Ed__29))]
    private void ReceiveAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E23 token=0x6016E23 RVA=0x1737CF0");
    }

    [Token(Token = "0x6016E24")]
    [Address(RVA = "0x1737EB0", Offset = "0x17368B0", VA = "0x181737EB0")]
    [AsyncStateMachine(typeof(_003CTransferAllItems_003Ed__30))]
    private Task TransferAllItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E24 token=0x6016E24 RVA=0x1737EB0");
    }

    [Token(Token = "0x6016E25")]
    [Address(RVA = "0x1738060", Offset = "0x1736A60", VA = "0x181738060", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E25 token=0x6016E25 RVA=0x1738060");
    }

    [Token(Token = "0x6016E26")]
    [Address(RVA = "0x1738100", Offset = "0x1736B00", VA = "0x181738100", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E26 token=0x6016E26 RVA=0x1738100");
    }

    [Token(Token = "0x6016E27")]
    [Address(RVA = "0x1738350", Offset = "0x1736D50", VA = "0x181738350")]
    public TransferItemsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E27 token=0x6016E27 RVA=0x1738350");
    }

    [Token(Token = "0x6016E28")]
    [Address(RVA = "0x1738560", Offset = "0x1736F60", VA = "0x181738560")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E28 token=0x6016E28 RVA=0x1738560");
    }
}
