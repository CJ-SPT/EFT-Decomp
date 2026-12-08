// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI.Insurance;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C1C")]
[UsedImplicitly]
public sealed class TransferItemsInRaidScreen
    : EftScreen<TransferItemsInRaidScreen.TransferItemsInRaidScreenController, TransferItemsInRaidScreen>
{
    [Token(Token = "0x2003C1D")]
    public sealed class TransferItemsInRaidScreenController
        : EftScreenManager.EftScreenController<TransferItemsInRaidScreenController, TransferItemsInRaidScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003C1E")]
        [CompilerGenerated]
        private struct _003CCloseForcedAndReturnToRoot_003Ed__27 : IAsyncStateMachine
        {
            [Token(Token = "0x4013700")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013701")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4013702")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public TransferItemsInRaidScreenController _003C_003E4__this;

            [Token(Token = "0x4013703")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6016DFF")]
            [Address(RVA = "0x1733840", Offset = "0x1732240", VA = "0x181733840", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DFF token=0x6016DFF RVA=0x1733840");
            }

            [Token(Token = "0x6016E00")]
            [Address(RVA = "0x1733D50", Offset = "0x1732750", VA = "0x181733D50", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E00 token=0x6016E00 RVA=0x1733D50");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003C1F")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__26 : IAsyncStateMachine
        {
            [Token(Token = "0x4013704")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013705")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4013706")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public TransferItemsInRaidScreenController _003C_003E4__this;

            [Token(Token = "0x4013707")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool moveForward;

            [Token(Token = "0x4013708")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6016E01")]
            [Address(RVA = "0x1733DB0", Offset = "0x17327B0", VA = "0x181733DB0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E01 token=0x6016E01 RVA=0x1733DB0");
            }

            [Token(Token = "0x6016E02")]
            [Address(RVA = "0x1734200", Offset = "0x1732C00", VA = "0x181734200", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E02 token=0x6016E02 RVA=0x1734200");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003C20")]
        [CompilerGenerated]
        private struct _003CTryToRemoveAllFromCurrentItem_003Ed__28 : IAsyncStateMachine
        {
            [Token(Token = "0x4013709")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401370A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x401370B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public TransferItemsInRaidScreenController _003C_003E4__this;

            [Token(Token = "0x401370C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool forced;

            [Token(Token = "0x401370D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<Option> _003C_003Eu__1;

            [Token(Token = "0x6016E03")]
            [Address(RVA = "0x1734270", Offset = "0x1732C70", VA = "0x181734270", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E03 token=0x6016E03 RVA=0x1734270");
            }

            [Token(Token = "0x6016E04")]
            [Address(RVA = "0x17345B0", Offset = "0x1732FB0", VA = "0x1817345B0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E04 token=0x6016E04 RVA=0x17345B0");
            }
        }

        [Token(Token = "0x40136FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private readonly InsuranceCompany Insurance__BackingField;

        [Token(Token = "0x40136FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private readonly Profile Profile__BackingField;

        [Token(Token = "0x40136FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private readonly InventoryController InventoryController__BackingField;

        [Token(Token = "0x40136FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        [CompilerGenerated]
        private readonly QuestController QuestController__BackingField;

        [Token(Token = "0x40136FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private readonly TransferItemsController TransferController__BackingField;

        [Token(Token = "0x17003A30")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016DF0")]
            [Address(RVA = "0xF1AD60", Offset = "0xF19760", VA = "0x180F1AD60", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DF0 token=0x6016DF0 RVA=0xF1AD60"); }
        }

        [Token(Token = "0x17003A31")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x6016DF1")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DF1 token=0x6016DF1 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003A32")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016DF2")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DF2 token=0x6016DF2 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003A33")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6016DF3")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DF3 token=0x6016DF3 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003A34")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6016DF4")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DF4 token=0x6016DF4 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003A35")]
        public InsuranceCompany Insurance
        {
            [Token(Token = "0x6016DF5")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016DF5 nativeRVA=0x722750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Insurance__BackingField;
            }
        }

        [Token(Token = "0x17003A36")]
        public Profile Profile
        {
            [Token(Token = "0x6016DF6")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016DF6 nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Profile__BackingField;
            }
        }

        [Token(Token = "0x17003A37")]
        public InventoryController InventoryController
        {
            [Token(Token = "0x6016DF7")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016DF7 nativeRVA=0x722830.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.InventoryController__BackingField;
            }
        }

        [Token(Token = "0x17003A38")]
        public QuestController QuestController
        {
            [Token(Token = "0x6016DF8")]
            [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016DF8 nativeRVA=0x6F3AD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.QuestController__BackingField;
            }
        }

        [Token(Token = "0x17003A39")]
        public TransferItemsController TransferController
        {
            [Token(Token = "0x6016DF9")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016DF9 nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.TransferController__BackingField;
            }
        }

        [Token(Token = "0x6016DFA")]
        [Address(RVA = "0x1733100", Offset = "0x1731B00", VA = "0x181733100")]
        public TransferItemsInRaidScreenController(
            Profile profile,
            InventoryController inventoryController,
            QuestController questController,
            InsuranceCompany insurance,
            TransferItemsController transferController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DFA token=0x6016DFA RVA=0x1733100");
        }

        [Token(Token = "0x6016DFB")]
        [Address(RVA = "0x17332F0", Offset = "0x1731CF0", VA = "0x1817332F0", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__26))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DFB token=0x6016DFB RVA=0x17332F0");
        }

        [Token(Token = "0x6016DFC")]
        [Address(RVA = "0x1733480", Offset = "0x1731E80", VA = "0x181733480")]
        [AsyncStateMachine(typeof(_003CCloseForcedAndReturnToRoot_003Ed__27))]
        public Task CloseForcedAndReturnToRoot()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DFC token=0x6016DFC RVA=0x1733480");
        }

        [Token(Token = "0x6016DFD")]
        [Address(RVA = "0x1733630", Offset = "0x1732030", VA = "0x181733630")]
        [AsyncStateMachine(typeof(_003CTryToRemoveAllFromCurrentItem_003Ed__28))]
        private Task<bool> TryToRemoveAllFromCurrentItem(bool forced)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DFD token=0x6016DFD RVA=0x1733630");
        }

        [Token(Token = "0x6016DFE")]
        [Address(RVA = "0x17337C0", Offset = "0x17321C0", VA = "0x1817337C0")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DFE token=0x6016DFE RVA=0x17337C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C21")]
    [CompilerGenerated]
    private struct _003CApplyTransferHandler_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x401370E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401370F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013710")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TransferItemsInRaidScreen _003C_003E4__this;

        [Token(Token = "0x4013711")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Option> _003C_003Eu__1;

        [Token(Token = "0x6016E05")]
        [Address(RVA = "0x1734620", Offset = "0x1733020", VA = "0x181734620", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E05 token=0x6016E05 RVA=0x1734620");
        }

        [Token(Token = "0x6016E06")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E06 token=0x6016E06 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x40136EA")]
    private const string TRANSFER_SCREEN_TRANSFER_SUCCESS = "TransferScreen/TransferSuccess";

    [Token(Token = "0x40136EB")]
    private const string TRANSFER_SCREEN_TRANSFER_FAILED = "TransferScreen/TransferFailed";

    [Token(Token = "0x40136EC")]
    private const string BTR_CAUTION = "TransferScreen/BtrCaution";

    [Token(Token = "0x40136ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private EquipmentTab _equipmentPanel;

    [Token(Token = "0x40136EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ContainersPanel _containersPanel;

    [Token(Token = "0x40136EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TransferItemsPanel _transferItemsPanel;

    [Token(Token = "0x40136F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _closeScreenButton;

    [Token(Token = "0x40136F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x40136F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Profile _profile;

    [Token(Token = "0x40136F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private SkillManager _skills;

    [Token(Token = "0x40136F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x40136F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x40136F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Inventory _inventory;

    [Token(Token = "0x40136F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _purchased;

    [Token(Token = "0x40136F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private QuestController _questController;

    [Token(Token = "0x40136F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private Stash _transferStash;

    [Token(Token = "0x40136FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private TransferItemsController _transferController;

    [Token(Token = "0x6016DE7")]
    [Address(RVA = "0x1731FA0", Offset = "0x17309A0", VA = "0x181731FA0", Slot = "25")]
    public override void Show(TransferItemsInRaidScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DE7 token=0x6016DE7 RVA=0x1731FA0");
    }

    [Token(Token = "0x6016DE8")]
    [Address(RVA = "0x1731FE0", Offset = "0x17309E0", VA = "0x181731FE0")]
    private void Show(
        InventoryController inventoryController,
        QuestController questController,
        Profile profile,
        InsuranceCompany insurance,
        TransferItemsController transferController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DE8 token=0x6016DE8 RVA=0x1731FE0");
    }

    [Token(Token = "0x6016DE9")]
    [Address(RVA = "0x1732AB0", Offset = "0x17314B0", VA = "0x181732AB0")]
    private void OnCautionStateHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DE9 token=0x6016DE9 RVA=0x1732AB0");
    }

    [Token(Token = "0x6016DEA")]
    [Address(RVA = "0x1732B60", Offset = "0x1731560", VA = "0x181732B60")]
    [AsyncStateMachine(typeof(_003CApplyTransferHandler_003Ed__21))]
    private void ApplyTransferHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DEA token=0x6016DEA RVA=0x1732B60");
    }

    [Token(Token = "0x6016DEB")]
    [Address(RVA = "0x1732D20", Offset = "0x1731720", VA = "0x181732D20", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DEB token=0x6016DEB RVA=0x1732D20");
    }

    [Token(Token = "0x6016DEC")]
    [Address(RVA = "0x1732E20", Offset = "0x1731820", VA = "0x181732E20")]
    private void CloseScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DEC token=0x6016DEC RVA=0x1732E20");
    }

    [Token(Token = "0x6016DED")]
    [Address(RVA = "0x1732E70", Offset = "0x1731870", VA = "0x181732E70", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DED token=0x6016DED RVA=0x1732E70");
    }

    [Token(Token = "0x6016DEE")]
    [Address(RVA = "0x1732F70", Offset = "0x1731970", VA = "0x181732F70")]
    public TransferItemsInRaidScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DEE token=0x6016DEE RVA=0x1732F70");
    }

    [Token(Token = "0x6016DEF")]
    [Address(RVA = "0x1732FB0", Offset = "0x17319B0", VA = "0x181732FB0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DEF token=0x6016DEF RVA=0x1732FB0");
    }
}
