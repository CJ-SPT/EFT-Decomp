// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002AEE")]
public class ObservedPlayerQuickUseItemController : BaseObservedPlayerHandsController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AEF")]
    [CompilerGenerated]
    private struct _003CSpawn_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerQuickUseItemController _003C_003E4__this;

        [Token(Token = "0x400ED42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float animationSpeed;

        [Token(Token = "0x400ED43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010C37")]
        [Address(RVA = "0xFB9980", Offset = "0xFB8380", VA = "0x180FB9980", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C37 token=0x6010C37 RVA=0xFB9980");
        }

        [Token(Token = "0x6010C38")]
        [Address(RVA = "0xFB9E40", Offset = "0xFB8840", VA = "0x180FB9E40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C38 token=0x6010C38 RVA=0xFB9E40");
        }
    }

    [Token(Token = "0x400ED3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly QuickUseItemAnimationHandsController _specificHandsAnimationController;

    [Token(Token = "0x6010C32")]
    [Address(RVA = "0xFB95D0", Offset = "0xFB7FD0", VA = "0x180FB95D0")]
    public static ObservedPlayerQuickUseItemController CreateInstance(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C32 token=0x6010C32 RVA=0xFB95D0");
    }

    [Token(Token = "0x6010C33")]
    [Address(RVA = "0xFB96B0", Offset = "0xFB80B0", VA = "0x180FB96B0")]
    private ObservedPlayerQuickUseItemController(QuickUseItemAnimationHandsController handsAnimationController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C33 token=0x6010C33 RVA=0xFB96B0");
    }

    [Token(Token = "0x6010C34")]
    [Address(RVA = "0xFB9720", Offset = "0xFB8120", VA = "0x180FB9720", Slot = "4")]
    [AsyncStateMachine(typeof(_003CSpawn_003Ed__3))]
    public override Task Spawn(float animationSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C34 token=0x6010C34 RVA=0xFB9720");
    }

    [Token(Token = "0x6010C35")]
    [Address(RVA = "0xFB98E0", Offset = "0xFB82E0", VA = "0x180FB98E0", Slot = "7")]
    public override Task Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C35 token=0x6010C35 RVA=0xFB98E0");
    }

    [Token(Token = "0x6010C36")]
    [Address(RVA = "0xF89720", Offset = "0xF88120", VA = "0x180F89720")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(float animationSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C36 token=0x6010C36 RVA=0xF89720");
    }
}
