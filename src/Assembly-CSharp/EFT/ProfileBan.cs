// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C5C")]
public sealed class ProfileBan
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001C5D")]
    [CompilerGenerated]
    private struct _003CStartWaitingAsync_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x400A5FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400A5FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400A5FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ProfileBan _003C_003E4__this;

        [Token(Token = "0x400A5FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600BC2C")]
        [Address(RVA = "0x8F63C0", Offset = "0x8F4DC0", VA = "0x1808F63C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC2C token=0x600BC2C RVA=0x8F63C0");
        }

        [Token(Token = "0x600BC2D")]
        [Address(RVA = "0x8F67A0", Offset = "0x8F51A0", VA = "0x1808F67A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC2D token=0x600BC2D RVA=0x8F67A0");
        }
    }

    [Token(Token = "0x400A5F4")]
    public const string EXHIBITION_BLOCKED_MESSAGE = "Exhibition/BlockedMessage";

    [Token(Token = "0x400A5F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnBanExpired;

    [Token(Token = "0x400A5F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly EBanType Type;

    [Token(Token = "0x400A5F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly long ExpirationTime;

    [Token(Token = "0x400A5F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x400A5F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Task _waitingTask;

    [Token(Token = "0x17001C48")]
    [JsonIgnore]
    public bool Expired
    {
        [Token(Token = "0x600BC21")]
        [Address(RVA = "0x8F5930", Offset = "0x8F4330", VA = "0x1808F5930")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC21 token=0x600BC21 RVA=0x8F5930"); }
    }

    [Token(Token = "0x17001C49")]
    [JsonIgnore]
    public DateTime BanUntil
    {
        [Token(Token = "0x600BC22")]
        [Address(RVA = "0x8F59A0", Offset = "0x8F43A0", VA = "0x1808F59A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC22 token=0x600BC22 RVA=0x8F59A0"); }
    }

    [Token(Token = "0x17001C4A")]
    [JsonIgnore]
    public TimeSpan TimeLeft
    {
        [Token(Token = "0x600BC23")]
        [Address(RVA = "0x8F5A10", Offset = "0x8F4410", VA = "0x1808F5A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC23 token=0x600BC23 RVA=0x8F5A10"); }
    }

    [Token(Token = "0x14000224")]
    public event Action OnBanExpired
    {
        [Token(Token = "0x600BC1F")]
        [Address(RVA = "0x8F5750", Offset = "0x8F4150", VA = "0x1808F5750")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC1F token=0x600BC1F RVA=0x8F5750"); }
        [Token(Token = "0x600BC20")]
        [Address(RVA = "0x8F5840", Offset = "0x8F4240", VA = "0x1808F5840")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC20 token=0x600BC20 RVA=0x8F5840"); }
    }

    [Token(Token = "0x600BC24")]
    [Address(RVA = "0x8F5B30", Offset = "0x8F4530", VA = "0x1808F5B30")]
    public ProfileBan(ProfileBanDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC24 token=0x600BC24 RVA=0x8F5B30");
    }

    [Token(Token = "0x600BC25")]
    [Address(RVA = "0x8F5B60", Offset = "0x8F4560", VA = "0x1808F5B60")]
    public ProfileBan(EBanType type, long expirationTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC25 token=0x600BC25 RVA=0x8F5B60");
    }

    [Token(Token = "0x600BC26")]
    [Address(RVA = "0x8F5C30", Offset = "0x8F4630", VA = "0x1808F5C30")]
    private ProfileBan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC26 token=0x600BC26 RVA=0x8F5C30");
    }

    [Token(Token = "0x600BC27")]
    [Address(RVA = "0x8F5CE0", Offset = "0x8F46E0", VA = "0x1808F5CE0")]
    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC27 token=0x600BC27 RVA=0x8F5CE0");
    }

    [Token(Token = "0x600BC28")]
    [Address(RVA = "0x8F5CF0", Offset = "0x8F46F0", VA = "0x1808F5CF0")]
    private void StartWaiting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC28 token=0x600BC28 RVA=0x8F5CF0");
    }

    [Token(Token = "0x600BC29")]
    [Address(RVA = "0x8F6130", Offset = "0x8F4B30", VA = "0x1808F6130")]
    [AsyncStateMachine(typeof(_003CStartWaitingAsync_003Ed__19))]
    private Task StartWaitingAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC29 token=0x600BC29 RVA=0x8F6130");
    }

    [Token(Token = "0x600BC2A")]
    [Address(RVA = "0x8F62E0", Offset = "0x8F4CE0", VA = "0x1808F62E0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC2A token=0x600BC2A RVA=0x8F62E0");
    }

    [Token(Token = "0x600BC2B")]
    [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
    [CompilerGenerated]
    private void _003CStartWaitingAsync_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC2B token=0x600BC2B RVA=0x8F63A0");
    }
}
