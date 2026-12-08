// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001F87")]
internal sealed class EftClientBackend : ClientBackend<IEftSession>, IClientBackEnd<IEftSession>, IBackEnd, ILocalizationLoader
{
    [Token(Token = "0x2001F88")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x400B858")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> taskSource;

        [Token(Token = "0x600CC0A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC0A token=0x600CC0A RVA=0x6C2000");
        }

        [Token(Token = "0x600CC0B")]
        [Address(RVA = "0xAC5120", Offset = "0xAC3B20", VA = "0x180AC5120")]
        internal void _003CLogout_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC0B token=0x600CC0B RVA=0xAC5120");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F89")]
    [CompilerGenerated]
    private struct _003CLogout_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400B859")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B85A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B85B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackend _003C_003E4__this;

        [Token(Token = "0x400B85C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B85D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600CC0C")]
        [Address(RVA = "0xAC5190", Offset = "0xAC3B90", VA = "0x180AC5190", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC0C token=0x600CC0C RVA=0xAC5190");
        }

        [Token(Token = "0x600CC0D")]
        [Address(RVA = "0xAC58F0", Offset = "0xAC42F0", VA = "0x180AC58F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC0D token=0x600CC0D RVA=0xAC58F0");
        }
    }

    [Token(Token = "0x600CC05")]
    [Address(RVA = "0xAC4970", Offset = "0xAC3370", VA = "0x180AC4970")]
    internal static EftClientBackend Create(
        Version version,
        string backendUrl,
        string cacheDir,
        EGameMode gameMode,
        [Optional] string deviceId,
        [Optional] [DefaultParameterValue(false)] bool developMode,
        [Optional] string phpSessionId,
        [Optional] RequestFailHandler failHandler
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC05 token=0x600CC05 RVA=0xAC4970");
    }

    [Token(Token = "0x600CC06")]
    [Address(RVA = "0xAC4C40", Offset = "0xAC3640", VA = "0x180AC4C40")]
    private EftClientBackend(
        HTTPTransportManager httpTransport,
        WsTransportManager wsTransport,
        Version version,
        string backendUrl,
        string deviceId,
        bool developMode,
        EGameMode gameMode,
        BackendCache cache
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC06 token=0x600CC06 RVA=0xAC4C40");
    }

    [Token(Token = "0x600CC07")]
    [Address(RVA = "0xAC4CD0", Offset = "0xAC36D0", VA = "0x180AC4CD0", Slot = "19")]
    protected override IEftSession CreateSession(LoginDataResponse loginDataResponse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC07 token=0x600CC07 RVA=0xAC4CD0");
    }

    [Token(Token = "0x600CC08")]
    [Address(RVA = "0xAC4DA0", Offset = "0xAC37A0", VA = "0x180AC4DA0", Slot = "17")]
    [AsyncStateMachine(typeof(_003CLogout_003Ed__3))]
    public override Task Logout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC08 token=0x600CC08 RVA=0xAC4DA0");
    }

    [Token(Token = "0x600CC09")]
    [Address(RVA = "0xAC4F50", Offset = "0xAC3950", VA = "0x180AC4F50")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC09 token=0x600CC09 RVA=0xAC4F50");
    }
}
