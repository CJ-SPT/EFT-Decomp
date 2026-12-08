// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI.Insurance;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E61")]
public sealed class MatchmakerInsuranceScreen
    : MatchmakerEftScreen<MatchmakerInsuranceScreen.InsuranceScreenController, MatchmakerInsuranceScreen>
{
    [Token(Token = "0x2003E62")]
    private enum EInsuranceTab
    {
        [Token(Token = "0x401425F")]
        Insured,

        [Token(Token = "0x4014260")]
        ToInsure,
    }

    [Token(Token = "0x2003E63")]
    public sealed class InsuranceScreenController : EftMatchmakerScreenController<InsuranceScreenController, MatchmakerInsuranceScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003E64")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__14 : IAsyncStateMachine
        {
            [Token(Token = "0x4014265")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4014266")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4014267")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public bool moveForward;

            [Token(Token = "0x4014268")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public InsuranceScreenController _003C_003E4__this;

            [Token(Token = "0x4014269")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x401426A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<bool> _003C_003Eu__2;

            [Token(Token = "0x6017B9A")]
            [Address(RVA = "0x1806140", Offset = "0x1804B40", VA = "0x181806140", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B9A token=0x6017B9A RVA=0x1806140");
            }

            [Token(Token = "0x6017B9B")]
            [Address(RVA = "0x1806630", Offset = "0x1805030", VA = "0x181806630", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B9B token=0x6017B9B RVA=0x1806630");
            }
        }

        [Token(Token = "0x4014261")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x4014262")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x4014263")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly IEftSession Session;

        [Token(Token = "0x4014264")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public readonly QuestController QuestController;

        [Token(Token = "0x17003BE4")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017B92")]
            [Address(RVA = "0xF38F00", Offset = "0xF37900", VA = "0x180F38F00", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B92 token=0x6017B92 RVA=0xF38F00"); }
        }

        [Token(Token = "0x17003BE5")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x6017B93")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B93 token=0x6017B93 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003BE6")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x6017B94")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B94 token=0x6017B94 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003BE7")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017B95")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017B95 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x6017B96")]
        [Address(RVA = "0x1805BB0", Offset = "0x18045B0", VA = "0x181805BB0")]
        public InsuranceScreenController(
            QuestController questController,
            IHealthController healthController,
            InventoryController inventoryController,
            IEftSession session,
            MatchmakerPlayersController matchmakerPlayersController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B96 token=0x6017B96 RVA=0x1805BB0");
        }

        [Token(Token = "0x6017B97")]
        [Address(RVA = "0x1805E40", Offset = "0x1804840", VA = "0x181805E40", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B97 token=0x6017B97 RVA=0x1805E40");
        }

        [Token(Token = "0x6017B98")]
        [Address(RVA = "0x1805F20", Offset = "0x1804920", VA = "0x181805F20", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__14))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B98 token=0x6017B98 RVA=0x1805F20");
        }

        [Token(Token = "0x6017B99")]
        [Address(RVA = "0x18060C0", Offset = "0x1804AC0", VA = "0x1818060C0")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B99 token=0x6017B99 RVA=0x18060C0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003E65")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401426B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401426C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__21_0;

        [Token(Token = "0x6017B9C")]
        [Address(RVA = "0x18066A0", Offset = "0x18050A0", VA = "0x1818066A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B9C token=0x6017B9C RVA=0x18066A0");
        }

        [Token(Token = "0x6017B9D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B9D token=0x6017B9D RVA=0x6C2000");
        }

        [Token(Token = "0x6017B9E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShowMessageWindow_003Eb__21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B9E token=0x6017B9E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003E66")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x401426D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchmakerInsuranceScreen _003C_003E4__this;

        [Token(Token = "0x401426E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public List<InsuredItem> allItemsToInsure;

        [Token(Token = "0x401426F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback _003C_003E9__1;

        [Token(Token = "0x6017B9F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B9F token=0x6017B9F RVA=0x6C2000");
        }

        [Token(Token = "0x6017BA0")]
        [Address(RVA = "0x1806740", Offset = "0x1805140", VA = "0x181806740")]
        internal void _003CInsureItems_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA0 token=0x6017BA0 RVA=0x1806740");
        }

        [Token(Token = "0x6017BA1")]
        [Address(RVA = "0x1806860", Offset = "0x1805260", VA = "0x181806860")]
        internal void _003CInsureItems_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA1 token=0x6017BA1 RVA=0x1806860");
        }
    }

    [Token(Token = "0x4014251")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Tab _insuredTab;

    [Token(Token = "0x4014252")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Tab _toInsureTab;

    [Token(Token = "0x4014253")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private ItemsToInsureScreen _itemsToInsureScreen;

    [Token(Token = "0x4014254")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private InsuredItemsScreen _insuredItemsScreen;

    [Token(Token = "0x4014255")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUIButton _readyButton;

    [Token(Token = "0x4014256")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4014257")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private DefaultUIButton _insureButton;

    [Token(Token = "0x4014258")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4014259")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x401425A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Dictionary<EInsuranceTab, Tab> _tabDictionary;

    [Token(Token = "0x401425B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private TabGroup _tabs;

    [Token(Token = "0x401425C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private IEftSession _session;

    [Token(Token = "0x401425D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x6017B84")]
    [Address(RVA = "0x18043D0", Offset = "0x1802DD0", VA = "0x1818043D0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B84 token=0x6017B84 RVA=0x18043D0");
    }

    [Token(Token = "0x6017B85")]
    [Address(RVA = "0x18049C0", Offset = "0x18033C0", VA = "0x1818049C0", Slot = "25")]
    public override void Show(InsuranceScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B85 token=0x6017B85 RVA=0x18049C0");
    }

    [Token(Token = "0x6017B86")]
    [Address(RVA = "0x1804A50", Offset = "0x1803450", VA = "0x181804A50")]
    private void Show(
        QuestController questController,
        IHealthController healthController,
        InventoryController controller,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B86 token=0x6017B86 RVA=0x1804A50");
    }

    [Token(Token = "0x6017B87")]
    [Address(RVA = "0x18050A0", Offset = "0x1803AA0", VA = "0x1818050A0")]
    private void RaidReadyStatusChanged(RaidPlayer player, bool _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B87 token=0x6017B87 RVA=0x18050A0");
    }

    [Token(Token = "0x6017B88")]
    [Address(RVA = "0x1805190", Offset = "0x1803B90", VA = "0x181805190")]
    private void SetInsureAvailable(bool available)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B88 token=0x6017B88 RVA=0x1805190");
    }

    [Token(Token = "0x6017B89")]
    [Address(RVA = "0x18051C0", Offset = "0x1803BC0", VA = "0x1818051C0")]
    private void InsureItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B89 token=0x6017B89 RVA=0x18051C0");
    }

    [Token(Token = "0x6017B8A")]
    [Address(RVA = "0x18054A0", Offset = "0x1803EA0", VA = "0x1818054A0")]
    private void ShowMessageWindow(Action acceptAction, int itemsToInsureCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B8A token=0x6017B8A RVA=0x18054A0");
    }

    [Token(Token = "0x6017B8B")]
    [Address(RVA = "0x18056D0", Offset = "0x18040D0", VA = "0x1818056D0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B8B token=0x6017B8B RVA=0x18056D0");
    }

    [Token(Token = "0x6017B8C")]
    [Address(RVA = "0x1805760", Offset = "0x1804160", VA = "0x181805760", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B8C token=0x6017B8C RVA=0x1805760");
    }

    [Token(Token = "0x6017B8D")]
    [Address(RVA = "0x1805880", Offset = "0x1804280", VA = "0x181805880")]
    public MatchmakerInsuranceScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B8D token=0x6017B8D RVA=0x1805880");
    }

    [Token(Token = "0x6017B8E")]
    [Address(RVA = "0x18058C0", Offset = "0x18042C0", VA = "0x1818058C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B8E token=0x6017B8E RVA=0x18058C0");
    }

    [Token(Token = "0x6017B8F")]
    [Address(RVA = "0x1805920", Offset = "0x1804320", VA = "0x181805920")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B8F token=0x6017B8F RVA=0x1805920");
    }

    [Token(Token = "0x6017B90")]
    [Address(RVA = "0x1805970", Offset = "0x1804370", VA = "0x181805970")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B90 token=0x6017B90 RVA=0x1805970");
    }

    [Token(Token = "0x6017B91")]
    [Address(RVA = "0x18059D0", Offset = "0x18043D0", VA = "0x1818059D0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B91 token=0x6017B91 RVA=0x18059D0");
    }
}
