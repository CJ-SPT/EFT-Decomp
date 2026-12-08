// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using WebSocketSharp;

[Token(Token = "0x2000745")]
internal class WsTransportManager
{
    [Token(Token = "0x2000746")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2000747")]
        private struct _003C_003CReconnectLoop_003Eb__0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4002B4B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4002B4C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4002B4D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass20_0 _003C_003E4__this;

            [Token(Token = "0x4002B4E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x6003527")]
            [Address(RVA = "0x1C2BE10", Offset = "0x1C2A810", VA = "0x181C2BE10", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003527 token=0x6003527 RVA=0x1C2BE10");
            }

            [Token(Token = "0x6003528")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003528 token=0x6003528 RVA=0x9C8840");
            }
        }

        [Token(Token = "0x4002B49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> tcs;

        [Token(Token = "0x4002B4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public WsTransportManager _003C_003E4__this;

        [Token(Token = "0x6003525")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003525 token=0x6003525 RVA=0x6C2000");
        }

        [Token(Token = "0x6003526")]
        [Address(RVA = "0x1C2BC50", Offset = "0x1C2A650", VA = "0x181C2BC50")]
        [AsyncStateMachine(typeof(_003C_003CReconnectLoop_003Eb__0_003Ed))]
        internal void _003CReconnectLoop_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003526 token=0x6003526 RVA=0x1C2BC50");
        }
    }

    [Token(Token = "0x2000748")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4002B4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action action;

        [Token(Token = "0x6003529")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003529 token=0x6003529 RVA=0x6C2000");
        }

        [Token(Token = "0x600352A")]
        [Address(RVA = "0x1C2C240", Offset = "0x1C2AC40", VA = "0x181C2C240")]
        internal void _003CInvokeActionOnReconnectInMainThread_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600352A token=0x600352A RVA=0x1C2C240");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000749")]
    [CompilerGenerated]
    private struct _003CCloseConnection_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4002B50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002B51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002B52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WsTransportManager _003C_003E4__this;

        [Token(Token = "0x4002B53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600352B")]
        [Address(RVA = "0x1C2C2B0", Offset = "0x1C2ACB0", VA = "0x181C2C2B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600352B token=0x600352B RVA=0x1C2C2B0");
        }

        [Token(Token = "0x600352C")]
        [Address(RVA = "0x1C2C600", Offset = "0x1C2B000", VA = "0x181C2C600", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600352C token=0x600352C RVA=0x1C2C600");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200074A")]
    [CompilerGenerated]
    private struct _003CEstablishConnectionToUrl_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x4002B54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002B55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002B56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WsTransportManager _003C_003E4__this;

        [Token(Token = "0x4002B57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public WsConnectionParams connParams;

        [Token(Token = "0x4002B58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600352D")]
        [Address(RVA = "0x1C2C660", Offset = "0x1C2B060", VA = "0x181C2C660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600352D token=0x600352D RVA=0x1C2C660");
        }

        [Token(Token = "0x600352E")]
        [Address(RVA = "0x1C2CA60", Offset = "0x1C2B460", VA = "0x181C2CA60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600352E token=0x600352E RVA=0x1C2CA60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200074B")]
    [CompilerGenerated]
    private struct _003CReconnectLoop_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x4002B59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002B5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002B5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WsTransportManager _003C_003E4__this;

        [Token(Token = "0x4002B5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken ct;

        [Token(Token = "0x4002B5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4002B5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600352F")]
        [Address(RVA = "0x1C2CAC0", Offset = "0x1C2B4C0", VA = "0x181C2CAC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600352F token=0x600352F RVA=0x1C2CAC0");
        }

        [Token(Token = "0x6003530")]
        [Address(RVA = "0x1C2DB70", Offset = "0x1C2C570", VA = "0x181C2DB70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003530 token=0x6003530 RVA=0x1C2DB70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200074C")]
    [CompilerGenerated]
    private struct _003CSendRequest_003Ed__23<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4002B5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002B60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4002B61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BackendRequestParams reqParams;

        [Token(Token = "0x4002B62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WsTransportManager _003C_003E4__this;

        [Token(Token = "0x4002B63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003CmaxRetries_003E5__2;

        [Token(Token = "0x4002B64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003Cattempt_003E5__3;

        [Token(Token = "0x4002B65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4002B66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<T> _003C_003Eu__2;

        [Token(Token = "0x6003531")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003531 token=0x6003531 RVA=unavailable");
        }

        [Token(Token = "0x6003532")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003532 token=0x6003532 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200074D")]
    [CompilerGenerated]
    private struct _003CSendRequestOnce_003Ed__24<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4002B67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002B68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4002B69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BackendRequestParams reqParams;

        [Token(Token = "0x4002B6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WsTransportManager _003C_003E4__this;

        [Token(Token = "0x4002B6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<WsResponseJson> _003C_003Eu__1;

        [Token(Token = "0x6003533")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003533 token=0x6003533 RVA=unavailable");
        }

        [Token(Token = "0x6003534")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003534 token=0x6003534 RVA=unavailable");
        }
    }

    [Token(Token = "0x4002B40")]
    private const float RECONNECT_BASE_DELAY_SEC = 0.1f;

    [Token(Token = "0x4002B41")]
    private const int RECONNECT_MAX_EXPONENT = 6;

    [Token(Token = "0x4002B42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private WsWebSender _sender;

    [Token(Token = "0x4002B43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private WsConnectionParams _lastParams;

    [Token(Token = "0x4002B44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private CancellationTokenSource _reconnectCTS;

    [Token(Token = "0x4002B45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _reconnectAttempt;

    [Token(Token = "0x4002B46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private DateTime _reconnectWaitEndTime;

    [Token(Token = "0x4002B47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly Random _random;

    [Token(Token = "0x4002B48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<WsPushNotificationMessage> m_OnPushNotificationReceived;

    [Token(Token = "0x170008E0")]
    public WsWebSender Sender
    {
        [Token(Token = "0x6003514")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06003514 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sender;
        }
    }

    [Token(Token = "0x170008E1")]
    public float DebugCurrReconnectIntervalTimer
    {
        [Token(Token = "0x6003515")]
        [Address(RVA = "0x1C2AAE0", Offset = "0x1C294E0", VA = "0x181C2AAE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003515 token=0x6003515 RVA=0x1C2AAE0"); }
    }

    [Token(Token = "0x14000079")]
    public event Action<WsPushNotificationMessage> OnPushNotificationReceived
    {
        [Token(Token = "0x6003516")]
        [Address(RVA = "0x1C2ABD0", Offset = "0x1C295D0", VA = "0x181C2ABD0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003516 token=0x6003516 RVA=0x1C2ABD0"); }
        [Token(Token = "0x6003517")]
        [Address(RVA = "0x1C2ACE0", Offset = "0x1C296E0", VA = "0x181C2ACE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003517 token=0x6003517 RVA=0x1C2ACE0"); }
    }

    [Token(Token = "0x6003518")]
    [Address(RVA = "0x1C2ADF0", Offset = "0x1C297F0", VA = "0x181C2ADF0")]
    public WsTransportManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003518 token=0x6003518 RVA=0x1C2ADF0");
    }

    [Token(Token = "0x6003519")]
    [Address(RVA = "0x1C2B260", Offset = "0x1C29C60", VA = "0x181C2B260")]
    private void HandlePushNotificationReceived(WsPushNotificationMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003519 token=0x6003519 RVA=0x1C2B260");
    }

    [Token(Token = "0x600351A")]
    [Address(RVA = "0x1C2B2A0", Offset = "0x1C29CA0", VA = "0x181C2B2A0")]
    [AsyncStateMachine(typeof(_003CEstablishConnectionToUrl_003Ed__17))]
    public Task EstablishConnectionToUrl(WsConnectionParams connParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600351A token=0x600351A RVA=0x1C2B2A0");
    }

    [Token(Token = "0x600351B")]
    [Address(RVA = "0x1C2B4E0", Offset = "0x1C29EE0", VA = "0x181C2B4E0")]
    [AsyncStateMachine(typeof(_003CCloseConnection_003Ed__18))]
    public Task CloseConnection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600351B token=0x600351B RVA=0x1C2B4E0");
    }

    [Token(Token = "0x600351C")]
    [Address(RVA = "0x1C2B690", Offset = "0x1C2A090", VA = "0x181C2B690")]
    private void HandleConnectionClosed(CloseStatusCode code)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600351C token=0x600351C RVA=0x1C2B690");
    }

    [Token(Token = "0x600351D")]
    [Address(RVA = "0x1C2B820", Offset = "0x1C2A220", VA = "0x181C2B820")]
    [AsyncStateMachine(typeof(_003CReconnectLoop_003Ed__20))]
    private Task ReconnectLoop(CancellationToken ct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600351D token=0x600351D RVA=0x1C2B820");
    }

    [Token(Token = "0x600351E")]
    [Address(RVA = "0x1C2BA30", Offset = "0x1C2A430", VA = "0x181C2BA30")]
    private float GetReconnectDelaySec(int attempt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600351E token=0x600351E RVA=0x1C2BA30");
    }

    [Token(Token = "0x600351F")]
    [Address(RVA = "0x1C2BAF0", Offset = "0x1C2A4F0", VA = "0x181C2BAF0")]
    private void InvokeActionOnReconnectInMainThread(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600351F token=0x600351F RVA=0x1C2BAF0");
    }

    [Token(Token = "0x6003520")]
    [AsyncStateMachine(typeof(_003CSendRequest_003Ed__23<>))]
    public Task<T> SendRequest<T>(BackendRequestParams reqParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003520 token=0x6003520 RVA=unavailable");
    }

    [Token(Token = "0x6003521")]
    [AsyncStateMachine(typeof(_003CSendRequestOnce_003Ed__24<>))]
    private Task<T> SendRequestOnce<T>(BackendRequestParams reqParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003521 token=0x6003521 RVA=unavailable");
    }

    [Token(Token = "0x6003522")]
    [Address(RVA = "0x1C2BC10", Offset = "0x1C2A610", VA = "0x181C2BC10")]
    public void AddNotificationToHandle(string notificationId, Action<string> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003522 token=0x6003522 RVA=0x1C2BC10");
    }

    [Token(Token = "0x6003523")]
    [Address(RVA = "0x1C2BC30", Offset = "0x1C2A630", VA = "0x181C2BC30")]
    public void RemoveHandlingNotification(string notificationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003523 token=0x6003523 RVA=0x1C2BC30");
    }

    [Token(Token = "0x6003524")]
    public void SendNotification<T>(BackendRequestParams reqParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003524 token=0x6003524 RVA=unavailable");
    }
}
