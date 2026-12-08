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

[Token(Token = "0x2002AEC")]
public class ObservedPlayerMedsController : BaseObservedPlayerHandsController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AED")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x6010C30")]
        [Address(RVA = "0xFB94D0", Offset = "0xFB7ED0", VA = "0x180FB94D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C30 token=0x6010C30 RVA=0xFB94D0");
        }

        [Token(Token = "0x6010C31")]
        [Address(RVA = "0xFB9570", Offset = "0xFB7F70", VA = "0x180FB9570", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C31 token=0x6010C31 RVA=0xFB9570");
        }
    }

    [Token(Token = "0x6010C2D")]
    [Address(RVA = "0xFB9310", Offset = "0xFB7D10", VA = "0x180FB9310")]
    public static ObservedPlayerMedsController CreateInstance(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C2D token=0x6010C2D RVA=0xFB9310");
    }

    [Token(Token = "0x6010C2E")]
    [Address(RVA = "0xF89FE0", Offset = "0xF889E0", VA = "0x180F89FE0")]
    private ObservedPlayerMedsController(BaseAnimationHandsController handsAnimationController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C2E token=0x6010C2E RVA=0xF89FE0");
    }

    [Token(Token = "0x6010C2F")]
    [Address(RVA = "0xFB93A0", Offset = "0xFB7DA0", VA = "0x180FB93A0", Slot = "7")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__2))]
    public override Task Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C2F token=0x6010C2F RVA=0xFB93A0");
    }
}
