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
[Token(Token = "0x200271E")]
public class PopperTargets : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200271F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DADC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DADD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<PopperTarget, bool> _003C_003E9__18_0;

        [Token(Token = "0x400DADE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<PopperTarget, bool> _003C_003E9__21_0;

        [Token(Token = "0x600F444")]
        [Address(RVA = "0xE02DB0", Offset = "0xE017B0", VA = "0x180E02DB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F444 token=0x600F444 RVA=0xE02DB0");
        }

        [Token(Token = "0x600F445")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F445 token=0x600F445 RVA=0x6C2000");
        }

        [Token(Token = "0x600F446")]
        [Address(RVA = "0xDE97E0", Offset = "0xDE81E0", VA = "0x180DE97E0")]
        internal bool _003CFoldTasks_003Eb__18_0(PopperTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F446 token=0x600F446 RVA=0xDE97E0");
        }

        [Token(Token = "0x600F447")]
        [Address(RVA = "0xE02E50", Offset = "0xE01850", VA = "0x180E02E50")]
        internal bool _003CUnfoldTasks_003Eb__21_0(PopperTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F447 token=0x600F447 RVA=0xE02E50");
        }
    }

    [Token(Token = "0x2002720")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400DADF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public PopperTargets _003C_003E4__this;

        [Token(Token = "0x400DAE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken token;

        [Token(Token = "0x600F448")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F448 token=0x600F448 RVA=0x6C2000");
        }

        [Token(Token = "0x600F449")]
        [Address(RVA = "0xE02E80", Offset = "0xE01880", VA = "0x180E02E80")]
        internal Task _003CFoldTasks_003Eb__1(PopperTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F449 token=0x600F449 RVA=0xE02E80");
        }
    }

    [Token(Token = "0x2002721")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x400DAE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public PopperTargets _003C_003E4__this;

        [Token(Token = "0x400DAE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken token;

        [Token(Token = "0x600F44A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F44A token=0x600F44A RVA=0x6C2000");
        }

        [Token(Token = "0x600F44B")]
        [Address(RVA = "0xE02EF0", Offset = "0xE018F0", VA = "0x180E02EF0")]
        internal Task _003CUnfoldTasks_003Eb__1(PopperTarget target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F44B token=0x600F44B RVA=0xE02EF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002722")]
    [CompilerGenerated]
    private struct _003CFoldButton_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400DAE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DAE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DAE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperTargets _003C_003E4__this;

        [Token(Token = "0x400DAE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F44C")]
        [Address(RVA = "0xE02F60", Offset = "0xE01960", VA = "0x180E02F60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F44C token=0x600F44C RVA=0xE02F60");
        }

        [Token(Token = "0x600F44D")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F44D token=0x600F44D RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002723")]
    [CompilerGenerated]
    private struct _003CUnfoldButton_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x400DAE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DAE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DAE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PopperTargets _003C_003E4__this;

        [Token(Token = "0x400DAEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F44E")]
        [Address(RVA = "0xE031C0", Offset = "0xE01BC0", VA = "0x180E031C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F44E token=0x600F44E RVA=0xE031C0");
        }

        [Token(Token = "0x600F44F")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F44F token=0x600F44F RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400DAD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _rows;

    [Token(Token = "0x400DAD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [SerializeField]
    private int _cols;

    [Token(Token = "0x400DAD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private PopperTarget[] _targets;

    [Token(Token = "0x400DAD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [Space]
    [SerializeField]
    private AudioSource _foldAudio;

    [Token(Token = "0x400DAD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioSource _unfoldAudio;

    [Token(Token = "0x400DADA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private CancellationTokenSource _cancellationToken;

    [Token(Token = "0x400DADB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<PopperTarget, int> m_OnHitTarget;

    [Token(Token = "0x17002344")]
    public PopperTarget[] Targets
    {
        [Token(Token = "0x600F433")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600F433 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._targets;
        }
    }

    [Token(Token = "0x17002345")]
    public int Cols
    {
        [Token(Token = "0x600F434")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x0600F434 nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cols;
        }
    }

    [Token(Token = "0x140002DD")]
    public event Action<PopperTarget, int> OnHitTarget
    {
        [Token(Token = "0x600F435")]
        [Address(RVA = "0xE01AB0", Offset = "0xE004B0", VA = "0x180E01AB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F435 token=0x600F435 RVA=0xE01AB0"); }
        [Token(Token = "0x600F436")]
        [Address(RVA = "0xE01BC0", Offset = "0xE005C0", VA = "0x180E01BC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F436 token=0x600F436 RVA=0xE01BC0"); }
    }

    [Token(Token = "0x600F437")]
    [Address(RVA = "0xE01CD0", Offset = "0xE006D0", VA = "0x180E01CD0")]
    protected void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F437 token=0x600F437 RVA=0xE01CD0");
    }

    [Token(Token = "0x600F438")]
    [Address(RVA = "0xE01EB0", Offset = "0xE008B0", VA = "0x180E01EB0")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F438 token=0x600F438 RVA=0xE01EB0");
    }

    [Token(Token = "0x600F439")]
    [Address(RVA = "0x851960", Offset = "0x850360", VA = "0x180851960")]
    private void HandleHitTarget(PopperTarget target, int segmentTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F439 token=0x600F439 RVA=0x851960");
    }

    [Token(Token = "0x600F43A")]
    [Address(RVA = "0xE02090", Offset = "0xE00A90", VA = "0x180E02090")]
    public Task Fold(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F43A token=0x600F43A RVA=0xE02090");
    }

    [Token(Token = "0x600F43B")]
    [Address(RVA = "0xE02100", Offset = "0xE00B00", VA = "0x180E02100")]
    public Task Fold(IFoldingTarget target, bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F43B token=0x600F43B RVA=0xE02100");
    }

    [Token(Token = "0x600F43C")]
    [Address(RVA = "0xE02170", Offset = "0xE00B70", VA = "0x180E02170")]
    private Task[] FoldTasks(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F43C token=0x600F43C RVA=0xE02170");
    }

    [Token(Token = "0x600F43D")]
    [Address(RVA = "0xE024E0", Offset = "0xE00EE0", VA = "0x180E024E0")]
    public Task Unfold(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F43D token=0x600F43D RVA=0xE024E0");
    }

    [Token(Token = "0x600F43E")]
    [Address(RVA = "0xE02550", Offset = "0xE00F50", VA = "0x180E02550")]
    public Task Unfold(IFoldingTarget target, bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F43E token=0x600F43E RVA=0xE02550");
    }

    [Token(Token = "0x600F43F")]
    [Address(RVA = "0xE025C0", Offset = "0xE00FC0", VA = "0x180E025C0")]
    private Task[] UnfoldTasks(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F43F token=0x600F43F RVA=0xE025C0");
    }

    [Token(Token = "0x600F440")]
    [Address(RVA = "0xE02930", Offset = "0xE01330", VA = "0x180E02930")]
    private void Cancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F440 token=0x600F440 RVA=0xE02930");
    }

    [Token(Token = "0x600F441")]
    [Address(RVA = "0xE02A30", Offset = "0xE01430", VA = "0x180E02A30")]
    [AsyncStateMachine(typeof(_003CFoldButton_003Ed__23))]
    private void FoldButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F441 token=0x600F441 RVA=0xE02A30");
    }

    [Token(Token = "0x600F442")]
    [Address(RVA = "0xE02BF0", Offset = "0xE015F0", VA = "0x180E02BF0")]
    [AsyncStateMachine(typeof(_003CUnfoldButton_003Ed__24))]
    private void UnfoldButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F442 token=0x600F442 RVA=0xE02BF0");
    }

    [Token(Token = "0x600F443")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PopperTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F443 token=0x600F443 RVA=0x6C3700");
    }
}
