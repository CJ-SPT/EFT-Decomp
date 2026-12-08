// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Map;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x2001EBE")]
public class MatchmakerOperation : Operation
{
    [Serializable]
    [Token(Token = "0x2001EBF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B40D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B40E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RaidPlayer, int> _003C_003E9__43_0;

        [Token(Token = "0x600C6FA")]
        [Address(RVA = "0xA43320", Offset = "0xA41D20", VA = "0x180A43320")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6FA token=0x600C6FA RVA=0xA43320");
        }

        [Token(Token = "0x600C6FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6FB token=0x600C6FB RVA=0x6C2000");
        }

        [Token(Token = "0x600C6FC")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003CReady_003Eb__43_0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6FC token=0x600C6FC RVA=0x9C76D0");
        }
    }

    [Token(Token = "0x2001EC0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0
    {
        [Token(Token = "0x400B40F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B410")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemUiContext itemUiContext;

        [Token(Token = "0x400B411")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerOperation _003C_003E4__this;

        [Token(Token = "0x600C6FD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6FD token=0x600C6FD RVA=0x6C2000");
        }

        [Token(Token = "0x600C6FE")]
        [Address(RVA = "0xA433C0", Offset = "0xA41DC0", VA = "0x180A433C0")]
        internal bool _003CInviteInRaidShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6FE token=0x600C6FE RVA=0xA433C0");
        }
    }

    [Token(Token = "0x2001EC1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x400B412")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchmakerOperation _003C_003E4__this;

        [Token(Token = "0x400B413")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Item specialSlotItem;

        [Token(Token = "0x600C6FF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6FF token=0x600C6FF RVA=0x6C2000");
        }

        [Token(Token = "0x600C700")]
        [Address(RVA = "0xA43480", Offset = "0xA41E80", VA = "0x180A43480")]
        internal bool _003CTrySelectAccessItem_003Eb__0(Item inventoryItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C700 token=0x600C700 RVA=0xA43480");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EC2")]
    [CompilerGenerated]
    private struct _003CInviteInRaidHandlerInternal_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x400B414")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B415")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B416")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerOperation _003C_003E4__this;

        [Token(Token = "0x400B417")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C701")]
        [Address(RVA = "0xA43500", Offset = "0xA41F00", VA = "0x180A43500", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C701 token=0x600C701 RVA=0xA43500");
        }

        [Token(Token = "0x600C702")]
        [Address(RVA = "0xA437F0", Offset = "0xA421F0", VA = "0x180A437F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C702 token=0x600C702 RVA=0xA437F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EC3")]
    [CompilerGenerated]
    private struct _003CInviteInRaidShow_003Ed__42 : IAsyncStateMachine
    {
        [Token(Token = "0x400B418")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B419")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B41A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MatchmakerOperation _003C_003E4__this;

        [Token(Token = "0x400B41B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass42_0 _003C_003E8__1;

        [Token(Token = "0x400B41C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B41D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600C703")]
        [Address(RVA = "0xA43850", Offset = "0xA42250", VA = "0x180A43850", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C703 token=0x600C703 RVA=0xA43850");
        }

        [Token(Token = "0x600C704")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C704 token=0x600C704 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EC4")]
    [CompilerGenerated]
    private struct _003CReady_003Ed__43 : IAsyncStateMachine
    {
        [Token(Token = "0x400B41E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B41F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B420")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerOperation _003C_003E4__this;

        [Token(Token = "0x400B421")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool invokeMatching;

        [Token(Token = "0x400B422")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B423")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x600C705")]
        [Address(RVA = "0xA44080", Offset = "0xA42A80", VA = "0x180A44080", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C705 token=0x600C705 RVA=0xA44080");
        }

        [Token(Token = "0x600C706")]
        [Address(RVA = "0xA45120", Offset = "0xA43B20", VA = "0x180A45120", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C706 token=0x600C706 RVA=0xA45120");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EC5")]
    [CompilerGenerated]
    private struct _003CShowMatchmakerLocationSelection_003Ed__61 : IAsyncStateMachine
    {
        [Token(Token = "0x400B424")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B425")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B426")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerOperation _003C_003E4__this;

        [Token(Token = "0x400B427")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private MatchMakerSelectionLocationScreen.SelectionLocationScreenController _003CselectLocationScreenController_003E5__2;

        [Token(Token = "0x400B428")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C707")]
        [Address(RVA = "0xA45190", Offset = "0xA43B90", VA = "0x180A45190", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C707 token=0x600C707 RVA=0xA45190");
        }

        [Token(Token = "0x600C708")]
        [Address(RVA = "0xA459B0", Offset = "0xA443B0", VA = "0x180A459B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C708 token=0x600C708 RVA=0xA459B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EC6")]
    [CompilerGenerated]
    private struct _003CShowMatchmakerSideSelectionInternal_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x400B429")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B42A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B42B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerOperation _003C_003E4__this;

        [Token(Token = "0x400B42C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C709")]
        [Address(RVA = "0xA45A10", Offset = "0xA44410", VA = "0x180A45A10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C709 token=0x600C709 RVA=0xA45A10");
        }

        [Token(Token = "0x600C70A")]
        [Address(RVA = "0xA45E00", Offset = "0xA44800", VA = "0x180A45E00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C70A token=0x600C70A RVA=0xA45E00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EC7")]
    [CompilerGenerated]
    private struct _003CWaitForMatchmakerInitialization_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x400B42D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B42E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B42F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerOperation _003C_003E4__this;

        [Token(Token = "0x400B430")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int timeoutMs;

        [Token(Token = "0x400B431")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x400B432")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CstartTime_003E5__3;

        [Token(Token = "0x400B433")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C70B")]
        [Address(RVA = "0xA45E60", Offset = "0xA44860", VA = "0x180A45E60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C70B token=0x600C70B RVA=0xA45E60");
        }

        [Token(Token = "0x600C70C")]
        [Address(RVA = "0xA46350", Offset = "0xA44D50", VA = "0x180A46350", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C70C token=0x600C70C RVA=0xA46350");
        }
    }

    [Token(Token = "0x400B3FC")]
    private const string MAP_POINT_PATH = "MapPointConfigs/";

    [Token(Token = "0x400B3FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnReadyToStartMatching;

    [Token(Token = "0x400B3FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x400B3FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private RaidSettings _offlineRaidSettings;

    [Token(Token = "0x400B400")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private IEftSession _session;

    [Token(Token = "0x400B401")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Action _reconnectAction;

    [Token(Token = "0x400B402")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private bool _readyPressed;

    [Token(Token = "0x400B403")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x61")]
    private bool _allowTransitReady;

    [Token(Token = "0x400B404")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly AFKMonitor _afkMonitor;

    [Token(Token = "0x400B405")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private MapPoints _mapPoints;

    [Token(Token = "0x400B406")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly CompositeDisposable _compositeDisposable;

    [Token(Token = "0x400B407")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private CancellationTokenSource _readyCts;

    [Token(Token = "0x400B408")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly OfflineHealthController _healthController;

    [Token(Token = "0x400B409")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private string GroupId__BackingField;

    [Token(Token = "0x400B40A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private EMatchingType MatchingType__BackingField;

    [Token(Token = "0x400B40B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private MatchmakerPlayersController MatchmakerPlayersController__BackingField;

    [Token(Token = "0x400B40C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private OfflineInventoryController InventoryController__BackingField;

    [Token(Token = "0x17001D11")]
    public string GroupId
    {
        [Token(Token = "0x600C6C7")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C6C7 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupId__BackingField;
        }
        [Token(Token = "0x600C6C8")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6C8 token=0x600C6C8 RVA=0x722A40"); }
    }

    [Token(Token = "0x17001D12")]
    public EMatchingType MatchingType
    {
        [Token(Token = "0x600C6C9")]
        [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C6C9 nativeRVA=0xA3E400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MatchingType__BackingField;
        }
        [Token(Token = "0x600C6CA")]
        [Address(RVA = "0xA3E410", Offset = "0xA3CE10", VA = "0x180A3E410")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C6CA nativeRVA=0xA3E410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MatchingType__BackingField = value;
        }
    }

    [Token(Token = "0x17001D13")]
    public MatchmakerPlayersController MatchmakerPlayersController
    {
        [Token(Token = "0x600C6CB")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C6CB nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MatchmakerPlayersController__BackingField;
        }
        [Token(Token = "0x600C6CC")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6CC token=0x600C6CC RVA=0x722B00"); }
    }

    [Token(Token = "0x17001D14")]
    public OfflineInventoryController InventoryController
    {
        [Token(Token = "0x600C6CD")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C6CD nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController__BackingField;
        }
        [Token(Token = "0x600C6CE")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6CE token=0x600C6CE RVA=0x722B60"); }
    }

    [Token(Token = "0x1400024A")]
    public event Action OnReadyToStartMatching
    {
        [Token(Token = "0x600C6C5")]
        [Address(RVA = "0xA3E220", Offset = "0xA3CC20", VA = "0x180A3E220")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6C5 token=0x600C6C5 RVA=0xA3E220"); }
        [Token(Token = "0x600C6C6")]
        [Address(RVA = "0xA3E310", Offset = "0xA3CD10", VA = "0x180A3E310")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6C6 token=0x600C6C6 RVA=0xA3E310"); }
    }

    [Token(Token = "0x600C6CF")]
    [Address(RVA = "0xA3E420", Offset = "0xA3CE20", VA = "0x180A3E420")]
    public MatchmakerOperation(
        IEftSession session,
        RaidSettings raidSettings,
        OfflineInventoryController inventoryController,
        OfflineHealthController healthController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6CF token=0x600C6CF RVA=0xA3E420");
    }

    [Token(Token = "0x600C6D0")]
    [Address(RVA = "0xA3EEC0", Offset = "0xA3D8C0", VA = "0x180A3EEC0")]
    private void OnSocialInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D0 token=0x600C6D0 RVA=0xA3EEC0");
    }

    [Token(Token = "0x600C6D1")]
    [Address(RVA = "0xA3EF90", Offset = "0xA3D990", VA = "0x180A3EF90")]
    public void SetNotificationsEnable(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D1 token=0x600C6D1 RVA=0xA3EF90");
    }

    [Token(Token = "0x600C6D2")]
    [Address(RVA = "0xA3EFF0", Offset = "0xA3D9F0", VA = "0x180A3EFF0")]
    public void ShowMatchmakerSideSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D2 token=0x600C6D2 RVA=0xA3EFF0");
    }

    [Token(Token = "0x600C6D3")]
    [Address(RVA = "0xA3F230", Offset = "0xA3DC30", VA = "0x180A3F230")]
    [AsyncStateMachine(typeof(_003CShowMatchmakerSideSelectionInternal_003Ed__35))]
    private Task ShowMatchmakerSideSelectionInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D3 token=0x600C6D3 RVA=0xA3F230");
    }

    [Token(Token = "0x600C6D4")]
    [Address(RVA = "0xA3F3E0", Offset = "0xA3DDE0", VA = "0x180A3F3E0")]
    public void InviteInRaidHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D4 token=0x600C6D4 RVA=0xA3F3E0");
    }

    [Token(Token = "0x600C6D5")]
    [Address(RVA = "0xA3F620", Offset = "0xA3E020", VA = "0x180A3F620")]
    [AsyncStateMachine(typeof(_003CInviteInRaidHandlerInternal_003Ed__37))]
    private Task InviteInRaidHandlerInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D5 token=0x600C6D5 RVA=0xA3F620");
    }

    [Token(Token = "0x600C6D6")]
    [Address(RVA = "0xA3F7D0", Offset = "0xA3E1D0", VA = "0x180A3F7D0")]
    [AsyncStateMachine(typeof(_003CWaitForMatchmakerInitialization_003Ed__38))]
    private Task<bool> WaitForMatchmakerInitialization(int timeoutMs = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D6 token=0x600C6D6 RVA=0xA3F7D0");
    }

    [Token(Token = "0x600C6D7")]
    [Address(RVA = "0xA3F970", Offset = "0xA3E370", VA = "0x180A3F970")]
    private void OnGroupMatchStartNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D7 token=0x600C6D7 RVA=0xA3F970");
    }

    [Token(Token = "0x600C6D8")]
    [Address(RVA = "0xA3FA40", Offset = "0xA3E440", VA = "0x180A3FA40")]
    public Task<bool> StartTransitMatchingPrepareAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D8 token=0x600C6D8 RVA=0xA3FA40");
    }

    [Token(Token = "0x600C6D9")]
    [Address(RVA = "0xA3FAE0", Offset = "0xA3E4E0", VA = "0x180A3FAE0")]
    private bool CanShowInsuranceScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6D9 token=0x600C6D9 RVA=0xA3FAE0");
    }

    [Token(Token = "0x600C6DA")]
    [Address(RVA = "0xA3FB60", Offset = "0xA3E560", VA = "0x180A3FB60")]
    [AsyncStateMachine(typeof(_003CInviteInRaidShow_003Ed__42))]
    private void InviteInRaidShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6DA token=0x600C6DA RVA=0xA3FB60");
    }

    [Token(Token = "0x600C6DB")]
    [Address(RVA = "0xA3FD30", Offset = "0xA3E730", VA = "0x180A3FD30")]
    [AsyncStateMachine(typeof(_003CReady_003Ed__43))]
    private Task<bool> Ready(bool invokeMatching = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6DB token=0x600C6DB RVA=0xA3FD30");
    }

    [Token(Token = "0x600C6DC")]
    [Address(RVA = "0xA3FED0", Offset = "0xA3E8D0", VA = "0x180A3FED0")]
    private void ShowMatchmakerInsuranceScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6DC token=0x600C6DC RVA=0xA3FED0");
    }

    [Token(Token = "0x600C6DD")]
    [Address(RVA = "0xA40060", Offset = "0xA3EA60", VA = "0x180A40060")]
    private void ShowMatchmakerAcceptScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6DD token=0x600C6DD RVA=0xA40060");
    }

    [Token(Token = "0x600C6DE")]
    [Address(RVA = "0xA404C0", Offset = "0xA3EEC0", VA = "0x180A404C0")]
    private bool NeedUnloadQuestItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6DE token=0x600C6DE RVA=0xA404C0");
    }

    [Token(Token = "0x600C6DF")]
    [Address(RVA = "0xA40530", Offset = "0xA3EF30", VA = "0x180A40530")]
    private bool CoopModeCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6DF token=0x600C6DF RVA=0xA40530");
    }

    [Token(Token = "0x600C6E0")]
    [Address(RVA = "0xA405D0", Offset = "0xA3EFD0", VA = "0x180A405D0")]
    private bool SelectedLocationGroupSizeCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E0 token=0x600C6E0 RVA=0xA405D0");
    }

    [Token(Token = "0x600C6E1")]
    [Address(RVA = "0xA40740", Offset = "0xA3F140", VA = "0x180A40740")]
    private bool CheckScavsForGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E1 token=0x600C6E1 RVA=0xA40740");
    }

    [Token(Token = "0x600C6E2")]
    [Address(RVA = "0xA40950", Offset = "0xA3F350", VA = "0x180A40950")]
    private bool CoopModeCheckForGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E2 token=0x600C6E2 RVA=0xA40950");
    }

    [Token(Token = "0x600C6E3")]
    [Address(RVA = "0xA40A50", Offset = "0xA3F450", VA = "0x180A40A50")]
    private bool LocationKeyCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E3 token=0x600C6E3 RVA=0xA40A50");
    }

    [Token(Token = "0x600C6E4")]
    [Address(RVA = "0xA41170", Offset = "0xA3FB70", VA = "0x180A41170")]
    private static void AddAccessRequirement(Dictionary<string, int> accessKeyCount, string keyTemplateId, int requiredCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E4 token=0x600C6E4 RVA=0xA41170");
    }

    [Token(Token = "0x600C6E5")]
    [Address(RVA = "0xA41240", Offset = "0xA3FC40", VA = "0x180A41240")]
    private void ShowAccessScreen(IReadOnlyDictionary<string, int> accessKeyCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E5 token=0x600C6E5 RVA=0xA41240");
    }

    [Token(Token = "0x600C6E6")]
    [Address(RVA = "0xA41470", Offset = "0xA3FE70", VA = "0x180A41470")]
    private bool TryGetAccessToLocation(
        [NotNull] IReadOnlyDictionary<string, int> accessKeyCount,
        EquipmentSlot? specialSlot,
        out string keyId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E6 token=0x600C6E6 RVA=0xA41470");
    }

    [Token(Token = "0x600C6E7")]
    [Address(RVA = "0xA41650", Offset = "0xA40050", VA = "0x180A41650")]
    private Item TrySelectAccessItem(
        IEnumerable<Item> inventoryItems,
        IReadOnlyDictionary<string, int> accessKeyCount,
        EquipmentSlot? specialSlot
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E7 token=0x600C6E7 RVA=0xA41650");
    }

    [Token(Token = "0x600C6E8")]
    [Address(RVA = "0xA41900", Offset = "0xA40300", VA = "0x180A41900")]
    private bool ItemsRestrictionCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E8 token=0x600C6E8 RVA=0xA41900");
    }

    [Token(Token = "0x600C6E9")]
    [Address(RVA = "0xA41B00", Offset = "0xA40500", VA = "0x180A41B00")]
    private void ShowMatchmakerMapPointsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6E9 token=0x600C6E9 RVA=0xA41B00");
    }

    [Token(Token = "0x600C6EA")]
    [Address(RVA = "0xA41ED0", Offset = "0xA408D0", VA = "0x180A41ED0")]
    private void RefreshMapPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6EA token=0x600C6EA RVA=0xA41ED0");
    }

    [Token(Token = "0x600C6EB")]
    [Address(RVA = "0xA42010", Offset = "0xA40A10", VA = "0x180A42010")]
    private void ShowMatchmakerOfflineRaidScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6EB token=0x600C6EB RVA=0xA42010");
    }

    [Token(Token = "0x600C6EC")]
    [Address(RVA = "0xA42390", Offset = "0xA40D90", VA = "0x180A42390")]
    private void OnReadyPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6EC token=0x600C6EC RVA=0xA42390");
    }

    [Token(Token = "0x600C6ED")]
    [Address(RVA = "0xA42530", Offset = "0xA40F30", VA = "0x180A42530")]
    [AsyncStateMachine(typeof(_003CShowMatchmakerLocationSelection_003Ed__61))]
    private Task ShowMatchmakerLocationSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6ED token=0x600C6ED RVA=0xA42530");
    }

    [Token(Token = "0x600C6EE")]
    [Address(RVA = "0xA426E0", Offset = "0xA410E0", VA = "0x180A426E0")]
    private void ResetReadyState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6EE token=0x600C6EE RVA=0xA426E0");
    }

    [Token(Token = "0x600C6EF")]
    [Address(RVA = "0xA427E0", Offset = "0xA411E0", VA = "0x180A427E0")]
    public void StopAfkMonitor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6EF token=0x600C6EF RVA=0xA427E0");
    }

    [Token(Token = "0x600C6F0")]
    [Address(RVA = "0xA42800", Offset = "0xA41200", VA = "0x180A42800")]
    public void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F0 token=0x600C6F0 RVA=0xA42800");
    }

    [Token(Token = "0x600C6F1")]
    [Address(RVA = "0xA42C30", Offset = "0xA41630", VA = "0x180A42C30")]
    [CompilerGenerated]
    private void _003CShowMatchmakerSideSelectionInternal_003Eb__35_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F1 token=0x600C6F1 RVA=0xA42C30");
    }

    [Token(Token = "0x600C6F2")]
    [Address(RVA = "0xA42E70", Offset = "0xA41870", VA = "0x180A42E70")]
    [CompilerGenerated]
    private void _003CShowMatchmakerInsuranceScreen_003Eb__44_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F2 token=0x600C6F2 RVA=0xA42E70");
    }

    [Token(Token = "0x600C6F3")]
    [Address(RVA = "0xA42F90", Offset = "0xA41990", VA = "0x180A42F90")]
    [CompilerGenerated]
    private void _003CShowMatchmakerAcceptScreen_003Eb__45_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F3 token=0x600C6F3 RVA=0xA42F90");
    }

    [Token(Token = "0x600C6F4")]
    [Address(RVA = "0xA43050", Offset = "0xA41A50", VA = "0x180A43050")]
    [CompilerGenerated]
    private void _003CShowMatchmakerMapPointsScreen_003Eg__ShowNextScreen_007C57_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F4 token=0x600C6F4 RVA=0xA43050");
    }

    [Token(Token = "0x600C6F5")]
    [Address(RVA = "0xA430B0", Offset = "0xA41AB0", VA = "0x180A430B0")]
    [CompilerGenerated]
    private void _003CShowMatchmakerOfflineRaidScreen_003Eb__59_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F5 token=0x600C6F5 RVA=0xA430B0");
    }

    [Token(Token = "0x600C6F6")]
    [Address(RVA = "0xA43170", Offset = "0xA41B70", VA = "0x180A43170")]
    [CompilerGenerated]
    private void _003CShowMatchmakerOfflineRaidScreen_003Eb__59_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F6 token=0x600C6F6 RVA=0xA43170");
    }

    [Token(Token = "0x600C6F7")]
    [Address(RVA = "0xA43210", Offset = "0xA41C10", VA = "0x180A43210")]
    [CompilerGenerated]
    private void _003CShowMatchmakerLocationSelection_003Eg__UpdateSideSettings_007C61_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F7 token=0x600C6F7 RVA=0xA43210");
    }

    [Token(Token = "0x600C6F8")]
    [Address(RVA = "0xA43280", Offset = "0xA41C80", VA = "0x180A43280")]
    [CompilerGenerated]
    private void _003CShowMatchmakerLocationSelection_003Eb__61_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F8 token=0x600C6F8 RVA=0xA43280");
    }

    [Token(Token = "0x600C6F9")]
    [Address(RVA = "0xA432F0", Offset = "0xA41CF0", VA = "0x180A432F0")]
    [CompilerGenerated]
    private void _003CShowMatchmakerLocationSelection_003Eb__61_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6F9 token=0x600C6F9 RVA=0xA432F0");
    }
}
