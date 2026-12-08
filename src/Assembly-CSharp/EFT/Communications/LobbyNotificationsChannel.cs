// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x200238B")]
internal sealed class LobbyNotificationsChannel
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200238C")]
    [CompilerGenerated]
    private struct _003COpenAsync_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x400CBCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CBCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CBD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LobbyNotificationsChannel _003C_003E4__this;

        [Token(Token = "0x400CBD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E237")]
        [Address(RVA = "0xC8A9B0", Offset = "0xC893B0", VA = "0x180C8A9B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E237 token=0x600E237 RVA=0xC8A9B0");
        }

        [Token(Token = "0x600E238")]
        [Address(RVA = "0xC8ADD0", Offset = "0xC897D0", VA = "0x180C8ADD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E238 token=0x600E238 RVA=0xC8ADD0");
        }
    }

    [Token(Token = "0x400CBCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Func<bool> _canAcceptMessages;

    [Token(Token = "0x400CBCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Action<string, string[], ENotificationType?, string> _onMessagesReceived;

    [Token(Token = "0x400CBCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private IEftSession _session;

    [Token(Token = "0x400CBCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private IEftSession _subscribedSession;

    [Token(Token = "0x17002024")]
    public bool IsOpen
    {
        [Token(Token = "0x600E22F")]
        [Address(RVA = "0xC8A000", Offset = "0xC88A00", VA = "0x180C8A000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E22F token=0x600E22F RVA=0xC8A000"); }
    }

    [Token(Token = "0x600E230")]
    [Address(RVA = "0xC8A060", Offset = "0xC88A60", VA = "0x180C8A060")]
    public LobbyNotificationsChannel(Func<bool> canAcceptMessages, Action<string, string[], ENotificationType?, string> onMessagesReceived)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E230 token=0x600E230 RVA=0xC8A060");
    }

    [Token(Token = "0x600E231")]
    [Address(RVA = "0xC8A1E0", Offset = "0xC88BE0", VA = "0x180C8A1E0")]
    public void Init(IClientSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E231 token=0x600E231 RVA=0xC8A1E0");
    }

    [Token(Token = "0x600E232")]
    [Address(RVA = "0xC8A360", Offset = "0xC88D60", VA = "0x180C8A360")]
    public void Unbind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E232 token=0x600E232 RVA=0xC8A360");
    }

    [Token(Token = "0x600E233")]
    [Address(RVA = "0xC8A3D0", Offset = "0xC88DD0", VA = "0x180C8A3D0")]
    [AsyncStateMachine(typeof(_003COpenAsync_003Ed__9))]
    public Task OpenAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E233 token=0x600E233 RVA=0xC8A3D0");
    }

    [Token(Token = "0x600E234")]
    [Address(RVA = "0xC8A580", Offset = "0xC88F80", VA = "0x180C8A580")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E234 token=0x600E234 RVA=0xC8A580");
    }

    [Token(Token = "0x600E235")]
    [Address(RVA = "0xC8A6A0", Offset = "0xC890A0", VA = "0x180C8A6A0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E235 token=0x600E235 RVA=0xC8A6A0");
    }

    [Token(Token = "0x600E236")]
    [Address(RVA = "0xC8A7A0", Offset = "0xC891A0", VA = "0x180C8A7A0")]
    private void HandlePushNotification(WsPushNotificationMessage pushNotification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E236 token=0x600E236 RVA=0xC8A7A0");
    }
}
