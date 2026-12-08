// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003D8F")]
public sealed class HealthTreatmentScreen : EftScreen<HealthTreatmentScreen.HealthTreatmentScreenController, HealthTreatmentScreen>
{
    [Token(Token = "0x2003D90")]
    public sealed class HealthTreatmentScreenController
        : EftScreenManager.EftScreenController<HealthTreatmentScreenController, HealthTreatmentScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003D91")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__24 : IAsyncStateMachine
        {
            [Token(Token = "0x4013DFC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013DFD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4013DFE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public HealthTreatmentScreenController _003C_003E4__this;

            [Token(Token = "0x4013DFF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool moveForward;

            [Token(Token = "0x4013E00")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x4013E01")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<bool> _003C_003Eu__2;

            [Token(Token = "0x601765E")]
            [Address(RVA = "0x17BFA60", Offset = "0x17BE460", VA = "0x1817BFA60", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601765E token=0x601765E RVA=0x17BFA60");
            }

            [Token(Token = "0x601765F")]
            [Address(RVA = "0x17BFF60", Offset = "0x17BE960", VA = "0x1817BFF60", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601765F token=0x601765F RVA=0x17BFF60");
            }
        }

        [Token(Token = "0x4013DF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private Action m_OnShowNextScreen;

        [Token(Token = "0x4013DF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Action<bool> m_OnCloseInProgress;

        [Token(Token = "0x4013DF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly Profile Profile;

        [Token(Token = "0x4013DF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x4013DF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly OfflineHealthController HealthController;

        [Token(Token = "0x4013DF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly ItemUiContext Context;

        [Token(Token = "0x4013DFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly IEftSession Session;

        [Token(Token = "0x4013DFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public readonly Trader Trader;

        [Token(Token = "0x17003B1A")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017655")]
            [Address(RVA = "0xF37650", Offset = "0xF36050", VA = "0x180F37650", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017655 token=0x6017655 RVA=0xF37650"); }
        }

        [Token(Token = "0x17003B1B")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x6017656")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "40")]
            get
            {
                // Reimplemented token=0x06017656 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003B1C")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017657")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017657 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003B1D")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6017658")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017658 token=0x6017658 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003B1E")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017659")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017659 token=0x6017659 RVA=0x90B070"); }
        }

        [Token(Token = "0x140004AC")]
        public event Action OnShowNextScreen
        {
            [Token(Token = "0x6017651")]
            [Address(RVA = "0x17BF1A0", Offset = "0x17BDBA0", VA = "0x1817BF1A0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017651 token=0x6017651 RVA=0x17BF1A0"); }
            [Token(Token = "0x6017652")]
            [Address(RVA = "0x17BF290", Offset = "0x17BDC90", VA = "0x1817BF290")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017652 token=0x6017652 RVA=0x17BF290"); }
        }

        [Token(Token = "0x140004AD")]
        public event Action<bool> OnCloseInProgress
        {
            [Token(Token = "0x6017653")]
            [Address(RVA = "0x17BF380", Offset = "0x17BDD80", VA = "0x1817BF380")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017653 token=0x6017653 RVA=0x17BF380"); }
            [Token(Token = "0x6017654")]
            [Address(RVA = "0x17BF490", Offset = "0x17BDE90", VA = "0x1817BF490")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017654 token=0x6017654 RVA=0x17BF490"); }
        }

        [Token(Token = "0x601765A")]
        [Address(RVA = "0x17BF5A0", Offset = "0x17BDFA0", VA = "0x1817BF5A0")]
        public HealthTreatmentScreenController(
            Profile profile,
            InventoryController inventoryController,
            OfflineHealthController healthController,
            ItemUiContext context,
            IEftSession session
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601765A token=0x601765A RVA=0x17BF5A0");
        }

        [Token(Token = "0x601765B")]
        [Address(RVA = "0x1609C00", Offset = "0x1608600", VA = "0x181609C00")]
        public void ShowNextScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601765B token=0x601765B RVA=0x1609C00");
        }

        [Token(Token = "0x601765C")]
        [Address(RVA = "0x17BF840", Offset = "0x17BE240", VA = "0x1817BF840", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__24))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601765C token=0x601765C RVA=0x17BF840");
        }

        [Token(Token = "0x601765D")]
        [Address(RVA = "0x17BF9E0", Offset = "0x17BE3E0", VA = "0x1817BF9E0")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601765D token=0x601765D RVA=0x17BF9E0");
        }
    }

    [Token(Token = "0x2003D92")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4013E02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HealthTreatmentScreenController controller;

        [Token(Token = "0x4013E03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HealthTreatmentScreen _003C_003E4__this;

        [Token(Token = "0x6017660")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017660 token=0x6017660 RVA=0x6C2000");
        }

        [Token(Token = "0x6017661")]
        [Address(RVA = "0x17BFFD0", Offset = "0x17BE9D0", VA = "0x1817BFFD0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017661 token=0x6017661 RVA=0x17BFFD0");
        }
    }

    [Token(Token = "0x4013DF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private HealthTreatmentServiceView _healthTreatmentView;

    [Token(Token = "0x4013DF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4013DF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x6017647")]
    [Address(RVA = "0x17BE620", Offset = "0x17BD020", VA = "0x1817BE620")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017647 token=0x6017647 RVA=0x17BE620");
    }

    [Token(Token = "0x6017648")]
    [Address(RVA = "0x17BE730", Offset = "0x17BD130", VA = "0x1817BE730")]
    public static bool IsAvailable(Profile profile, OfflineHealthController healthController, Profile.TraderInfo trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017648 token=0x6017648 RVA=0x17BE730");
    }

    [Token(Token = "0x6017649")]
    [Address(RVA = "0x17BEAA0", Offset = "0x17BD4A0", VA = "0x1817BEAA0", Slot = "25")]
    public override void Show(HealthTreatmentScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017649 token=0x6017649 RVA=0x17BEAA0");
    }

    [Token(Token = "0x601764A")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601764A token=0x601764A RVA=0x6C36F0");
    }

    [Token(Token = "0x601764B")]
    [Address(RVA = "0x17BEED0", Offset = "0x17BD8D0", VA = "0x1817BEED0")]
    private void Show(
        Profile profile,
        InventoryController inventoryController,
        OfflineHealthController healthController,
        ItemUiContext uiContext,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601764B token=0x601764B RVA=0x17BEED0");
    }

    [Token(Token = "0x601764C")]
    [Address(RVA = "0x17BF030", Offset = "0x17BDA30", VA = "0x1817BF030")]
    private void SetBlockedStatus(bool blocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601764C token=0x601764C RVA=0x17BF030");
    }

    [Token(Token = "0x601764D")]
    [Address(RVA = "0x17BF0A0", Offset = "0x17BDAA0", VA = "0x1817BF0A0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601764D token=0x601764D RVA=0x17BF0A0");
    }

    [Token(Token = "0x601764E")]
    [Address(RVA = "0x17BF110", Offset = "0x17BDB10", VA = "0x1817BF110")]
    public HealthTreatmentScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601764E token=0x601764E RVA=0x17BF110");
    }

    [Token(Token = "0x601764F")]
    [Address(RVA = "0x1609560", Offset = "0x1607F60", VA = "0x181609560")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601764F token=0x601764F RVA=0x1609560");
    }

    [Token(Token = "0x6017650")]
    [Address(RVA = "0x17BF150", Offset = "0x17BDB50", VA = "0x1817BF150")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017650 token=0x6017650 RVA=0x17BF150");
    }
}
