// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024C9")]
public sealed class SetActiveAmbiance : AmbianceObject<bool>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024CA")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x400CFA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CFAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CFAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SetActiveAmbiance _003C_003E4__this;

        [Token(Token = "0x400CFAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x400CFAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E779")]
        [Address(RVA = "0xCE27F0", Offset = "0xCE11F0", VA = "0x180CE27F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E779 token=0x600E779 RVA=0xCE27F0");
        }

        [Token(Token = "0x600E77A")]
        [Address(RVA = "0xCE2CC0", Offset = "0xCE16C0", VA = "0x180CE2CC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E77A token=0x600E77A RVA=0xCE2CC0");
        }
    }

    [Token(Token = "0x600E776")]
    [Address(RVA = "0xCE2380", Offset = "0xCE0D80", VA = "0x180CE2380", Slot = "14")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__0))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E776 token=0x600E776 RVA=0xCE2380");
    }

    [Token(Token = "0x600E777")]
    [Address(RVA = "0xCE2510", Offset = "0xCE0F10", VA = "0x180CE2510")]
    public SetActiveAmbiance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E777 token=0x600E777 RVA=0xCE2510");
    }

    [Token(Token = "0x600E778")]
    [Address(RVA = "0xCE2630", Offset = "0xCE1030", VA = "0x180CE2630")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E778 token=0x600E778 RVA=0xCE2630");
    }
}
