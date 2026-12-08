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

[Token(Token = "0x20026DD")]
public class PopperTargetStandScenario : TargetScenario
{
    [Serializable]
    [Token(Token = "0x20026DE")]
    public class Setting
    {
        [Token(Token = "0x400D9AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float ResetDelay;

        [Token(Token = "0x600F34B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Setting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F34B token=0x600F34B RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026DF")]
    [CompilerGenerated]
    private struct _003CComplete_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PopperTargetStandScenario _003C_003E4__this;

        [Token(Token = "0x400D9B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D9B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F34C")]
        [Address(RVA = "0xDECBF0", Offset = "0xDEB5F0", VA = "0x180DECBF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F34C token=0x600F34C RVA=0xDECBF0");
        }

        [Token(Token = "0x600F34D")]
        [Address(RVA = "0xDED000", Offset = "0xDEBA00", VA = "0x180DED000", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F34D token=0x600F34D RVA=0xDED000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026E0")]
    [CompilerGenerated]
    private struct _003CHandleHitTarget_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperTargetStandScenario _003C_003E4__this;

        [Token(Token = "0x400D9B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int segmentTarget;

        [Token(Token = "0x400D9B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public PopperTarget target;

        [Token(Token = "0x400D9B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x400D9B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F34E")]
        [Address(RVA = "0xDED060", Offset = "0xDEBA60", VA = "0x180DED060", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F34E token=0x600F34E RVA=0xDED060");
        }

        [Token(Token = "0x600F34F")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F34F token=0x600F34F RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026E1")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PopperTargetStandScenario _003C_003E4__this;

        [Token(Token = "0x400D9BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D9BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F350")]
        [Address(RVA = "0xDED5E0", Offset = "0xDEBFE0", VA = "0x180DED5E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F350 token=0x600F350 RVA=0xDED5E0");
        }

        [Token(Token = "0x600F351")]
        [Address(RVA = "0xDEDC20", Offset = "0xDEC620", VA = "0x180DEDC20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F351 token=0x600F351 RVA=0xDEDC20");
        }
    }

    [Token(Token = "0x400D9A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private PopperTargets _targets;

    [Token(Token = "0x400D9AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Setting _setting;

    [Token(Token = "0x400D9AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private CancellationToken _cancellationToken;

    [Token(Token = "0x600F344")]
    [Address(RVA = "0xDEC3C0", Offset = "0xDEADC0", VA = "0x180DEC3C0")]
    public PopperTargetStandScenario(PopperTargets targets, Setting setting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F344 token=0x600F344 RVA=0xDEC3C0");
    }

    [Token(Token = "0x600F345")]
    [Address(RVA = "0xDEC510", Offset = "0xDEAF10", VA = "0x180DEC510")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F345 token=0x600F345 RVA=0xDEC510");
    }

    [Token(Token = "0x600F346")]
    [Address(RVA = "0xDEC5B0", Offset = "0xDEAFB0", VA = "0x180DEC5B0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__5))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F346 token=0x600F346 RVA=0xDEC5B0");
    }

    [Token(Token = "0x600F347")]
    [Address(RVA = "0xDEC7B0", Offset = "0xDEB1B0", VA = "0x180DEC7B0", Slot = "5")]
    [AsyncStateMachine(typeof(_003CComplete_003Ed__6))]
    public override Task Complete(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F347 token=0x600F347 RVA=0xDEC7B0");
    }

    [Token(Token = "0x600F348")]
    [Address(RVA = "0xDEC9B0", Offset = "0xDEB3B0", VA = "0x180DEC9B0")]
    [AsyncStateMachine(typeof(_003CHandleHitTarget_003Ed__7))]
    private void HandleHitTarget(PopperTarget target, int segmentTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F348 token=0x600F348 RVA=0xDEC9B0");
    }

    [Token(Token = "0x600F349")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F349 token=0x600F349 RVA=0xDE9710");
    }

    [Token(Token = "0x600F34A")]
    [Address(RVA = "0xDE9720", Offset = "0xDE8120", VA = "0x180DE9720")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__1(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F34A token=0x600F34A RVA=0xDE9720");
    }
}
