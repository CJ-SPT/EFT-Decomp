// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001E8E")]
internal static class DataPrepareOperation
{
    [Token(Token = "0x2001E8F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400B2F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> taskSource;

        [Token(Token = "0x600C5DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5DB token=0x600C5DB RVA=0x6C2000");
        }

        [Token(Token = "0x600C5DC")]
        [Address(RVA = "0xA21D60", Offset = "0xA20760", VA = "0x180A21D60")]
        internal void _003CCompleteSelectedProfile_003Eb__0(Result<ProfileStatus[]> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5DC token=0x600C5DC RVA=0xA21D60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E90")]
    [CompilerGenerated]
    private struct _003CCompleteSelectedProfile_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B2F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession backendSession;

        [Token(Token = "0x400B2F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B2F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

        [Token(Token = "0x400B2F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<SelectProfileResponse> _003C_003Eu__1;

        [Token(Token = "0x400B2F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600C5DD")]
        [Address(RVA = "0xA21DD0", Offset = "0xA207D0", VA = "0x180A21DD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5DD token=0x600C5DD RVA=0xA21DD0");
        }

        [Token(Token = "0x600C5DE")]
        [Address(RVA = "0xA225B0", Offset = "0xA20FB0", VA = "0x180A225B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5DE token=0x600C5DE RVA=0xA225B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E91")]
    [CompilerGenerated]
    private struct _003CRun_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<GameDateTime> _003C_003Et__builder;

        [Token(Token = "0x400B2FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession backendSession;

        [Token(Token = "0x400B2FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Task<LocationWeatherTime> _003CloadingWeather_003E5__2;

        [Token(Token = "0x400B2FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C5DF")]
        [Address(RVA = "0xA22610", Offset = "0xA21010", VA = "0x180A22610", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5DF token=0x600C5DF RVA=0xA22610");
        }

        [Token(Token = "0x600C5E0")]
        [Address(RVA = "0xA22D10", Offset = "0xA21710", VA = "0x180A22D10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E0 token=0x600C5E0 RVA=0xA22D10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E92")]
    [CompilerGenerated]
    private struct _003CSelectProfile_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B300")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B301")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession backendSession;

        [Token(Token = "0x400B302")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400B303")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C5E1")]
        [Address(RVA = "0xA22D80", Offset = "0xA21780", VA = "0x180A22D80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E1 token=0x600C5E1 RVA=0xA22D80");
        }

        [Token(Token = "0x600C5E2")]
        [Address(RVA = "0xA23250", Offset = "0xA21C50", VA = "0x180A23250", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5E2 token=0x600C5E2 RVA=0xA23250");
        }
    }

    [Token(Token = "0x600C5D7")]
    [Address(RVA = "0xA21640", Offset = "0xA20040", VA = "0x180A21640")]
    [AsyncStateMachine(typeof(_003CRun_003Ed__0))]
    public static Task<GameDateTime> Run(IEftSession backendSession)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D7 token=0x600C5D7 RVA=0xA21640");
    }

    [Token(Token = "0x600C5D8")]
    [Address(RVA = "0xA217C0", Offset = "0xA201C0", VA = "0x180A217C0")]
    public static void PrepareSelectedProfileLocally(IEftSession backendSession)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D8 token=0x600C5D8 RVA=0xA217C0");
    }

    [Token(Token = "0x600C5D9")]
    [Address(RVA = "0xA219A0", Offset = "0xA203A0", VA = "0x180A219A0")]
    [AsyncStateMachine(typeof(_003CCompleteSelectedProfile_003Ed__2))]
    public static Task CompleteSelectedProfile(IEftSession backendSession, [Optional] CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D9 token=0x600C5D9 RVA=0xA219A0");
    }

    [Token(Token = "0x600C5DA")]
    [Address(RVA = "0xA21BB0", Offset = "0xA205B0", VA = "0x180A21BB0")]
    [AsyncStateMachine(typeof(_003CSelectProfile_003Ed__3))]
    public static Task SelectProfile(IEftSession backendSession)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5DA token=0x600C5DA RVA=0xA21BB0");
    }
}
