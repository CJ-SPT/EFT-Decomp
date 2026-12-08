// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001E7C")]
public static class CreateProfileFlowHelper
{
    [Token(Token = "0x2001E7D")]
    public readonly struct DefaultProfiles
    {
        [Token(Token = "0x400B2A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly Profile Bear;

        [Token(Token = "0x400B2A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly Profile Usec;

        [Token(Token = "0x600C5A1")]
        [Address(RVA = "0x6F8190", Offset = "0x6F6B90", VA = "0x1806F8190")]
        public DefaultProfiles(Profile bear, Profile usec)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A1 token=0x600C5A1 RVA=0x6F8190");
        }
    }

    [Token(Token = "0x2001E7E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400B2A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IEftSession session;

        [Token(Token = "0x400B2A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string nickname;

        [Token(Token = "0x600C5A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A2 token=0x600C5A2 RVA=0x6C2000");
        }

        [Token(Token = "0x600C5A3")]
        [Address(RVA = "0xA1BF40", Offset = "0xA1A940", VA = "0x180A1BF40")]
        internal Task _003CValidateNickname_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A3 token=0x600C5A3 RVA=0xA1BF40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E7F")]
    [CompilerGenerated]
    private struct _003CLoadDefaultProfiles_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<DefaultProfiles> _003C_003Et__builder;

        [Token(Token = "0x400B2A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private Profile _003CbearProfile_003E5__2;

        [Token(Token = "0x400B2A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Profile> _003C_003Eu__1;

        [Token(Token = "0x600C5A4")]
        [Address(RVA = "0xA1BFA0", Offset = "0xA1A9A0", VA = "0x180A1BFA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A4 token=0x600C5A4 RVA=0xA1BFA0");
        }

        [Token(Token = "0x600C5A5")]
        [Address(RVA = "0xA1C480", Offset = "0xA1AE80", VA = "0x180A1C480", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A5 token=0x600C5A5 RVA=0xA1C480");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E80")]
    [CompilerGenerated]
    private struct _003CLoadProfile_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Profile> _003C_003Et__builder;

        [Token(Token = "0x400B2AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string profileName;

        [Token(Token = "0x400B2AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Profile> _003C_003Eu__1;

        [Token(Token = "0x600C5A6")]
        [Address(RVA = "0xA1C4F0", Offset = "0xA1AEF0", VA = "0x180A1C4F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A6 token=0x600C5A6 RVA=0xA1C4F0");
        }

        [Token(Token = "0x600C5A7")]
        [Address(RVA = "0xA1C890", Offset = "0xA1B290", VA = "0x180A1C890", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A7 token=0x600C5A7 RVA=0xA1C890");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E81")]
    [CompilerGenerated]
    private struct _003CValidateNickname_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ENicknameError> _003C_003Et__builder;

        [Token(Token = "0x400B2AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession session;

        [Token(Token = "0x400B2B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string nickname;

        [Token(Token = "0x400B2B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B2B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C5A8")]
        [Address(RVA = "0xA1C900", Offset = "0xA1B300", VA = "0x180A1C900", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A8 token=0x600C5A8 RVA=0xA1C900");
        }

        [Token(Token = "0x600C5A9")]
        [Address(RVA = "0xA1CE70", Offset = "0xA1B870", VA = "0x180A1CE70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A9 token=0x600C5A9 RVA=0xA1CE70");
        }
    }

    [Token(Token = "0x400B29F")]
    private const string DEFAULT_BEAR_PROFILE = "DefaultBearProfile";

    [Token(Token = "0x400B2A0")]
    private const string DEFAULT_USEC_PROFILE = "DefaultUsecProfile";

    [Token(Token = "0x600C59E")]
    [Address(RVA = "0xA1BA60", Offset = "0xA1A460", VA = "0x180A1BA60")]
    [AsyncStateMachine(typeof(_003CLoadDefaultProfiles_003Ed__3))]
    public static Task<DefaultProfiles> LoadDefaultProfiles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C59E token=0x600C59E RVA=0xA1BA60");
    }

    [Token(Token = "0x600C59F")]
    [Address(RVA = "0xA1BB80", Offset = "0xA1A580", VA = "0x180A1BB80")]
    [AsyncStateMachine(typeof(_003CValidateNickname_003Ed__4))]
    public static Task<ENicknameError> ValidateNickname(IEftSession session, string nickname, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C59F token=0x600C59F RVA=0xA1BB80");
    }

    [Token(Token = "0x600C5A0")]
    [Address(RVA = "0xA1BDC0", Offset = "0xA1A7C0", VA = "0x180A1BDC0")]
    [AsyncStateMachine(typeof(_003CLoadProfile_003Ed__5))]
    private static Task<Profile> LoadProfile(string profileName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5A0 token=0x600C5A0 RVA=0xA1BDC0");
    }
}
