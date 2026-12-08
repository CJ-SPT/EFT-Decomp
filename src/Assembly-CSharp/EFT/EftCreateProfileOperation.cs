// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001E93")]
public sealed class EftCreateProfileOperation : CreateProfileOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E94")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x400B304")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B305")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EftCreateProfileOperation> _003C_003Et__builder;

        [Token(Token = "0x400B306")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession session;

        [Token(Token = "0x400B307")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool allowCancellation;

        [Token(Token = "0x400B308")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private EftCreateProfileOperation _003Coperation_003E5__2;

        [Token(Token = "0x400B309")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<CreateProfileFlowHelper.DefaultProfiles> _003C_003Eu__1;

        [Token(Token = "0x400B30A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C5E7")]
        [Address(RVA = "0xA235B0", Offset = "0xA21FB0", VA = "0x180A235B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E7 token=0x600C5E7 RVA=0xA235B0");
        }

        [Token(Token = "0x600C5E8")]
        [Address(RVA = "0xA24020", Offset = "0xA22A20", VA = "0x180A24020", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E8 token=0x600C5E8 RVA=0xA24020");
        }
    }

    [Token(Token = "0x600C5E3")]
    [Address(RVA = "0xA232B0", Offset = "0xA21CB0", VA = "0x180A232B0")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__0))]
    public static Task<EftCreateProfileOperation> Execute(IEftSession session, bool allowCancellation = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E3 token=0x600C5E3 RVA=0xA232B0");
    }

    [Token(Token = "0x600C5E4")]
    [Address(RVA = "0xA23450", Offset = "0xA21E50", VA = "0x180A23450", Slot = "24")]
    protected override ISetNicknameScreenController GetSetNicknameScreenController(string reservedNickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E4 token=0x600C5E4 RVA=0xA23450");
    }

    [Token(Token = "0x600C5E5")]
    [Address(RVA = "0xA23510", Offset = "0xA21F10", VA = "0x180A23510", Slot = "23")]
    protected override ISideSelectionScreenController GetSideSelectionScreenController(
        Profile bearProfile,
        Profile usecProfile,
        PreliminaryProfileData profileData,
        IClientSession session,
        bool canCancel,
        string reservedNickname
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E5 token=0x600C5E5 RVA=0xA23510");
    }

    [Token(Token = "0x600C5E6")]
    [Address(RVA = "0xA1E470", Offset = "0xA1CE70", VA = "0x180A1E470")]
    public EftCreateProfileOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E6 token=0x600C5E6 RVA=0xA1E470");
    }
}
