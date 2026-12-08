// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

[Token(Token = "0x2000709")]
internal class Backend
{
    [Token(Token = "0x200070A")]
    protected sealed class BackendLogger : AbstractLogger
    {
        [Token(Token = "0x6003414")]
        [Address(RVA = "0x1C1A780", Offset = "0x1C19180", VA = "0x181C1A780")]
        public BackendLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003414 token=0x6003414 RVA=0x1C1A780");
        }
    }

    [Token(Token = "0x200070B")]
    private enum EBackEndCoreState
    {
        [Token(Token = "0x4002A1A")]
        Free,

        [Token(Token = "0x4002A1B")]
        Stopping,

        [Token(Token = "0x4002A1C")]
        Stopped,
    }

    [Token(Token = "0x200070C")]
    private sealed class KeepAliveTicker
    {
        [Token(Token = "0x200070D")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass12_0
        {
            [Token(Token = "0x4002A25")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Backend backend;

            [Token(Token = "0x4002A26")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public double requestStartTime;

            [Token(Token = "0x600341A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass12_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600341A token=0x600341A RVA=0x6C2000");
            }

            [Token(Token = "0x600341B")]
            [Address(RVA = "0x1C1B200", Offset = "0x1C19C00", VA = "0x181C1B200")]
            internal void _003CTrySendKeepAlive_003Eb__0(Result<KeepAliveResponse> result)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600341B token=0x600341B RVA=0x1C1B200");
            }
        }

        [Token(Token = "0x4002A1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Backend _backend;

        [Token(Token = "0x4002A1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly float _delay;

        [Token(Token = "0x4002A1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        private readonly bool _inBackground;

        [Token(Token = "0x4002A20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly object _params;

        [Token(Token = "0x4002A21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private readonly string _url;

        [Token(Token = "0x4002A22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly CancellationToken _cts;

        [Token(Token = "0x4002A23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly bool _useStaticInterval;

        [Token(Token = "0x4002A24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private DateTime _lastAttemptTime;

        [Token(Token = "0x6003415")]
        [Address(RVA = "0x1C1A800", Offset = "0x1C19200", VA = "0x181C1A800")]
        public KeepAliveTicker(
            Backend backend,
            string url,
            float delay,
            CancellationToken cts,
            bool useStaticInterval,
            bool inBackground,
            object @params
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003415 token=0x6003415 RVA=0x1C1A800");
        }

        [Token(Token = "0x6003416")]
        [Address(RVA = "0x1C1AA40", Offset = "0x1C19440", VA = "0x181C1AA40")]
        public void Start()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003416 token=0x6003416 RVA=0x1C1AA40");
        }

        [Token(Token = "0x6003417")]
        [Address(RVA = "0x1C1AAD0", Offset = "0x1C194D0", VA = "0x181C1AAD0")]
        private bool IsStopped()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003417 token=0x6003417 RVA=0x1C1AAD0");
        }

        [Token(Token = "0x6003418")]
        [Address(RVA = "0x1C1AB50", Offset = "0x1C19550", VA = "0x181C1AB50")]
        private void Tick()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003418 token=0x6003418 RVA=0x1C1AB50");
        }

        [Token(Token = "0x6003419")]
        [Address(RVA = "0x1C1AC70", Offset = "0x1C19670", VA = "0x181C1AC70")]
        private void TrySendKeepAlive()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003419 token=0x6003419 RVA=0x1C1AC70");
        }
    }

    [Token(Token = "0x200070E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0<T>
    {
        [Token(Token = "0x4002A27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BackendRequestParams backRequest;

        [Token(Token = "0x4002A28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x600341C")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600341C token=0x600341C RVA=unavailable");
        }

        [Token(Token = "0x600341D")]
        internal void _003CSend_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600341D token=0x600341D RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200070F")]
    [CompilerGenerated]
    private struct _003CSend_003Ed__33<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4002A29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002A2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4002A2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BackendRequestParams backRequest;

        [Token(Token = "0x4002A2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x4002A2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private _003C_003Ec__DisplayClass33_0<T> _003C_003E8__1;

        [Token(Token = "0x4002A2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4002A2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<T> _003C_003Eu__2;

        [Token(Token = "0x600341E")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600341E token=0x600341E RVA=unavailable");
        }

        [Token(Token = "0x600341F")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600341F token=0x600341F RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000710")]
    [CompilerGenerated]
    private struct _003CSend_003Ed__34<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4002A30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002A31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4002A32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x4002A33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SendRequest request;

        [Token(Token = "0x4002A34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Result<T>> _003C_003Eu__1;

        [Token(Token = "0x6003420")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003420 token=0x6003420 RVA=unavailable");
        }

        [Token(Token = "0x6003421")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003421 token=0x6003421 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000711")]
    [CompilerGenerated]
    private struct _003CSend_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x4002A35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002A36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4002A37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x4002A38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SendRequest request;

        [Token(Token = "0x4002A39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter<Result<object>> _003C_003Eu__1;

        [Token(Token = "0x6003422")]
        [Address(RVA = "0x1C1B4B0", Offset = "0x1C19EB0", VA = "0x181C1B4B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003422 token=0x6003422 RVA=0x1C1B4B0");
        }

        [Token(Token = "0x6003423")]
        [Address(RVA = "0x1C1B8E0", Offset = "0x1C1A2E0", VA = "0x181C1B8E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003423 token=0x6003423 RVA=0x1C1B8E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000712")]
    [CompilerGenerated]
    private struct _003CSend_003Ed__36<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4002A3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002A3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<Result<T>> _003C_003Et__builder;

        [Token(Token = "0x4002A3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x4002A3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SendRequest request;

        [Token(Token = "0x4002A3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Callback<T> onFinished;

        [Token(Token = "0x4002A3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Result<T>> _003C_003Eu__1;

        [Token(Token = "0x6003424")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003424 token=0x6003424 RVA=unavailable");
        }

        [Token(Token = "0x6003425")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003425 token=0x6003425 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000713")]
    [CompilerGenerated]
    private struct _003CSendHeadersOnly_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x4002A40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002A41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<BackendResponse> _003C_003Et__builder;

        [Token(Token = "0x4002A42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SendRequest request;

        [Token(Token = "0x4002A43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x4002A44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter<BackendResponse> _003C_003Eu__1;

        [Token(Token = "0x6003426")]
        [Address(RVA = "0x1C1B950", Offset = "0x1C1A350", VA = "0x181C1B950", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003426 token=0x6003426 RVA=0x1C1B950");
        }

        [Token(Token = "0x6003427")]
        [Address(RVA = "0x1C1BD60", Offset = "0x1C1A760", VA = "0x181C1BD60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003427 token=0x6003427 RVA=0x1C1BD60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000714")]
    [CompilerGenerated]
    private struct _003CSendLegacy_003Ed__41<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4002A45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002A46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<Result<T>> _003C_003Et__builder;

        [Token(Token = "0x4002A47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SendRequest request;

        [Token(Token = "0x4002A48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x4002A49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private T _003Cres_003E5__2;

        [Token(Token = "0x4002A4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<T> _003C_003Eu__1;

        [Token(Token = "0x4002A4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6003428")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003428 token=0x6003428 RVA=unavailable");
        }

        [Token(Token = "0x6003429")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003429 token=0x6003429 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000715")]
    [CompilerGenerated]
    private struct _003CSendVoid_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x4002A4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002A4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4002A4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x4002A4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SendRequest request;

        [Token(Token = "0x4002A50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public Callback onFinished;

        [Token(Token = "0x4002A51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<Result<object>> _003C_003Eu__1;

        [Token(Token = "0x600342A")]
        [Address(RVA = "0x1C1BDD0", Offset = "0x1C1A7D0", VA = "0x181C1BDD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600342A token=0x600342A RVA=0x1C1BDD0");
        }

        [Token(Token = "0x600342B")]
        [Address(RVA = "0x1C1C260", Offset = "0x1C1AC60", VA = "0x181C1C260", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600342B token=0x600342B RVA=0x1C1C260");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000716")]
    [CompilerGenerated]
    private struct _003CStopBackend_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x4002A52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002A53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002A54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Backend _003C_003E4__this;

        [Token(Token = "0x4002A55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600342C")]
        [Address(RVA = "0x1C1C2D0", Offset = "0x1C1ACD0", VA = "0x181C1C2D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600342C token=0x600342C RVA=0x1C1C2D0");
        }

        [Token(Token = "0x600342D")]
        [Address(RVA = "0x1C1C490", Offset = "0x1C1AE90", VA = "0x181C1C490", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600342D token=0x600342D RVA=0x1C1C490");
        }
    }

    [Token(Token = "0x4002A0D")]
    internal const string KEEP_ALIVE_BACKEND_METHOD = "/client/game/keepalive";

    [Token(Token = "0x4002A0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected readonly BackendLogger Logger;

    [Token(Token = "0x4002A0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CanBeNull]
    protected readonly BackendCache _cache;

    [Token(Token = "0x4002A10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected HTTPTransportManager _httpTransport;

    [Token(Token = "0x4002A11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected WsTransportManager _wsTransport;

    [Token(Token = "0x4002A12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected string[] _region;

    [Token(Token = "0x4002A13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected string[] _virtualRegion;

    [Token(Token = "0x4002A14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private EBackEndCoreState _state;

    [Token(Token = "0x4002A15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private int _skipped;

    [Token(Token = "0x4002A16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private HashSet<string> _wsPathsSet;

    [Token(Token = "0x4002A17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    protected bool _useLobbyConnection;

    [Token(Token = "0x4002A18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51")]
    [CompilerGenerated]
    private bool Destroyed__BackingField;

    [Token(Token = "0x170008A3")]
    public IBackendCache Cache
    {
        [Token(Token = "0x60033FC")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033FC token=0x60033FC RVA=0x765DD0"); }
    }

    [Token(Token = "0x170008A4")]
    public bool Destroyed
    {
        [Token(Token = "0x60033FD")]
        [Address(RVA = "0x8AB160", Offset = "0x8A9B60", VA = "0x1808AB160", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060033FD nativeRVA=0x8AB160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Destroyed__BackingField;
        }
        [Token(Token = "0x60033FE")]
        [Address(RVA = "0xA60BF0", Offset = "0xA5F5F0", VA = "0x180A60BF0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060033FE nativeRVA=0xA60BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Destroyed__BackingField = value;
        }
    }

    [Token(Token = "0x170008A5")]
    protected string AppVersion
    {
        [Token(Token = "0x60033FF")]
        [Address(RVA = "0x1C193E0", Offset = "0x1C17DE0", VA = "0x181C193E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033FF token=0x60033FF RVA=0x1C193E0"); }
    }

    [Token(Token = "0x170008A6")]
    [CanBeNull]
    protected string PhpSessionId
    {
        [Token(Token = "0x6003400")]
        [Address(RVA = "0x1C19480", Offset = "0x1C17E80", VA = "0x181C19480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003400 token=0x6003400 RVA=0x1C19480"); }
    }

    [Token(Token = "0x170008A7")]
    protected DateTime LastSucceedResponse
    {
        [Token(Token = "0x6003401")]
        [Address(RVA = "0x1C19520", Offset = "0x1C17F20", VA = "0x181C19520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003401 token=0x6003401 RVA=0x1C19520"); }
    }

    [Token(Token = "0x6003402")]
    [Address(RVA = "0x1C19540", Offset = "0x1C17F40", VA = "0x181C19540")]
    protected Backend(HTTPTransportManager httpTransport, WsTransportManager wsTransport, [Optional] BackendCache cache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003402 token=0x6003402 RVA=0x1C19540");
    }

    [Token(Token = "0x6003403")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    protected virtual void OnKeepAliveFailed(string error, int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003403 token=0x6003403 RVA=0x6C2000");
    }

    [Token(Token = "0x6003404")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    protected virtual void OnRequestFailed(BackendException exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003404 token=0x6003404 RVA=0x6C2000");
    }

    [Token(Token = "0x6003405")]
    [Address(RVA = "0x1C19760", Offset = "0x1C18160", VA = "0x181C19760")]
    protected void SetWebDiagnosticsEnabled(bool webDiagnosticsEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003405 token=0x6003405 RVA=0x1C19760");
    }

    [Token(Token = "0x6003406")]
    [Address(RVA = "0x1C19780", Offset = "0x1C18180", VA = "0x181C19780")]
    protected void KeepAliveCoroutine(
        string url,
        float delay,
        CancellationToken cts,
        [Optional] [DefaultParameterValue(false)] bool useStaticInterval,
        [Optional] [DefaultParameterValue(true)] bool inBackground,
        [Optional] object @params
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003406 token=0x6003406 RVA=0x1C19780");
    }

    [Token(Token = "0x6003407")]
    [Address(RVA = "0x1C198B0", Offset = "0x1C182B0", VA = "0x181C198B0")]
    public void AddNotification(string notificationType, Action<string> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003407 token=0x6003407 RVA=0x1C198B0");
    }

    [Token(Token = "0x6003408")]
    [Address(RVA = "0x1C19950", Offset = "0x1C18350", VA = "0x181C19950")]
    public void RemoveNotificationHandling(string notificationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003408 token=0x6003408 RVA=0x1C19950");
    }

    [Token(Token = "0x6003409")]
    [AsyncStateMachine(typeof(_003CSend_003Ed__33<>))]
    protected Task<T> Send<T>(BackendRequestParams backRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003409 token=0x6003409 RVA=unavailable");
    }

    [Token(Token = "0x600340A")]
    [AsyncStateMachine(typeof(_003CSend_003Ed__34<>))]
    protected Task<T> Send<T>(SendRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600340A token=0x600340A RVA=unavailable");
    }

    [Token(Token = "0x600340B")]
    [Address(RVA = "0x1C199F0", Offset = "0x1C183F0", VA = "0x181C199F0")]
    [AsyncStateMachine(typeof(_003CSend_003Ed__35))]
    protected Task<IResult> Send(SendRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600340B token=0x600340B RVA=0x1C199F0");
    }

    [Token(Token = "0x600340C")]
    [AsyncStateMachine(typeof(_003CSend_003Ed__36<>))]
    protected Task<Result<T>> Send<T>(SendRequest request, Callback<T> onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600340C token=0x600340C RVA=unavailable");
    }

    [Token(Token = "0x600340D")]
    [Address(RVA = "0x1C19C10", Offset = "0x1C18610", VA = "0x181C19C10")]
    [AsyncStateMachine(typeof(_003CSendVoid_003Ed__37))]
    protected Task<IResult> SendVoid(SendRequest request, Callback onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600340D token=0x600340D RVA=0x1C19C10");
    }

    [Token(Token = "0x600340E")]
    [Address(RVA = "0x1C19E80", Offset = "0x1C18880", VA = "0x181C19E80")]
    [AsyncStateMachine(typeof(_003CSendHeadersOnly_003Ed__38))]
    protected Task<BackendResponse> SendHeadersOnly(SendRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600340E token=0x600340E RVA=0x1C19E80");
    }

    [Token(Token = "0x600340F")]
    [Address(RVA = "0x1C1A0A0", Offset = "0x1C18AA0", VA = "0x181C1A0A0")]
    [AsyncStateMachine(typeof(_003CStopBackend_003Ed__39))]
    protected Task StopBackend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600340F token=0x600340F RVA=0x1C1A0A0");
    }

    [Token(Token = "0x6003410")]
    [Address(RVA = "0x1C1A250", Offset = "0x1C18C50", VA = "0x181C1A250")]
    protected void ConfigureWssMethodsSet(IEnumerable<string> wssMethods)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003410 token=0x6003410 RVA=0x1C1A250");
    }

    [Token(Token = "0x6003411")]
    [AsyncStateMachine(typeof(_003CSendLegacy_003Ed__41<>))]
    private Task<Result<T>> SendLegacy<T>(SendRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003411 token=0x6003411 RVA=unavailable");
    }

    [Token(Token = "0x6003412")]
    [Address(RVA = "0x1C1A360", Offset = "0x1C18D60", VA = "0x181C1A360")]
    private ETransportProtocolType GetTransportProtocolForBackendMethod(string methodPath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003412 token=0x6003412 RVA=0x1C1A360");
    }

    [Token(Token = "0x6003413")]
    [Address(RVA = "0x1C1A3E0", Offset = "0x1C18DE0", VA = "0x181C1A3E0")]
    public static string GetMd5Hash(string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003413 token=0x6003413 RVA=0x1C1A3E0");
    }
}
