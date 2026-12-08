// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A07")]
public sealed class PrestigeObtainAnimationState : EftScreenState
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A08")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4012B9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012B9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012B9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PrestigeObtainAnimationState _003C_003E4__this;

        [Token(Token = "0x4012BA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016324")]
        [Address(RVA = "0x15FF540", Offset = "0x15FDF40", VA = "0x1815FF540", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016324 token=0x6016324 RVA=0x15FF540");
        }

        [Token(Token = "0x6016325")]
        [Address(RVA = "0x15FF8C0", Offset = "0x15FE2C0", VA = "0x1815FF8C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016325 token=0x6016325 RVA=0x15FF8C0");
        }
    }

    [Token(Token = "0x4012B99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private PrestigeAnimationPlayer _animationPlayer;

    [Token(Token = "0x4012B9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private string _currentAnimation;

    [Token(Token = "0x4012B9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private int _prestigeLevelToSet;

    [Token(Token = "0x4012B9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private EGameMode _gameMode;

    [Token(Token = "0x17003951")]
    public PrestigeAnimationPlayer AnimationPlayer
    {
        [Token(Token = "0x601631E")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x0601631E nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animationPlayer;
        }
    }

    [Token(Token = "0x601631F")]
    [Address(RVA = "0x15FF350", Offset = "0x15FDD50", VA = "0x1815FF350")]
    public void Init(int prestigeLevelToSet, EGameMode gameMode = EGameMode.Regular)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601631F token=0x601631F RVA=0x15FF350");
    }

    [Token(Token = "0x6016320")]
    [Address(RVA = "0x15FF360", Offset = "0x15FDD60", VA = "0x1815FF360", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__7))]
    public override Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016320 token=0x6016320 RVA=0x15FF360");
    }

    [Token(Token = "0x6016321")]
    [Address(RVA = "0x14BC6A0", Offset = "0x14BB0A0", VA = "0x1814BC6A0")]
    public PrestigeObtainAnimationState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016321 token=0x6016321 RVA=0x14BC6A0");
    }

    [Token(Token = "0x6016322")]
    [Address(RVA = "0x15FF510", Offset = "0x15FDF10", VA = "0x1815FF510")]
    [CompilerGenerated]
    private void _003CShowState_003Eb__7_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016322 token=0x6016322 RVA=0x15FF510");
    }

    [Token(Token = "0x6016323")]
    [Address(RVA = "0x14BC6B0", Offset = "0x14BB0B0", VA = "0x1814BC6B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016323 token=0x6016323 RVA=0x14BC6B0");
    }
}
