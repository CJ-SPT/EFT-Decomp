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

[Token(Token = "0x2002AF0")]
public class ObservedPlayerRecorderHandsController : BaseObservedPlayerHandsController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AF1")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ICommandMessage command;

        [Token(Token = "0x400ED47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerRecorderHandsController _003C_003E4__this;

        [Token(Token = "0x6010C3C")]
        [Address(RVA = "0xFBA130", Offset = "0xFB8B30", VA = "0x180FBA130", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C3C token=0x6010C3C RVA=0xFBA130");
        }

        [Token(Token = "0x6010C3D")]
        [Address(RVA = "0xFBA2C0", Offset = "0xFB8CC0", VA = "0x180FBA2C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C3D token=0x6010C3D RVA=0xFBA2C0");
        }
    }

    [Token(Token = "0x6010C39")]
    [Address(RVA = "0xFB9EA0", Offset = "0xFB88A0", VA = "0x180FB9EA0")]
    public static ObservedPlayerRecorderHandsController CreateInstance(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C39 token=0x6010C39 RVA=0xFB9EA0");
    }

    [Token(Token = "0x6010C3A")]
    [Address(RVA = "0xF89FE0", Offset = "0xF889E0", VA = "0x180F89FE0")]
    private ObservedPlayerRecorderHandsController(BaseAnimationHandsController handsAnimationController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C3A token=0x6010C3A RVA=0xF89FE0");
    }

    [Token(Token = "0x6010C3B")]
    [Address(RVA = "0xFB9F30", Offset = "0xFB8930", VA = "0x180FB9F30", Slot = "7")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__2))]
    public override Task Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C3B token=0x6010C3B RVA=0xFB9F30");
    }
}
