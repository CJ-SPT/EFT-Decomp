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

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x2002703")]
public class TargetScenario
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002704")]
    [CompilerGenerated]
    private struct _003CComplete_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TargetScenario _003C_003E4__this;

        [Token(Token = "0x600F3BE")]
        [Address(RVA = "0xDF93A0", Offset = "0xDF7DA0", VA = "0x180DF93A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3BE token=0x600F3BE RVA=0xDF93A0");
        }

        [Token(Token = "0x600F3BF")]
        [Address(RVA = "0xDF9470", Offset = "0xDF7E70", VA = "0x180DF9470", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3BF token=0x600F3BF RVA=0xDF9470");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002705")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TargetScenario _003C_003E4__this;

        [Token(Token = "0x600F3C0")]
        [Address(RVA = "0xDF94D0", Offset = "0xDF7ED0", VA = "0x180DF94D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C0 token=0x600F3C0 RVA=0xDF94D0");
        }

        [Token(Token = "0x600F3C1")]
        [Address(RVA = "0xDF95B0", Offset = "0xDF7FB0", VA = "0x180DF95B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3C1 token=0x600F3C1 RVA=0xDF95B0");
        }
    }

    [Token(Token = "0x400DA57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Action _handleStart;

    [Token(Token = "0x400DA58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Action _handleComplete;

    [Token(Token = "0x400DA59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Action _handleCancel;

    [Token(Token = "0x400DA5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private bool _enabled;

    [Token(Token = "0x17002338")]
    public bool Enabled
    {
        [Token(Token = "0x600F3B5")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        get
        {
            // Reimplemented token=0x0600F3B5 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17002339")]
    public bool Disabled
    {
        [Token(Token = "0x600F3B6")]
        [Address(RVA = "0x90B220", Offset = "0x909C20", VA = "0x18090B220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B6 token=0x600F3B6 RVA=0x90B220"); }
    }

    [Token(Token = "0x600F3B7")]
    [Address(RVA = "0xDF9040", Offset = "0xDF7A40", VA = "0x180DF9040", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__8))]
    public virtual Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B7 token=0x600F3B7 RVA=0xDF9040");
    }

    [Token(Token = "0x600F3B8")]
    [Address(RVA = "0xDF91E0", Offset = "0xDF7BE0", VA = "0x180DF91E0", Slot = "5")]
    [AsyncStateMachine(typeof(_003CComplete_003Ed__9))]
    public virtual Task Complete(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B8 token=0x600F3B8 RVA=0xDF91E0");
    }

    [Token(Token = "0x600F3B9")]
    [Address(RVA = "0xDF9380", Offset = "0xDF7D80", VA = "0x180DF9380", Slot = "6")]
    public virtual void Cancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3B9 token=0x600F3B9 RVA=0xDF9380");
    }

    [Token(Token = "0x600F3BA")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public void OnStart(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3BA token=0x600F3BA RVA=0x700780");
    }

    [Token(Token = "0x600F3BB")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public void OnComplete(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3BB token=0x600F3BB RVA=0x759C30");
    }

    [Token(Token = "0x600F3BC")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void OnCancel(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3BC token=0x600F3BC RVA=0x710A20");
    }

    [Token(Token = "0x600F3BD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TargetScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F3BD token=0x600F3BD RVA=0x6C2000");
    }
}
