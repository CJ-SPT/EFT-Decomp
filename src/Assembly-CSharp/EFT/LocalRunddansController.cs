// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001D26")]
public sealed class LocalRunddansController : ClientRunddansController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D27")]
    [CompilerGenerated]
    private struct _003CBuffDistributor_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken token;

        [Token(Token = "0x400AB24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int delay;

        [Token(Token = "0x400AB25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public LocalRunddansController _003C_003E4__this;

        [Token(Token = "0x400AB26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private GameTimer _003CgameTimer_003E5__2;

        [Token(Token = "0x400AB27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C013")]
        [Address(RVA = "0x956A00", Offset = "0x955400", VA = "0x180956A00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C013 token=0x600C013 RVA=0x956A00");
        }

        [Token(Token = "0x600C014")]
        [Address(RVA = "0x957300", Offset = "0x955D00", VA = "0x180957300", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C014 token=0x600C014 RVA=0x957300");
        }
    }

    [Token(Token = "0x600C00F")]
    [Address(RVA = "0x956170", Offset = "0x954B70", VA = "0x180956170")]
    public LocalRunddansController(RunddansGlobalSettings settings, LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C00F token=0x600C00F RVA=0x956170");
    }

    [Token(Token = "0x600C010")]
    [Address(RVA = "0x956290", Offset = "0x954C90", VA = "0x180956290")]
    [AsyncStateMachine(typeof(_003CBuffDistributor_003Ed__1))]
    private Task BuffDistributor(int delay, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C010 token=0x600C010 RVA=0x956290");
    }

    [Token(Token = "0x600C011")]
    [Address(RVA = "0x9564C0", Offset = "0x954EC0", VA = "0x1809564C0", Slot = "7")]
    protected override void OnTriggerStateChanged(EventObject.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C011 token=0x600C011 RVA=0x9564C0");
    }

    [Token(Token = "0x600C012")]
    [Address(RVA = "0x956590", Offset = "0x954F90", VA = "0x180956590", Slot = "5")]
    public override void InteractWithEventObject(Player player, InteractWithEventObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C012 token=0x600C012 RVA=0x956590");
    }
}
