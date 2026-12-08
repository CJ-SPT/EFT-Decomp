// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20036D6")]
public sealed class BattleUIComponentAnimation : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20036D7")]
    [CompilerGenerated]
    private struct _003CHide_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x40118F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40118F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40118F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattleUIComponentAnimation _003C_003E4__this;

        [Token(Token = "0x40118F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float delaySeconds;

        [Token(Token = "0x40118F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationTokenSource _003CcancellationToken_003E5__2;

        [Token(Token = "0x40118F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40118F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Tween> _003C_003Eu__2;

        [Token(Token = "0x6015002")]
        [Address(RVA = "0x1459130", Offset = "0x1457B30", VA = "0x181459130", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015002 token=0x6015002 RVA=0x1459130");
        }

        [Token(Token = "0x6015003")]
        [Address(RVA = "0x1459680", Offset = "0x1458080", VA = "0x181459680", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015003 token=0x6015003 RVA=0x1459680");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20036D8")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x40118F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40118F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40118FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattleUIComponentAnimation _003C_003E4__this;

        [Token(Token = "0x40118FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float delaySeconds;

        [Token(Token = "0x40118FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool autoHide;

        [Token(Token = "0x40118FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationTokenSource _003CcancellationToken_003E5__2;

        [Token(Token = "0x40118FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40118FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Tween> _003C_003Eu__2;

        [Token(Token = "0x6015004")]
        [Address(RVA = "0x14596E0", Offset = "0x14580E0", VA = "0x1814596E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015004 token=0x6015004 RVA=0x14596E0");
        }

        [Token(Token = "0x6015005")]
        [Address(RVA = "0x1459EB0", Offset = "0x14588B0", VA = "0x181459EB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015005 token=0x6015005 RVA=0x1459EB0");
        }
    }

    [Token(Token = "0x40118ED")]
    public const float VISIBILITY_DURATION = 3f;

    [Token(Token = "0x40118EE")]
    private const float ANIMATION_DURATION = 0.5f;

    [Token(Token = "0x40118EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x40118F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private CancellationTokenSource _animationCancellation;

    [Token(Token = "0x6014FFD")]
    [Address(RVA = "0x1458B80", Offset = "0x1457580", VA = "0x181458B80")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__4))]
    public Task Show(bool autoHide, float delaySeconds = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FFD token=0x6014FFD RVA=0x1458B80");
    }

    [Token(Token = "0x6014FFE")]
    [Address(RVA = "0x1458D70", Offset = "0x1457770", VA = "0x181458D70")]
    [AsyncStateMachine(typeof(_003CHide_003Ed__5))]
    public Task Hide(float delaySeconds = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FFE token=0x6014FFE RVA=0x1458D70");
    }

    [Token(Token = "0x6014FFF")]
    [Address(RVA = "0x1458F40", Offset = "0x1457940", VA = "0x181458F40")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FFF token=0x6014FFF RVA=0x1458F40");
    }

    [Token(Token = "0x6015000")]
    [Address(RVA = "0x1458F70", Offset = "0x1457970", VA = "0x181458F70")]
    public CancellationTokenSource StopAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015000 token=0x6015000 RVA=0x1458F70");
    }

    [Token(Token = "0x6015001")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BattleUIComponentAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015001 token=0x6015001 RVA=0x6C3700");
    }
}
