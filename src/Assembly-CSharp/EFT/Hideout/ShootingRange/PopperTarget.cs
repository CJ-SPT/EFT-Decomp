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

[Token(Token = "0x200271A")]
[RequireComponent(typeof(FoldingPopperTarget))]
public class PopperTarget : MonoBehaviour, IFoldingTarget
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200271B")]
    [CompilerGenerated]
    private struct _003CFoldButton_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x400DAC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DACA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DACB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperTarget _003C_003E4__this;

        [Token(Token = "0x400DACC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F42D")]
        [Address(RVA = "0xE01330", Offset = "0xDFFD30", VA = "0x180E01330", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F42D token=0x600F42D RVA=0xE01330");
        }

        [Token(Token = "0x600F42E")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F42E token=0x600F42E RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200271C")]
    [CompilerGenerated]
    private struct _003CRockingButton_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x400DACD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DACE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DACF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperTarget _003C_003E4__this;

        [Token(Token = "0x400DAD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F42F")]
        [Address(RVA = "0xE015B0", Offset = "0xDFFFB0", VA = "0x180E015B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F42F token=0x600F42F RVA=0xE015B0");
        }

        [Token(Token = "0x600F430")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F430 token=0x600F430 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200271D")]
    [CompilerGenerated]
    private struct _003CUnfoldButton_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x400DAD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DAD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DAD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperTarget _003C_003E4__this;

        [Token(Token = "0x400DAD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F431")]
        [Address(RVA = "0xE01830", Offset = "0xE00230", VA = "0x180E01830", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F431 token=0x600F431 RVA=0xE01830");
        }

        [Token(Token = "0x600F432")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F432 token=0x600F432 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400DAC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _row;

    [Token(Token = "0x400DAC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private PaperTarget _paperTarget;

    [Token(Token = "0x400DAC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private FoldingPopperTarget _foldingPopperTarget;

    [Token(Token = "0x400DAC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<PopperTarget, int> m_OnHitTarget;

    [Token(Token = "0x400DAC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private CancellationTokenSource _cancellationToken;

    [Token(Token = "0x1700233F")]
    public int Row
    {
        [Token(Token = "0x600F41A")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x0600F41A nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._row;
        }
    }

    [Token(Token = "0x17002340")]
    public bool Unfolded
    {
        [Token(Token = "0x600F41C")]
        [Address(RVA = "0xE00710", Offset = "0xDFF110", VA = "0x180E00710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F41C token=0x600F41C RVA=0xE00710"); }
    }

    [Token(Token = "0x17002341")]
    public bool Folded
    {
        [Token(Token = "0x600F41D")]
        [Address(RVA = "0xE00740", Offset = "0xDFF140", VA = "0x180E00740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F41D token=0x600F41D RVA=0xE00740"); }
    }

    [Token(Token = "0x17002342")]
    public bool Ready
    {
        [Token(Token = "0x600F41E")]
        [Address(RVA = "0xE00710", Offset = "0xDFF110", VA = "0x180E00710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F41E token=0x600F41E RVA=0xE00710"); }
    }

    [Token(Token = "0x17002343")]
    public float ReadyTime
    {
        [Token(Token = "0x600F41F")]
        [Address(RVA = "0xE00770", Offset = "0xDFF170", VA = "0x180E00770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F41F token=0x600F41F RVA=0xE00770"); }
    }

    [Token(Token = "0x140002DC")]
    public event Action<PopperTarget, int> OnHitTarget
    {
        [Token(Token = "0x600F420")]
        [Address(RVA = "0xE007D0", Offset = "0xDFF1D0", VA = "0x180E007D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F420 token=0x600F420 RVA=0xE007D0"); }
        [Token(Token = "0x600F421")]
        [Address(RVA = "0xE008E0", Offset = "0xDFF2E0", VA = "0x180E008E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F421 token=0x600F421 RVA=0xE008E0"); }
    }

    [Token(Token = "0x600F41B")]
    [Address(RVA = "0xE00680", Offset = "0xDFF080", VA = "0x180E00680")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F41B token=0x600F41B RVA=0xE00680");
    }

    [Token(Token = "0x600F422")]
    [Address(RVA = "0xE009F0", Offset = "0xDFF3F0", VA = "0x180E009F0")]
    protected void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F422 token=0x600F422 RVA=0xE009F0");
    }

    [Token(Token = "0x600F423")]
    [Address(RVA = "0xE00B30", Offset = "0xDFF530", VA = "0x180E00B30")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F423 token=0x600F423 RVA=0xE00B30");
    }

    [Token(Token = "0x600F424")]
    [Address(RVA = "0xE00C70", Offset = "0xDFF670", VA = "0x180E00C70")]
    private void HandleHitTarget(TargetColliderType targetColliderType, int segmentTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F424 token=0x600F424 RVA=0xE00C70");
    }

    [Token(Token = "0x600F425")]
    [Address(RVA = "0xE00C90", Offset = "0xDFF690", VA = "0x180E00C90", Slot = "4")]
    public Task Fold(bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F425 token=0x600F425 RVA=0xE00C90");
    }

    [Token(Token = "0x600F426")]
    [Address(RVA = "0xE00CB0", Offset = "0xDFF6B0", VA = "0x180E00CB0", Slot = "5")]
    public Task Unfold(bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F426 token=0x600F426 RVA=0xE00CB0");
    }

    [Token(Token = "0x600F427")]
    [Address(RVA = "0xE00CD0", Offset = "0xDFF6D0", VA = "0x180E00CD0", Slot = "6")]
    public Task Rocking(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F427 token=0x600F427 RVA=0xE00CD0");
    }

    [Token(Token = "0x600F428")]
    [Address(RVA = "0xE00CF0", Offset = "0xDFF6F0", VA = "0x180E00CF0")]
    private void Cancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F428 token=0x600F428 RVA=0xE00CF0");
    }

    [Token(Token = "0x600F429")]
    [Address(RVA = "0xE00DF0", Offset = "0xDFF7F0", VA = "0x180E00DF0")]
    [AsyncStateMachine(typeof(_003CFoldButton_003Ed__25))]
    private void FoldButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F429 token=0x600F429 RVA=0xE00DF0");
    }

    [Token(Token = "0x600F42A")]
    [Address(RVA = "0xE00FB0", Offset = "0xDFF9B0", VA = "0x180E00FB0")]
    [AsyncStateMachine(typeof(_003CUnfoldButton_003Ed__26))]
    private void UnfoldButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F42A token=0x600F42A RVA=0xE00FB0");
    }

    [Token(Token = "0x600F42B")]
    [Address(RVA = "0xE01170", Offset = "0xDFFB70", VA = "0x180E01170")]
    [AsyncStateMachine(typeof(_003CRockingButton_003Ed__27))]
    private void RockingButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F42B token=0x600F42B RVA=0xE01170");
    }

    [Token(Token = "0x600F42C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PopperTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F42C token=0x600F42C RVA=0x6C3700");
    }
}
