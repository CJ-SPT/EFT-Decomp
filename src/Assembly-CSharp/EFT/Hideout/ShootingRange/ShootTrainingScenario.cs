// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x20026FA")]
public class ShootTrainingScenario : TargetScenario
{
    [Serializable]
    [Token(Token = "0x20026FB")]
    public class Setting
    {
        [Token(Token = "0x400DA31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float Delay;

        [Token(Token = "0x400DA32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public PhaseSetting[] Phases;

        [Token(Token = "0x600F3A7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Setting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A7 token=0x600F3A7 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20026FC")]
    public class PhaseSetting
    {
        [Token(Token = "0x400DA33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float Duration;

        [Token(Token = "0x400DA34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public PopperPhaseTraining.Setting PopperTargets;

        [Token(Token = "0x400DA35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailPhaseTraining.Setting RailTargets;

        [Token(Token = "0x600F3A8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PhaseSetting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A8 token=0x600F3A8 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026FD")]
    [CompilerGenerated]
    private struct _003CComplete_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShootTrainingScenario _003C_003E4__this;

        [Token(Token = "0x400DA39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F3A9")]
        [Address(RVA = "0xDF6CB0", Offset = "0xDF56B0", VA = "0x180DF6CB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A9 token=0x600F3A9 RVA=0xDF6CB0");
        }

        [Token(Token = "0x600F3AA")]
        [Address(RVA = "0xDF70A0", Offset = "0xDF5AA0", VA = "0x180DF70A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3AA token=0x600F3AA RVA=0xDF70A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026FE")]
    [CompilerGenerated]
    private struct _003CCompleteProcess_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShootTrainingScenario _003C_003E4__this;

        [Token(Token = "0x400DA3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F3AB")]
        [Address(RVA = "0xDF7100", Offset = "0xDF5B00", VA = "0x180DF7100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3AB token=0x600F3AB RVA=0xDF7100");
        }

        [Token(Token = "0x600F3AC")]
        [Address(RVA = "0xDF77D0", Offset = "0xDF61D0", VA = "0x180DF77D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3AC token=0x600F3AC RVA=0xDF77D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026FF")]
    [CompilerGenerated]
    private struct _003CResetProcess_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShootTrainingScenario _003C_003E4__this;

        [Token(Token = "0x400DA43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F3AD")]
        [Address(RVA = "0xDF7830", Offset = "0xDF6230", VA = "0x180DF7830", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3AD token=0x600F3AD RVA=0xDF7830");
        }

        [Token(Token = "0x600F3AE")]
        [Address(RVA = "0xDF7F10", Offset = "0xDF6910", VA = "0x180DF7F10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3AE token=0x600F3AE RVA=0xDF7F10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002700")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShootTrainingScenario _003C_003E4__this;

        [Token(Token = "0x400DA48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F3AF")]
        [Address(RVA = "0xDF7F70", Offset = "0xDF6970", VA = "0x180DF7F70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3AF token=0x600F3AF RVA=0xDF7F70");
        }

        [Token(Token = "0x600F3B0")]
        [Address(RVA = "0xDF8370", Offset = "0xDF6D70", VA = "0x180DF8370", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B0 token=0x600F3B0 RVA=0xDF8370");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002701")]
    [CompilerGenerated]
    private struct _003CStartPhases_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TargetScenario[] targetScenarios;

        [Token(Token = "0x400DA4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TargetControl targetControl;

        [Token(Token = "0x400DA4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken token;

        [Token(Token = "0x400DA4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TargetScenario[] _003C_003E7__wrap1;

        [Token(Token = "0x400DA50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x400DA51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F3B1")]
        [Address(RVA = "0xDF83D0", Offset = "0xDF6DD0", VA = "0x180DF83D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B1 token=0x600F3B1 RVA=0xDF83D0");
        }

        [Token(Token = "0x600F3B2")]
        [Address(RVA = "0xDF8730", Offset = "0xDF7130", VA = "0x180DF8730", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B2 token=0x600F3B2 RVA=0xDF8730");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002702")]
    [CompilerGenerated]
    private struct _003CStartProcess_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShootTrainingScenario _003C_003E4__this;

        [Token(Token = "0x400DA55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F3B3")]
        [Address(RVA = "0xDF8790", Offset = "0xDF7190", VA = "0x180DF8790", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B3 token=0x600F3B3 RVA=0xDF8790");
        }

        [Token(Token = "0x600F3B4")]
        [Address(RVA = "0xDF8FE0", Offset = "0xDF79E0", VA = "0x180DF8FE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B4 token=0x600F3B4 RVA=0xDF8FE0");
        }
    }

    [Token(Token = "0x400DA28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private RailTargets _railTargets;

    [Token(Token = "0x400DA29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private PopperTargets _popperTargets;

    [Token(Token = "0x400DA2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Setting _setting;

    [Token(Token = "0x400DA2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private PopperPhaseTraining[] _popperPhasesTraining;

    [Token(Token = "0x400DA2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private RailPhaseTraining[] _railPhasesTraining;

    [Token(Token = "0x400DA2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private RailSpeedPhaseTraining[] _railSpeedPhasesTraining;

    [Token(Token = "0x400DA2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private TargetControl _popperPhasesControl;

    [Token(Token = "0x400DA2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private TargetControl _railPhasesControl;

    [Token(Token = "0x400DA30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private TargetControl _railSpeedPhasesControl;

    [Token(Token = "0x600F397")]
    [Address(RVA = "0xDF5050", Offset = "0xDF3A50", VA = "0x180DF5050")]
    public ShootTrainingScenario(RailTargets railTargets, PopperTargets popperTargets, Setting setting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F397 token=0x600F397 RVA=0xDF5050");
    }

    [Token(Token = "0x600F398")]
    [Address(RVA = "0xDF5950", Offset = "0xDF4350", VA = "0x180DF5950")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F398 token=0x600F398 RVA=0xDF5950");
    }

    [Token(Token = "0x600F399")]
    [Address(RVA = "0xDF5BD0", Offset = "0xDF45D0", VA = "0x180DF5BD0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__11))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F399 token=0x600F399 RVA=0xDF5BD0");
    }

    [Token(Token = "0x600F39A")]
    [Address(RVA = "0xDF5DD0", Offset = "0xDF47D0", VA = "0x180DF5DD0", Slot = "5")]
    [AsyncStateMachine(typeof(_003CComplete_003Ed__12))]
    public override Task Complete(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F39A token=0x600F39A RVA=0xDF5DD0");
    }

    [Token(Token = "0x600F39B")]
    [Address(RVA = "0xDF5FD0", Offset = "0xDF49D0", VA = "0x180DF5FD0", Slot = "6")]
    public override void Cancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F39B token=0x600F39B RVA=0xDF5FD0");
    }

    [Token(Token = "0x600F39C")]
    [Address(RVA = "0xDF6110", Offset = "0xDF4B10", VA = "0x180DF6110")]
    [AsyncStateMachine(typeof(_003CStartProcess_003Ed__14))]
    private Task StartProcess(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F39C token=0x600F39C RVA=0xDF6110");
    }

    [Token(Token = "0x600F39D")]
    [Address(RVA = "0xDF6310", Offset = "0xDF4D10", VA = "0x180DF6310")]
    [AsyncStateMachine(typeof(_003CCompleteProcess_003Ed__15))]
    private Task CompleteProcess(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F39D token=0x600F39D RVA=0xDF6310");
    }

    [Token(Token = "0x600F39E")]
    [Address(RVA = "0xDF6510", Offset = "0xDF4F10", VA = "0x180DF6510")]
    [AsyncStateMachine(typeof(_003CResetProcess_003Ed__16))]
    private Task ResetProcess(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F39E token=0x600F39E RVA=0xDF6510");
    }

    [Token(Token = "0x600F39F")]
    [Address(RVA = "0xDF6710", Offset = "0xDF5110", VA = "0x180DF6710")]
    [AsyncStateMachine(typeof(_003CStartPhases_003Ed__17))]
    private Task StartPhases(TargetControl targetControl, TargetScenario[] targetScenarios, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F39F token=0x600F39F RVA=0xDF6710");
    }

    [Token(Token = "0x600F3A0")]
    [Address(RVA = "0xDF6990", Offset = "0xDF5390", VA = "0x180DF6990")]
    private void CancelPhases(TargetScenario[] targetScenarios)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A0 token=0x600F3A0 RVA=0xDF6990");
    }

    [Token(Token = "0x600F3A1")]
    [Address(RVA = "0xDF6A00", Offset = "0xDF5400", VA = "0x180DF6A00")]
    public int Score()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A1 token=0x600F3A1 RVA=0xDF6A00");
    }

    [Token(Token = "0x600F3A2")]
    [Address(RVA = "0xDF6A40", Offset = "0xDF5440", VA = "0x180DF6A40")]
    private int Score(ITargetScoring[] list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A2 token=0x600F3A2 RVA=0xDF6A40");
    }

    [Token(Token = "0x600F3A3")]
    [Address(RVA = "0xDF6B70", Offset = "0xDF5570", VA = "0x180DF6B70")]
    private void ResetScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A3 token=0x600F3A3 RVA=0xDF6B70");
    }

    [Token(Token = "0x600F3A4")]
    [Address(RVA = "0xDF6BA0", Offset = "0xDF55A0", VA = "0x180DF6BA0")]
    private void ResetScore(ITargetScoring[] list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A4 token=0x600F3A4 RVA=0xDF6BA0");
    }

    [Token(Token = "0x600F3A5")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A5 token=0x600F3A5 RVA=0xDE9710");
    }

    [Token(Token = "0x600F3A6")]
    [Address(RVA = "0xDE9720", Offset = "0xDE8120", VA = "0x180DE9720")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__1(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3A6 token=0x600F3A6 RVA=0xDE9720");
    }
}
