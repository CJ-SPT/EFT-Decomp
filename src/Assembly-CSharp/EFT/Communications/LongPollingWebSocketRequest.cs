// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002391")]
internal sealed class LongPollingWebSocketRequest : LongPollingRequestAbstract
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002392")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400CBE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CBEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CBEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LongPollingWebSocketRequest _003C_003E4__this;

        [Token(Token = "0x400CBEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400CBED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ClientWebSocket _003CwebSocket_003E5__2;

        [Token(Token = "0x400CBEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x400CBEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E270")]
        [Address(RVA = "0xC8F5A0", Offset = "0xC8DFA0", VA = "0x180C8F5A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E270 token=0x600E270 RVA=0xC8F5A0");
        }

        [Token(Token = "0x600E271")]
        [Address(RVA = "0xC90910", Offset = "0xC8F310", VA = "0x180C90910", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E271 token=0x600E271 RVA=0xC90910");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002393")]
    [CompilerGenerated]
    private struct _003CReceive_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400CBF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CBF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CBF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LongPollingWebSocketRequest _003C_003E4__this;

        [Token(Token = "0x400CBF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400CBF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public WebSocket webSocket;

        [Token(Token = "0x400CBF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private byte[] _003Cbuffer_003E5__2;

        [Token(Token = "0x400CBF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private MemoryStream _003Cstream_003E5__3;

        [Token(Token = "0x400CBF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private WebSocketReceiveResult _003Cresult_003E5__4;

        [Token(Token = "0x400CBF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private int _003Creceived_003E5__5;

        [Token(Token = "0x400CBF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private byte[] _003Cbytes_003E5__6;

        [Token(Token = "0x400CBFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<WebSocketReceiveResult> _003C_003Eu__1;

        [Token(Token = "0x400CBFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x400CBFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<int> _003C_003Eu__3;

        [Token(Token = "0x600E272")]
        [Address(RVA = "0xC90970", Offset = "0xC8F370", VA = "0x180C90970", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E272 token=0x600E272 RVA=0xC90970");
        }

        [Token(Token = "0x600E273")]
        [Address(RVA = "0xC921F0", Offset = "0xC90BF0", VA = "0x180C921F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E273 token=0x600E273 RVA=0xC921F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002394")]
    [CompilerGenerated]
    private struct _003CRun_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400CBFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CBFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CBFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LongPollingWebSocketRequest _003C_003E4__this;

        [Token(Token = "0x400CC00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400CC01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E274")]
        [Address(RVA = "0xC92250", Offset = "0xC90C50", VA = "0x180C92250", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E274 token=0x600E274 RVA=0xC92250");
        }

        [Token(Token = "0x600E275")]
        [Address(RVA = "0xC92500", Offset = "0xC90F00", VA = "0x180C92500", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E275 token=0x600E275 RVA=0xC92500");
        }
    }

    [Token(Token = "0x400CBE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private CancellationTokenSource _tokenSource;

    [Token(Token = "0x400CBE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _isQuitting;

    [Token(Token = "0x17002030")]
    protected override string TypeName
    {
        [Token(Token = "0x600E267")]
        [Address(RVA = "0xC8E800", Offset = "0xC8D200", VA = "0x180C8E800", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E267 token=0x600E267 RVA=0xC8E800"); }
    }

    [Token(Token = "0x17002031")]
    public override ENotificationTransportType TransportType
    {
        [Token(Token = "0x600E269")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E269 token=0x600E269 RVA=0xB5B000"); }
    }

    [Token(Token = "0x600E268")]
    [Address(RVA = "0xC8E840", Offset = "0xC8D240", VA = "0x180C8E840")]
    internal LongPollingWebSocketRequest(
        [Optional] string uri,
        [Optional] IReadOnlyDictionary<string, string> uriParams,
        [Optional] IReadOnlyDictionary<string, string> requestHeaders
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E268 token=0x600E268 RVA=0xC8E840");
    }

    [Token(Token = "0x600E26A")]
    [Address(RVA = "0xC8E960", Offset = "0xC8D360", VA = "0x180C8E960", Slot = "15")]
    protected override void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E26A token=0x600E26A RVA=0xC8E960");
    }

    [Token(Token = "0x600E26B")]
    [Address(RVA = "0xC8EC80", Offset = "0xC8D680", VA = "0x180C8EC80", Slot = "16")]
    protected override void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E26B token=0x600E26B RVA=0xC8EC80");
    }

    [Token(Token = "0x600E26C")]
    [Address(RVA = "0xC8EE90", Offset = "0xC8D890", VA = "0x180C8EE90")]
    private void OnApplicationQuitting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E26C token=0x600E26C RVA=0xC8EE90");
    }

    [Token(Token = "0x600E26D")]
    [Address(RVA = "0xC8EF00", Offset = "0xC8D900", VA = "0x180C8EF00")]
    [AsyncStateMachine(typeof(_003CRun_003Ed__10))]
    private Task Run(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E26D token=0x600E26D RVA=0xC8EF00");
    }

    [Token(Token = "0x600E26E")]
    [Address(RVA = "0xC8F100", Offset = "0xC8DB00", VA = "0x180C8F100")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__11))]
    private Task Execute(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E26E token=0x600E26E RVA=0xC8F100");
    }

    [Token(Token = "0x600E26F")]
    [Address(RVA = "0xC8F310", Offset = "0xC8DD10", VA = "0x180C8F310")]
    [AsyncStateMachine(typeof(_003CReceive_003Ed__12))]
    private Task Receive(WebSocket webSocket, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E26F token=0x600E26F RVA=0xC8F310");
    }
}
