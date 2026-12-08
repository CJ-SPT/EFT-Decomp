// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Insurance;
using EFT.UI.Matchmaker;
using EFT.Utilities;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002074")]
internal sealed class EftNetworkGame : CommonNetworkGame<IEftSession, EftGamePlayerOwner, RaidSettings>
{
    [Token(Token = "0x2002075")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400BC1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ReconnectionScreen.ReconnectionScreenController reconnectionScreenController;

        [Token(Token = "0x400BC1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EftNetworkGame _003C_003E4__this;

        [Token(Token = "0x600D11C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D11C token=0x600D11C RVA=0x6C2000");
        }

        [Token(Token = "0x600D11D")]
        [Address(RVA = "0xB22B80", Offset = "0xB21580", VA = "0x180B22B80")]
        internal void _003CNetworkLeaveGame_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D11D token=0x600D11D RVA=0xB22B80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002076")]
    [CompilerGenerated]
    private struct _003CApplyCoopSetting_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x400BC1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BC20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BC21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftNetworkGame _003C_003E4__this;

        [Token(Token = "0x400BC22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<RaidSettings> _003C_003Eu__1;

        [Token(Token = "0x600D11E")]
        [Address(RVA = "0xB22D90", Offset = "0xB21790", VA = "0x180B22D90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D11E token=0x600D11E RVA=0xB22D90");
        }

        [Token(Token = "0x600D11F")]
        [Address(RVA = "0xB231B0", Offset = "0xB21BB0", VA = "0x180B231B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D11F token=0x600D11F RVA=0xB231B0");
        }
    }

    [Token(Token = "0x400BC1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x17001E3A")]
    public bool CoopEnabled
    {
        [Token(Token = "0x600D111")]
        [Address(RVA = "0xB219A0", Offset = "0xB203A0", VA = "0x180B219A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D111 token=0x600D111 RVA=0xB219A0"); }
    }

    [Token(Token = "0x600D110")]
    [Address(RVA = "0xB21840", Offset = "0xB20240", VA = "0x180B21840")]
    public static EftNetworkGame Create(
        IEftSession session,
        ClientGameWorld gameWorld,
        ProfileStatus profileStatus,
        RaidSettings raidSettings,
        Profile savageProfile,
        InsuranceCompany insurance,
        IInputTree inputTree,
        GameUI gameUI,
        ClientMetricsEvents metricsEvents,
        ClientMetricsCollector metricsCollector,
        EUpdateQueue updateQueue,
        TimeSpan sessionTime,
        Action runCallback,
        Callback<ExitStatus, TimeSpan, ClientMetrics> callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D110 token=0x600D110 RVA=0xB21840");
    }

    [Token(Token = "0x600D112")]
    [Address(RVA = "0xB219B0", Offset = "0xB203B0", VA = "0x180B219B0", Slot = "92")]
    protected override EftGamePlayerOwner PlayerOwnerFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D112 token=0x600D112 RVA=0xB219B0");
    }

    [Token(Token = "0x600D113")]
    [Address(RVA = "0xB21B00", Offset = "0xB20500", VA = "0x180B21B00", Slot = "104")]
    protected override void CloseScreensForced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D113 token=0x600D113 RVA=0xB21B00");
    }

    [Token(Token = "0x600D114")]
    [Address(RVA = "0xB21B50", Offset = "0xB20550", VA = "0x180B21B50", Slot = "93")]
    protected override void NetworkLeaveGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D114 token=0x600D114 RVA=0xB21B50");
    }

    [Token(Token = "0x600D115")]
    [Address(RVA = "0xB21E60", Offset = "0xB20860", VA = "0x180B21E60", Slot = "85")]
    protected override void ShowFinalCountdownScreen(int seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D115 token=0x600D115 RVA=0xB21E60");
    }

    [Token(Token = "0x600D116")]
    [Address(RVA = "0xB22000", Offset = "0xB20A00", VA = "0x180B22000", Slot = "88")]
    public override void GameStarted(float pastTime, int sessionSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D116 token=0x600D116 RVA=0xB22000");
    }

    [Token(Token = "0x600D117")]
    [Address(RVA = "0xB22350", Offset = "0xB20D50", VA = "0x180B22350", Slot = "78")]
    [AsyncStateMachine(typeof(_003CApplyCoopSetting_003Ed__9))]
    protected override Task ApplyCoopSetting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D117 token=0x600D117 RVA=0xB22350");
    }

    [Token(Token = "0x600D118")]
    [Address(RVA = "0xB22500", Offset = "0xB20F00", VA = "0x180B22500", Slot = "22")]
    protected override void SetMatchmakerStatus(EMatchingStage stage, [Optional] float? progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D118 token=0x600D118 RVA=0xB22500");
    }

    [Token(Token = "0x600D119")]
    [Address(RVA = "0xB22520", Offset = "0xB20F20", VA = "0x180B22520", Slot = "81")]
    protected override void ModifyMetabolism(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D119 token=0x600D119 RVA=0xB22520");
    }

    [Token(Token = "0x600D11A")]
    [Address(RVA = "0xB225A0", Offset = "0xB20FA0", VA = "0x180B225A0")]
    private void ModifyWeather()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D11A token=0x600D11A RVA=0xB225A0");
    }

    [Token(Token = "0x600D11B")]
    [Address(RVA = "0xB22B30", Offset = "0xB21530", VA = "0x180B22B30")]
    public EftNetworkGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D11B token=0x600D11B RVA=0xB22B30");
    }
}
