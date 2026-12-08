// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x200343E")]
public class TraderAnimationController : ITraderAnimationController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200343F")]
    [CompilerGenerated]
    private struct _003CExecuteDialogOption_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010B59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CombinedAnimationData animationData;

        [Token(Token = "0x4010B5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TraderAnimationController _003C_003E4__this;

        [Token(Token = "0x4010B5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D12")]
        [Address(RVA = "0x12A2040", Offset = "0x12A0A40", VA = "0x1812A2040", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D12 token=0x6013D12 RVA=0x12A2040");
        }

        [Token(Token = "0x6013D13")]
        [Address(RVA = "0x12A23C0", Offset = "0x12A0DC0", VA = "0x1812A23C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D13 token=0x6013D13 RVA=0x12A23C0");
        }
    }

    [Token(Token = "0x4010B55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly NPCObject Animator__BackingField;

    [Token(Token = "0x4010B56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly ClientDialogController ClientDialogController__BackingField;

    [Token(Token = "0x170033ED")]
    public NPCObject Animator
    {
        [Token(Token = "0x6013D0E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013D0E nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Animator__BackingField;
        }
    }

    [Token(Token = "0x170033EE")]
    public ClientDialogController ClientDialogController
    {
        [Token(Token = "0x6013D0F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013D0F nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClientDialogController__BackingField;
        }
    }

    [Token(Token = "0x6013D0D")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public TraderAnimationController(NPCObject npc, ClientDialogController dialogController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D0D token=0x6013D0D RVA=0x6FF8D0");
    }

    [Token(Token = "0x6013D10")]
    [Address(RVA = "0x12A1DB0", Offset = "0x12A07B0", VA = "0x1812A1DB0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CExecuteDialogOption_003Ed__7))]
    public Task ExecuteDialogOption(CombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D10 token=0x6013D10 RVA=0x12A1DB0");
    }

    [Token(Token = "0x6013D11")]
    [Address(RVA = "0x12A1FB0", Offset = "0x12A09B0", VA = "0x1812A1FB0", Slot = "7")]
    public void SkipAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D11 token=0x6013D11 RVA=0x12A1FB0");
    }
}
