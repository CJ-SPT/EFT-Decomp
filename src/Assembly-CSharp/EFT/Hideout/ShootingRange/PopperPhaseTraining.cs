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

[Token(Token = "0x20026CF")]
public class PopperPhaseTraining : TargetScenario, ITargetScoring
{
    [Serializable]
    [Token(Token = "0x20026D0")]
    public class Setting
    {
        [Token(Token = "0x400D96B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool Enabled;

        [Token(Token = "0x400D96C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [Space]
        public int Rows;

        [Token(Token = "0x400D96D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int Amount;

        [Token(Token = "0x400D96E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        [Min(0.1f)]
        public float ShowInterval;

        [Token(Token = "0x400D96F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float HideDelay;

        [Token(Token = "0x400D970")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        [Space]
        public int ShotScore;

        [Token(Token = "0x400D971")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int FailScore;

        [Token(Token = "0x400D972")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        [Space]
        public int RowBonus;

        [Token(Token = "0x400D973")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public TimeBonusSetting TimeBonus;

        [Token(Token = "0x600F32A")]
        [Address(RVA = "0xDE9730", Offset = "0xDE8130", VA = "0x180DE9730")]
        public Setting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F32A token=0x600F32A RVA=0xDE9730");
        }
    }

    [Serializable]
    [Token(Token = "0x20026D1")]
    public class TimeBonusSetting
    {
        [Token(Token = "0x400D974")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float Time;

        [Token(Token = "0x400D975")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public int Score;

        [Token(Token = "0x400D976")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int MaxScore;

        [Token(Token = "0x600F32B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TimeBonusSetting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F32B token=0x600F32B RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20026D2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D977")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D978")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<PopperTarget, bool> _003C_003E9__14_0;

        [Token(Token = "0x600F32C")]
        [Address(RVA = "0xDE9740", Offset = "0xDE8140", VA = "0x180DE9740")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F32C token=0x600F32C RVA=0xDE9740");
        }

        [Token(Token = "0x600F32D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F32D token=0x600F32D RVA=0x6C2000");
        }

        [Token(Token = "0x600F32E")]
        [Address(RVA = "0xDE97E0", Offset = "0xDE81E0", VA = "0x180DE97E0")]
        internal bool _003CStart_003Eb__14_0(PopperTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F32E token=0x600F32E RVA=0xDE97E0");
        }
    }

    [Token(Token = "0x20026D3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x400D979")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationToken token;

        [Token(Token = "0x600F32F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F32F token=0x600F32F RVA=0x6C2000");
        }

        [Token(Token = "0x600F330")]
        [Address(RVA = "0xDE9810", Offset = "0xDE8210", VA = "0x180DE9810")]
        internal Task _003CResetTargets_003Eb__0(PopperTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F330 token=0x600F330 RVA=0xDE9810");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026D4")]
    [CompilerGenerated]
    private struct _003CComplete_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x400D97A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D97B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D97C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PopperPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D97D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D97E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F331")]
        [Address(RVA = "0xDE9840", Offset = "0xDE8240", VA = "0x180DE9840", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F331 token=0x600F331 RVA=0xDE9840");
        }

        [Token(Token = "0x600F332")]
        [Address(RVA = "0xDE9B10", Offset = "0xDE8510", VA = "0x180DE9B10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F332 token=0x600F332 RVA=0xDE9B10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026D5")]
    [CompilerGenerated]
    private struct _003CCompleteProcess_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x400D97F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D980")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D981")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PopperPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D982")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D983")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F333")]
        [Address(RVA = "0xDE9B70", Offset = "0xDE8570", VA = "0x180DE9B70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F333 token=0x600F333 RVA=0xDE9B70");
        }

        [Token(Token = "0x600F334")]
        [Address(RVA = "0xDE9E40", Offset = "0xDE8840", VA = "0x180DE9E40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F334 token=0x600F334 RVA=0xDE9E40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026D6")]
    [CompilerGenerated]
    private struct _003CHandleHitTarget_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x400D984")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D985")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D986")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D987")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public PopperTarget target;

        [Token(Token = "0x400D988")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int segmentTarget;

        [Token(Token = "0x400D989")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F335")]
        [Address(RVA = "0xDE9EA0", Offset = "0xDE88A0", VA = "0x180DE9EA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F335 token=0x600F335 RVA=0xDE9EA0");
        }

        [Token(Token = "0x600F336")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F336 token=0x600F336 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026D7")]
    [CompilerGenerated]
    private struct _003CResetTargets_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x400D98A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D98B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D98C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken token;

        [Token(Token = "0x400D98D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperTarget[] prevTargets;

        [Token(Token = "0x400D98E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F337")]
        [Address(RVA = "0xDEA220", Offset = "0xDE8C20", VA = "0x180DEA220", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F337 token=0x600F337 RVA=0xDEA220");
        }

        [Token(Token = "0x600F338")]
        [Address(RVA = "0xDEA5F0", Offset = "0xDE8FF0", VA = "0x180DEA5F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F338 token=0x600F338 RVA=0xDEA5F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026D8")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x400D98F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D990")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D991")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PopperPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D992")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D993")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F339")]
        [Address(RVA = "0xDEA650", Offset = "0xDE9050", VA = "0x180DEA650", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F339 token=0x600F339 RVA=0xDEA650");
        }

        [Token(Token = "0x600F33A")]
        [Address(RVA = "0xDEACF0", Offset = "0xDE96F0", VA = "0x180DEACF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F33A token=0x600F33A RVA=0xDEACF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026D9")]
    [CompilerGenerated]
    private struct _003CStartProcess_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400D994")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D995")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D996")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PopperPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D997")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D998")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public PopperTarget[] prevTargets;

        [Token(Token = "0x400D999")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int[] _003CprevCols_003E5__2;

        [Token(Token = "0x400D99A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _003Ctimeout_003E5__3;

        [Token(Token = "0x400D99B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F33B")]
        [Address(RVA = "0xDEAD50", Offset = "0xDE9750", VA = "0x180DEAD50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F33B token=0x600F33B RVA=0xDEAD50");
        }

        [Token(Token = "0x600F33C")]
        [Address(RVA = "0xDEB7A0", Offset = "0xDEA1A0", VA = "0x180DEB7A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F33C token=0x600F33C RVA=0xDEB7A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026DA")]
    [CompilerGenerated]
    private struct _003CUnfoldTargetPopper_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400D99C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D99D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D99E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperTarget target;

        [Token(Token = "0x400D99F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken token;

        [Token(Token = "0x400D9A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int duration;

        [Token(Token = "0x400D9A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public PopperPhaseTraining _003C_003E4__this;

        [Token(Token = "0x400D9A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F33D")]
        [Address(RVA = "0xDEB800", Offset = "0xDEA200", VA = "0x180DEB800", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F33D token=0x600F33D RVA=0xDEB800");
        }

        [Token(Token = "0x600F33E")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F33E token=0x600F33E RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400D966")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private PopperTargets _popperTargets;

    [Token(Token = "0x400D967")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Setting _setting;

    [Token(Token = "0x400D968")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _duration;

    [Token(Token = "0x400D969")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private int _score;

    [Token(Token = "0x400D96A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private int _timeBonusScore;

    [Token(Token = "0x600F317")]
    [Address(RVA = "0xDE8200", Offset = "0xDE6C00", VA = "0x180DE8200")]
    public PopperPhaseTraining(PopperTargets popperTargets, Setting setting, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F317 token=0x600F317 RVA=0xDE8200");
    }

    [Token(Token = "0x600F318")]
    [Address(RVA = "0xDE8360", Offset = "0xDE6D60", VA = "0x180DE8360")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F318 token=0x600F318 RVA=0xDE8360");
    }

    [Token(Token = "0x600F319")]
    [Address(RVA = "0xDE8400", Offset = "0xDE6E00", VA = "0x180DE8400")]
    [AsyncStateMachine(typeof(_003CHandleHitTarget_003Ed__7))]
    private void HandleHitTarget(PopperTarget target, int segmentTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F319 token=0x600F319 RVA=0xDE8400");
    }

    [Token(Token = "0x600F31A")]
    [Address(RVA = "0xDE8640", Offset = "0xDE7040", VA = "0x180DE8640", Slot = "7")]
    public int Score()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F31A token=0x600F31A RVA=0xDE8640");
    }

    [Token(Token = "0x600F31B")]
    [Address(RVA = "0xDE8650", Offset = "0xDE7050", VA = "0x180DE8650", Slot = "8")]
    public void ResetScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F31B token=0x600F31B RVA=0xDE8650");
    }

    [Token(Token = "0x600F31C")]
    [Address(RVA = "0xDE8660", Offset = "0xDE7060", VA = "0x180DE8660")]
    private void AddShotScore(int segmentTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F31C token=0x600F31C RVA=0xDE8660");
    }

    [Token(Token = "0x600F31D")]
    [Address(RVA = "0xDE8690", Offset = "0xDE7090", VA = "0x180DE8690")]
    private void AddRowBonusScore(PopperTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F31D token=0x600F31D RVA=0xDE8690");
    }

    [Token(Token = "0x600F31E")]
    [Address(RVA = "0xDE86C0", Offset = "0xDE70C0", VA = "0x180DE86C0")]
    private void AddTimeBonusScore(PopperTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F31E token=0x600F31E RVA=0xDE86C0");
    }

    [Token(Token = "0x600F31F")]
    [Address(RVA = "0xDE8770", Offset = "0xDE7170", VA = "0x180DE8770")]
    private void RemoveFailScore(PopperTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F31F token=0x600F31F RVA=0xDE8770");
    }

    [Token(Token = "0x600F320")]
    [Address(RVA = "0xDE87B0", Offset = "0xDE71B0", VA = "0x180DE87B0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__14))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F320 token=0x600F320 RVA=0xDE87B0");
    }

    [Token(Token = "0x600F321")]
    [Address(RVA = "0xDE89B0", Offset = "0xDE73B0", VA = "0x180DE89B0", Slot = "5")]
    [AsyncStateMachine(typeof(_003CComplete_003Ed__15))]
    public override Task Complete(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F321 token=0x600F321 RVA=0xDE89B0");
    }

    [Token(Token = "0x600F322")]
    [Address(RVA = "0xDE8BB0", Offset = "0xDE75B0", VA = "0x180DE8BB0")]
    [AsyncStateMachine(typeof(_003CResetTargets_003Ed__16))]
    private Task ResetTargets(PopperTarget[] prevTargets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F322 token=0x600F322 RVA=0xDE8BB0");
    }

    [Token(Token = "0x600F323")]
    [Address(RVA = "0xDE8DB0", Offset = "0xDE77B0", VA = "0x180DE8DB0")]
    [AsyncStateMachine(typeof(_003CStartProcess_003Ed__17))]
    private Task StartProcess(PopperTarget[] prevTargets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F323 token=0x600F323 RVA=0xDE8DB0");
    }

    [Token(Token = "0x600F324")]
    [Address(RVA = "0xDE9030", Offset = "0xDE7A30", VA = "0x180DE9030")]
    [AsyncStateMachine(typeof(_003CCompleteProcess_003Ed__18))]
    private Task CompleteProcess(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F324 token=0x600F324 RVA=0xDE9030");
    }

    [Token(Token = "0x600F325")]
    [Address(RVA = "0xDE9230", Offset = "0xDE7C30", VA = "0x180DE9230")]
    private int[] RandomRange(int amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F325 token=0x600F325 RVA=0xDE9230");
    }

    [Token(Token = "0x600F326")]
    [Address(RVA = "0xDE9420", Offset = "0xDE7E20", VA = "0x180DE9420")]
    [AsyncStateMachine(typeof(_003CUnfoldTargetPopper_003Ed__20))]
    private void UnfoldTargetPopper(PopperTarget target, int duration, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F326 token=0x600F326 RVA=0xDE9420");
    }

    [Token(Token = "0x600F327")]
    [Address(RVA = "0xDE96B0", Offset = "0xDE80B0", VA = "0x180DE96B0")]
    [CompilerGenerated]
    private int _003CStartProcess_003Eb__17_0(PopperTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F327 token=0x600F327 RVA=0xDE96B0");
    }

    [Token(Token = "0x600F328")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F328 token=0x600F328 RVA=0xDE9710");
    }

    [Token(Token = "0x600F329")]
    [Address(RVA = "0xDE9720", Offset = "0xDE8120", VA = "0x180DE9720")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__1(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F329 token=0x600F329 RVA=0xDE9720");
    }
}
