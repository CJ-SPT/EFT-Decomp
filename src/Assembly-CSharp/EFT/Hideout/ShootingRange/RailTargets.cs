// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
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

[Serializable]
[Token(Token = "0x2002729")]
public class RailTargets : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200272A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DB19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DB1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RailTarget, bool> _003C_003E9__31_0;

        [Token(Token = "0x400DB1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<RailTarget, bool> _003C_003E9__34_0;

        [Token(Token = "0x600F4A4")]
        [Address(RVA = "0xE09740", Offset = "0xE08140", VA = "0x180E09740")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A4 token=0x600F4A4 RVA=0xE09740");
        }

        [Token(Token = "0x600F4A5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A5 token=0x600F4A5 RVA=0x6C2000");
        }

        [Token(Token = "0x600F4A6")]
        [Address(RVA = "0xE097E0", Offset = "0xE081E0", VA = "0x180E097E0")]
        internal bool _003CFoldTasks_003Eb__31_0(RailTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A6 token=0x600F4A6 RVA=0xE097E0");
        }

        [Token(Token = "0x600F4A7")]
        [Address(RVA = "0xE09810", Offset = "0xE08210", VA = "0x180E09810")]
        internal bool _003CUnfoldTasks_003Eb__34_0(RailTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A7 token=0x600F4A7 RVA=0xE09810");
        }
    }

    [Token(Token = "0x200272B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x400DB1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RailTargets _003C_003E4__this;

        [Token(Token = "0x400DB1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken token;

        [Token(Token = "0x600F4A8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A8 token=0x600F4A8 RVA=0x6C2000");
        }

        [Token(Token = "0x600F4A9")]
        [Address(RVA = "0xE09840", Offset = "0xE08240", VA = "0x180E09840")]
        internal Task _003CFoldTasks_003Eb__1(RailTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A9 token=0x600F4A9 RVA=0xE09840");
        }
    }

    [Token(Token = "0x200272C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x400DB1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RailTargets _003C_003E4__this;

        [Token(Token = "0x400DB1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken token;

        [Token(Token = "0x600F4AA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4AA token=0x600F4AA RVA=0x6C2000");
        }

        [Token(Token = "0x600F4AB")]
        [Address(RVA = "0xE098B0", Offset = "0xE082B0", VA = "0x180E098B0")]
        internal Task _003CUnfoldTasks_003Eb__1(RailTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4AB token=0x600F4AB RVA=0xE098B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200272D")]
    [CompilerGenerated]
    private struct _003CFoldButton_003Ed__36 : IAsyncStateMachine
    {
        [Token(Token = "0x400DB20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DB21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DB22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RailTargets _003C_003E4__this;

        [Token(Token = "0x400DB23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F4AC")]
        [Address(RVA = "0xE09920", Offset = "0xE08320", VA = "0x180E09920", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4AC token=0x600F4AC RVA=0xE09920");
        }

        [Token(Token = "0x600F4AD")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4AD token=0x600F4AD RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200272E")]
    [CompilerGenerated]
    private struct _003CInspectButton_003Ed__40 : IAsyncStateMachine
    {
        [Token(Token = "0x400DB24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DB25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DB26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RailTargets _003C_003E4__this;

        [Token(Token = "0x400DB27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F4AE")]
        [Address(RVA = "0xE09B80", Offset = "0xE08580", VA = "0x180E09B80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4AE token=0x600F4AE RVA=0xE09B80");
        }

        [Token(Token = "0x600F4AF")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4AF token=0x600F4AF RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200272F")]
    [CompilerGenerated]
    private struct _003CResetButton_003Ed__41 : IAsyncStateMachine
    {
        [Token(Token = "0x400DB28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DB29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DB2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RailTargets _003C_003E4__this;

        [Token(Token = "0x400DB2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F4B0")]
        [Address(RVA = "0xE09DE0", Offset = "0xE087E0", VA = "0x180E09DE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B0 token=0x600F4B0 RVA=0xE09DE0");
        }

        [Token(Token = "0x600F4B1")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B1 token=0x600F4B1 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002730")]
    [CompilerGenerated]
    private struct _003CResetShootingButton_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x400DB2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DB2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DB2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RailTargets _003C_003E4__this;

        [Token(Token = "0x400DB2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F4B2")]
        [Address(RVA = "0xE0A040", Offset = "0xE08A40", VA = "0x180E0A040", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B2 token=0x600F4B2 RVA=0xE0A040");
        }

        [Token(Token = "0x600F4B3")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B3 token=0x600F4B3 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002731")]
    [CompilerGenerated]
    private struct _003CShootingButton_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x400DB30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DB31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DB32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RailTargets _003C_003E4__this;

        [Token(Token = "0x400DB33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F4B4")]
        [Address(RVA = "0xE0A2A0", Offset = "0xE08CA0", VA = "0x180E0A2A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B4 token=0x600F4B4 RVA=0xE0A2A0");
        }

        [Token(Token = "0x600F4B5")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B5 token=0x600F4B5 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002732")]
    [CompilerGenerated]
    private struct _003CUnfoldButton_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x400DB34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DB35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DB36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RailTargets _003C_003E4__this;

        [Token(Token = "0x400DB37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F4B6")]
        [Address(RVA = "0xE0A500", Offset = "0xE08F00", VA = "0x180E0A500", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B6 token=0x600F4B6 RVA=0xE0A500");
        }

        [Token(Token = "0x600F4B7")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B7 token=0x600F4B7 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400DB14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RailTarget[] _targets;

    [Token(Token = "0x400DB15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private AudioSource _foldAudio;

    [Token(Token = "0x400DB16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioSource _unfoldAudio;

    [Token(Token = "0x400DB17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private CancellationTokenSource _cancellationToken;

    [Token(Token = "0x400DB18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<RailTarget, TargetColliderType, int> m_OnHitTarget;

    [Token(Token = "0x1700234A")]
    public RailTarget[] Targets
    {
        [Token(Token = "0x600F47F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600F47F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._targets;
        }
    }

    [Token(Token = "0x140002DF")]
    public event Action<RailTarget, TargetColliderType, int> OnHitTarget
    {
        [Token(Token = "0x600F480")]
        [Address(RVA = "0xE06B40", Offset = "0xE05540", VA = "0x180E06B40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F480 token=0x600F480 RVA=0xE06B40"); }
        [Token(Token = "0x600F481")]
        [Address(RVA = "0xE06C50", Offset = "0xE05650", VA = "0x180E06C50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F481 token=0x600F481 RVA=0xE06C50"); }
    }

    [Token(Token = "0x600F482")]
    [Address(RVA = "0xE06D60", Offset = "0xE05760", VA = "0x180E06D60")]
    protected void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F482 token=0x600F482 RVA=0xE06D60");
    }

    [Token(Token = "0x600F483")]
    [Address(RVA = "0xE07050", Offset = "0xE05A50", VA = "0x180E07050")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F483 token=0x600F483 RVA=0xE07050");
    }

    [Token(Token = "0x600F484")]
    [Address(RVA = "0xE07340", Offset = "0xE05D40", VA = "0x180E07340")]
    private void HandleHitTarget(RailTarget target, TargetColliderType targetColliderType, int segmentTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F484 token=0x600F484 RVA=0xE07340");
    }

    [Token(Token = "0x600F485")]
    [Address(RVA = "0xE07360", Offset = "0xE05D60", VA = "0x180E07360")]
    public Task Shooting(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F485 token=0x600F485 RVA=0xE07360");
    }

    [Token(Token = "0x600F486")]
    [Address(RVA = "0xE073E0", Offset = "0xE05DE0", VA = "0x180E073E0")]
    public Task Shooting(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F486 token=0x600F486 RVA=0xE073E0");
    }

    [Token(Token = "0x600F487")]
    [Address(RVA = "0xE07460", Offset = "0xE05E60", VA = "0x180E07460")]
    private Task[] ShootingTasks(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F487 token=0x600F487 RVA=0xE07460");
    }

    [Token(Token = "0x600F488")]
    [Address(RVA = "0xE07660", Offset = "0xE06060", VA = "0x180E07660")]
    public Task ResetShooting(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F488 token=0x600F488 RVA=0xE07660");
    }

    [Token(Token = "0x600F489")]
    [Address(RVA = "0xE076E0", Offset = "0xE060E0", VA = "0x180E076E0")]
    public Task ResetShooting(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F489 token=0x600F489 RVA=0xE076E0");
    }

    [Token(Token = "0x600F48A")]
    [Address(RVA = "0xE07760", Offset = "0xE06160", VA = "0x180E07760")]
    private Task[] ResetShootingTasks(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F48A token=0x600F48A RVA=0xE07760");
    }

    [Token(Token = "0x600F48B")]
    [Address(RVA = "0xE07960", Offset = "0xE06360", VA = "0x180E07960")]
    public Task Inspect(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F48B token=0x600F48B RVA=0xE07960");
    }

    [Token(Token = "0x600F48C")]
    [Address(RVA = "0xE079E0", Offset = "0xE063E0", VA = "0x180E079E0")]
    public Task Inspect(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F48C token=0x600F48C RVA=0xE079E0");
    }

    [Token(Token = "0x600F48D")]
    [Address(RVA = "0xE07A60", Offset = "0xE06460", VA = "0x180E07A60")]
    private Task[] InspectTasks(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F48D token=0x600F48D RVA=0xE07A60");
    }

    [Token(Token = "0x600F48E")]
    [Address(RVA = "0xE07C60", Offset = "0xE06660", VA = "0x180E07C60")]
    public Task ResetInspect(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F48E token=0x600F48E RVA=0xE07C60");
    }

    [Token(Token = "0x600F48F")]
    [Address(RVA = "0xE07CE0", Offset = "0xE066E0", VA = "0x180E07CE0")]
    public Task ResetInspect(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F48F token=0x600F48F RVA=0xE07CE0");
    }

    [Token(Token = "0x600F490")]
    [Address(RVA = "0xE07D60", Offset = "0xE06760", VA = "0x180E07D60")]
    private Task[] ResetInspectTasks(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F490 token=0x600F490 RVA=0xE07D60");
    }

    [Token(Token = "0x600F491")]
    [Address(RVA = "0xE07F60", Offset = "0xE06960", VA = "0x180E07F60")]
    public Task RestoreInspect(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F491 token=0x600F491 RVA=0xE07F60");
    }

    [Token(Token = "0x600F492")]
    [Address(RVA = "0xE07FE0", Offset = "0xE069E0", VA = "0x180E07FE0")]
    public Task RestoreInspect(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F492 token=0x600F492 RVA=0xE07FE0");
    }

    [Token(Token = "0x600F493")]
    [Address(RVA = "0xE08060", Offset = "0xE06A60", VA = "0x180E08060")]
    private Task[] RestoreInspectTasks(RailTarget[] targets, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F493 token=0x600F493 RVA=0xE08060");
    }

    [Token(Token = "0x600F494")]
    [Address(RVA = "0xE08270", Offset = "0xE06C70", VA = "0x180E08270")]
    public void SetSpeed(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F494 token=0x600F494 RVA=0xE08270");
    }

    [Token(Token = "0x600F495")]
    [Address(RVA = "0xE082D0", Offset = "0xE06CD0", VA = "0x180E082D0")]
    public void SetSpeed(RailTarget[] targets, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F495 token=0x600F495 RVA=0xE082D0");
    }

    [Token(Token = "0x600F496")]
    [Address(RVA = "0xE08320", Offset = "0xE06D20", VA = "0x180E08320")]
    public Task Fold(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F496 token=0x600F496 RVA=0xE08320");
    }

    [Token(Token = "0x600F497")]
    [Address(RVA = "0xE08390", Offset = "0xE06D90", VA = "0x180E08390")]
    public Task Fold(IFoldingTarget target, bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F497 token=0x600F497 RVA=0xE08390");
    }

    [Token(Token = "0x600F498")]
    [Address(RVA = "0xE08400", Offset = "0xE06E00", VA = "0x180E08400")]
    private Task[] FoldTasks(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F498 token=0x600F498 RVA=0xE08400");
    }

    [Token(Token = "0x600F499")]
    [Address(RVA = "0xE08770", Offset = "0xE07170", VA = "0x180E08770")]
    public Task Unfold(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F499 token=0x600F499 RVA=0xE08770");
    }

    [Token(Token = "0x600F49A")]
    [Address(RVA = "0xE087E0", Offset = "0xE071E0", VA = "0x180E087E0")]
    public Task Unfold(IFoldingTarget target, bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F49A token=0x600F49A RVA=0xE087E0");
    }

    [Token(Token = "0x600F49B")]
    [Address(RVA = "0xE08850", Offset = "0xE07250", VA = "0x180E08850")]
    private Task[] UnfoldTasks(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F49B token=0x600F49B RVA=0xE08850");
    }

    [Token(Token = "0x600F49C")]
    [Address(RVA = "0xE08BC0", Offset = "0xE075C0", VA = "0x180E08BC0")]
    private void Cancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F49C token=0x600F49C RVA=0xE08BC0");
    }

    [Token(Token = "0x600F49D")]
    [Address(RVA = "0xE08CC0", Offset = "0xE076C0", VA = "0x180E08CC0")]
    [AsyncStateMachine(typeof(_003CFoldButton_003Ed__36))]
    private void FoldButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F49D token=0x600F49D RVA=0xE08CC0");
    }

    [Token(Token = "0x600F49E")]
    [Address(RVA = "0xE08E80", Offset = "0xE07880", VA = "0x180E08E80")]
    [AsyncStateMachine(typeof(_003CUnfoldButton_003Ed__37))]
    private void UnfoldButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F49E token=0x600F49E RVA=0xE08E80");
    }

    [Token(Token = "0x600F49F")]
    [Address(RVA = "0xE09040", Offset = "0xE07A40", VA = "0x180E09040")]
    [AsyncStateMachine(typeof(_003CShootingButton_003Ed__38))]
    private void ShootingButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F49F token=0x600F49F RVA=0xE09040");
    }

    [Token(Token = "0x600F4A0")]
    [Address(RVA = "0xE09200", Offset = "0xE07C00", VA = "0x180E09200")]
    [AsyncStateMachine(typeof(_003CResetShootingButton_003Ed__39))]
    private void ResetShootingButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A0 token=0x600F4A0 RVA=0xE09200");
    }

    [Token(Token = "0x600F4A1")]
    [Address(RVA = "0xE093C0", Offset = "0xE07DC0", VA = "0x180E093C0")]
    [AsyncStateMachine(typeof(_003CInspectButton_003Ed__40))]
    private void InspectButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A1 token=0x600F4A1 RVA=0xE093C0");
    }

    [Token(Token = "0x600F4A2")]
    [Address(RVA = "0xE09580", Offset = "0xE07F80", VA = "0x180E09580")]
    [AsyncStateMachine(typeof(_003CResetButton_003Ed__41))]
    private void ResetButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A2 token=0x600F4A2 RVA=0xE09580");
    }

    [Token(Token = "0x600F4A3")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public RailTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4A3 token=0x600F4A3 RVA=0x6C3700");
    }
}
