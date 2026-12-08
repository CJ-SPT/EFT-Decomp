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
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x20026E4")]
public class RailPhaseTraining : TargetScenario, ITargetScoring
{
    [Serializable]
    [Token(Token = "0x20026E5")]
    public class Setting
    {
        [Token(Token = "0x400D9C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool Enabled;

        [Token(Token = "0x400D9CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [Space]
        public int Rows;

        [Token(Token = "0x400D9CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [Min(0.1f)]
        public float ShowInterval;

        [Token(Token = "0x400D9CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float HideDelay;

        [Token(Token = "0x400D9CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [Space]
        public RailTarget.MovementSpeed[] Speeds;

        [Token(Token = "0x400D9CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float MinSpeedDuration;

        [Token(Token = "0x400D9CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float MaxSpeedDuration;

        [Token(Token = "0x400D9D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [Space]
        public int HeadShotScore;

        [Token(Token = "0x400D9D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public int FailScore;

        [Token(Token = "0x400D9D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [Space]
        public RowBonusSetting RowBonus;

        [Token(Token = "0x600F366")]
        [Address(RVA = "0xDEF460", Offset = "0xDEDE60", VA = "0x180DEF460")]
        public Setting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F366 token=0x600F366 RVA=0xDEF460");
        }
    }

    [Serializable]
    [Token(Token = "0x20026E6")]
    public class RowBonusSetting
    {
        [Token(Token = "0x400D9D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int Score;

        [Token(Token = "0x400D9D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public int MaxScore;

        [Token(Token = "0x600F367")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RowBonusSetting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F367 token=0x600F367 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026E7")]
    [CompilerGenerated]
    private struct _003CComplete_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D9D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D9D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F368")]
        [Address(RVA = "0xDEF470", Offset = "0xDEDE70", VA = "0x180DEF470", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F368 token=0x600F368 RVA=0xDEF470");
        }

        [Token(Token = "0x600F369")]
        [Address(RVA = "0xDEF740", Offset = "0xDEE140", VA = "0x180DEF740", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F369 token=0x600F369 RVA=0xDEF740");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026E8")]
    [CompilerGenerated]
    private struct _003CCompleteProcess_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D9DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D9DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F36A")]
        [Address(RVA = "0xDEF7A0", Offset = "0xDEE1A0", VA = "0x180DEF7A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F36A token=0x600F36A RVA=0xDEF7A0");
        }

        [Token(Token = "0x600F36B")]
        [Address(RVA = "0xDEFA70", Offset = "0xDEE470", VA = "0x180DEFA70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F36B token=0x600F36B RVA=0xDEFA70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026E9")]
    [CompilerGenerated]
    private struct _003CHandleHitTarget_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RailPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D9E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public RailTarget target;

        [Token(Token = "0x400D9E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int ring;

        [Token(Token = "0x400D9E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public TargetColliderType targetColliderType;

        [Token(Token = "0x400D9E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F36C")]
        [Address(RVA = "0xDEFAD0", Offset = "0xDEE4D0", VA = "0x180DEFAD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F36C token=0x600F36C RVA=0xDEFAD0");
        }

        [Token(Token = "0x600F36D")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F36D token=0x600F36D RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026EA")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D9E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D9EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F36E")]
        [Address(RVA = "0xDEFDF0", Offset = "0xDEE7F0", VA = "0x180DEFDF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F36E token=0x600F36E RVA=0xDEFDF0");
        }

        [Token(Token = "0x600F36F")]
        [Address(RVA = "0xDF01F0", Offset = "0xDEEBF0", VA = "0x180DF01F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F36F token=0x600F36F RVA=0xDF01F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026EB")]
    [CompilerGenerated]
    private struct _003CStartProcess_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D9EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D9EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003Ctimeout_003E5__2;

        [Token(Token = "0x400D9F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F370")]
        [Address(RVA = "0xDF0250", Offset = "0xDEEC50", VA = "0x180DF0250", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F370 token=0x600F370 RVA=0xDF0250");
        }

        [Token(Token = "0x600F371")]
        [Address(RVA = "0xDF09E0", Offset = "0xDEF3E0", VA = "0x180DF09E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F371 token=0x600F371 RVA=0xDF09E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026EC")]
    [CompilerGenerated]
    private struct _003CUnfoldTargetRail_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RailTarget target;

        [Token(Token = "0x400D9F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken token;

        [Token(Token = "0x400D9F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int duration;

        [Token(Token = "0x400D9F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public RailPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D9F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F372")]
        [Address(RVA = "0xDF0A40", Offset = "0xDEF440", VA = "0x180DF0A40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F372 token=0x600F372 RVA=0xDF0A40");
        }

        [Token(Token = "0x600F373")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F373 token=0x600F373 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400D9C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private RailTargets _railTargets;

    [Token(Token = "0x400D9C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Setting _setting;

    [Token(Token = "0x400D9C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _duration;

    [Token(Token = "0x400D9C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private int _score;

    [Token(Token = "0x400D9C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private int _rowBonusScore;

    [Token(Token = "0x600F357")]
    [Address(RVA = "0xDEE2F0", Offset = "0xDECCF0", VA = "0x180DEE2F0")]
    public RailPhaseTraining(RailTargets railTargets, Setting setting, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F357 token=0x600F357 RVA=0xDEE2F0");
    }

    [Token(Token = "0x600F358")]
    [Address(RVA = "0xDEE540", Offset = "0xDECF40", VA = "0x180DEE540")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F358 token=0x600F358 RVA=0xDEE540");
    }

    [Token(Token = "0x600F359")]
    [Address(RVA = "0xDEE6B0", Offset = "0xDED0B0", VA = "0x180DEE6B0")]
    [AsyncStateMachine(typeof(_003CHandleHitTarget_003Ed__7))]
    private void HandleHitTarget(RailTarget target, TargetColliderType targetColliderType, int ring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F359 token=0x600F359 RVA=0xDEE6B0");
    }

    [Token(Token = "0x600F35A")]
    [Address(RVA = "0xDE8640", Offset = "0xDE7040", VA = "0x180DE8640", Slot = "7")]
    public int Score()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F35A token=0x600F35A RVA=0xDE8640");
    }

    [Token(Token = "0x600F35B")]
    [Address(RVA = "0xDE8650", Offset = "0xDE7050", VA = "0x180DE8650", Slot = "8")]
    public void ResetScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F35B token=0x600F35B RVA=0xDE8650");
    }

    [Token(Token = "0x600F35C")]
    [Address(RVA = "0xDEE8F0", Offset = "0xDED2F0", VA = "0x180DEE8F0")]
    private void AddShotScore(TargetColliderType targetColliderType, int shotRing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F35C token=0x600F35C RVA=0xDEE8F0");
    }

    [Token(Token = "0x600F35D")]
    [Address(RVA = "0xDEE930", Offset = "0xDED330", VA = "0x180DEE930")]
    private void AddRowBonusScore(RailTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F35D token=0x600F35D RVA=0xDEE930");
    }

    [Token(Token = "0x600F35E")]
    [Address(RVA = "0xDEE980", Offset = "0xDED380", VA = "0x180DEE980")]
    private void RemoveFailScore(RailTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F35E token=0x600F35E RVA=0xDEE980");
    }

    [Token(Token = "0x600F35F")]
    [Address(RVA = "0xDEE9C0", Offset = "0xDED3C0", VA = "0x180DEE9C0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__13))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F35F token=0x600F35F RVA=0xDEE9C0");
    }

    [Token(Token = "0x600F360")]
    [Address(RVA = "0xDEEBC0", Offset = "0xDED5C0", VA = "0x180DEEBC0", Slot = "5")]
    [AsyncStateMachine(typeof(_003CComplete_003Ed__14))]
    public override Task Complete(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F360 token=0x600F360 RVA=0xDEEBC0");
    }

    [Token(Token = "0x600F361")]
    [Address(RVA = "0xDEEDC0", Offset = "0xDED7C0", VA = "0x180DEEDC0")]
    [AsyncStateMachine(typeof(_003CStartProcess_003Ed__15))]
    private Task StartProcess(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F361 token=0x600F361 RVA=0xDEEDC0");
    }

    [Token(Token = "0x600F362")]
    [Address(RVA = "0xDEEFD0", Offset = "0xDED9D0", VA = "0x180DEEFD0")]
    [AsyncStateMachine(typeof(_003CCompleteProcess_003Ed__16))]
    private Task CompleteProcess(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F362 token=0x600F362 RVA=0xDEEFD0");
    }

    [Token(Token = "0x600F363")]
    [Address(RVA = "0xDEF1D0", Offset = "0xDEDBD0", VA = "0x180DEF1D0")]
    [AsyncStateMachine(typeof(_003CUnfoldTargetRail_003Ed__17))]
    private void UnfoldTargetRail(RailTarget target, int duration, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F363 token=0x600F363 RVA=0xDEF1D0");
    }

    [Token(Token = "0x600F364")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F364 token=0x600F364 RVA=0xDE9710");
    }

    [Token(Token = "0x600F365")]
    [Address(RVA = "0xDE9720", Offset = "0xDE8120", VA = "0x180DE9720")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__1(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F365 token=0x600F365 RVA=0xDE9720");
    }
}
