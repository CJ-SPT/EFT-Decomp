// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using ComponentAce.Compression.Libs.zlib;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Microsoft.Extensions.ObjectPool;
using Newtonsoft.Json;

[Token(Token = "0x200071F")]
internal sealed class HTTPTransportManager
{
    [Token(Token = "0x2000720")]
    public class IVPoolStrategy : IPooledObjectPolicy<byte[]>
    {
        [Token(Token = "0x6003498")]
        [Address(RVA = "0x1C223F0", Offset = "0x1C20DF0", VA = "0x181C223F0", Slot = "4")]
        public byte[] Create()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003498 token=0x6003498 RVA=0x1C223F0");
        }

        [Token(Token = "0x6003499")]
        [Address(RVA = "0x1C22430", Offset = "0x1C20E30", VA = "0x181C22430", Slot = "5")]
        public bool Return(byte[] obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003499 token=0x6003499 RVA=0x1C22430");
        }

        [Token(Token = "0x600349A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public IVPoolStrategy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600349A token=0x600349A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000721")]
    private struct HTTPRequestResult<T>
    {
        [Token(Token = "0x4002AA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public T ParsedObject;

        [Token(Token = "0x4002AA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public double DownloadSeconds;

        [Token(Token = "0x4002AA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public double ParseSeconds;
    }

    [Token(Token = "0x2000722")]
    private sealed class ZInputStreamAdapter : Stream
    {
        [Token(Token = "0x4002AA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ZInputStream _stream;

        [Token(Token = "0x170008C6")]
        public override bool CanRead
        {
            [Token(Token = "0x600349C")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
            get
            {
                // Reimplemented token=0x0600349C nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x170008C7")]
        public override bool CanSeek
        {
            [Token(Token = "0x600349D")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
            get
            {
                // Reimplemented token=0x0600349D nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170008C8")]
        public override bool CanWrite
        {
            [Token(Token = "0x600349E")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "12")]
            get
            {
                // Reimplemented token=0x0600349E nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170008C9")]
        public override long Length
        {
            [Token(Token = "0x600349F")]
            [Address(RVA = "0x1C224F0", Offset = "0x1C20EF0", VA = "0x181C224F0", Slot = "13")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600349F token=0x600349F RVA=0x1C224F0"); }
        }

        [Token(Token = "0x170008CA")]
        public override long Position
        {
            [Token(Token = "0x60034A0")]
            [Address(RVA = "0x1C22530", Offset = "0x1C20F30", VA = "0x181C22530", Slot = "14")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A0 token=0x60034A0 RVA=0x1C22530"); }
            [Token(Token = "0x60034A1")]
            [Address(RVA = "0x1C22570", Offset = "0x1C20F70", VA = "0x181C22570", Slot = "15")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A1 token=0x60034A1 RVA=0x1C22570"); }
        }

        [Token(Token = "0x600349B")]
        [Address(RVA = "0x1C22450", Offset = "0x1C20E50", VA = "0x181C22450")]
        public ZInputStreamAdapter(ZInputStream stream)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600349B token=0x600349B RVA=0x1C22450");
        }

        [Token(Token = "0x60034A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
        public override void Flush()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A2 token=0x60034A2 RVA=0x6C2000");
        }

        [Token(Token = "0x60034A3")]
        [Address(RVA = "0x1C225B0", Offset = "0x1C20FB0", VA = "0x181C225B0", Slot = "36")]
        public override int Read(byte[] buffer, int offset, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A3 token=0x60034A3 RVA=0x1C225B0");
        }

        [Token(Token = "0x60034A4")]
        [Address(RVA = "0x1C22630", Offset = "0x1C21030", VA = "0x181C22630", Slot = "34")]
        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A4 token=0x60034A4 RVA=0x1C22630");
        }

        [Token(Token = "0x60034A5")]
        [Address(RVA = "0x1C22670", Offset = "0x1C21070", VA = "0x181C22670", Slot = "35")]
        public override void SetLength(long value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A5 token=0x60034A5 RVA=0x1C22670");
        }

        [Token(Token = "0x60034A6")]
        [Address(RVA = "0x1C226B0", Offset = "0x1C210B0", VA = "0x181C226B0", Slot = "39")]
        public override void Write(byte[] buffer, int offset, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A6 token=0x60034A6 RVA=0x1C226B0");
        }

        [Token(Token = "0x60034A7")]
        [Address(RVA = "0x1C226F0", Offset = "0x1C210F0", VA = "0x181C226F0", Slot = "23")]
        protected override void Dispose(bool disposing)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A7 token=0x60034A7 RVA=0x1C226F0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000723")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002AA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002AA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__43_0;

        [Token(Token = "0x60034A8")]
        [Address(RVA = "0x1C22780", Offset = "0x1C21180", VA = "0x181C22780")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A8 token=0x60034A8 RVA=0x1C22780");
        }

        [Token(Token = "0x60034A9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034A9 token=0x60034A9 RVA=0x6C2000");
        }

        [Token(Token = "0x60034AA")]
        [Address(RVA = "0x1C22820", Offset = "0x1C21220", VA = "0x181C22820")]
        internal void _003CRunConnectionDiagnostics_003Eb__43_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034AA token=0x60034AA RVA=0x1C22820");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000724")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass37_0<T>
    {
        [Token(Token = "0x4002AA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HTTPTransportManager _003C_003E4__this;

        [Token(Token = "0x4002AAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BackendRequestParams backRequest;
    }

    [Token(Token = "0x2000725")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass39_0
    {
        [Token(Token = "0x4002AAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string separator;

        [Token(Token = "0x60034AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass39_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034AB token=0x60034AB RVA=0x6C2000");
        }

        [Token(Token = "0x60034AC")]
        [Address(RVA = "0x1C22A70", Offset = "0x1C21470", VA = "0x181C22A70")]
        internal string _003CToString_003Eb__0(string current, KeyValuePair<string, string> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034AC token=0x60034AC RVA=0x1C22A70");
        }
    }

    [Token(Token = "0x2000726")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0<T>
    {
        [Token(Token = "0x4002AAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HTTPTransportManager _003C_003E4__this;

        [Token(Token = "0x4002AAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BackendRequestParams backRequest;

        [Token(Token = "0x4002AAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ResponseData responseData;

        [Token(Token = "0x60034AD")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034AD token=0x60034AD RVA=unavailable");
        }

        [Token(Token = "0x60034AE")]
        internal T _003CExecuteRequest_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034AE token=0x60034AE RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000727")]
    [CompilerGenerated]
    private struct _003CExecuteRequest_003Ed__40<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4002AAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002AB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<HTTPRequestResult<T>> _003C_003Et__builder;

        [Token(Token = "0x4002AB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HTTPTransportManager _003C_003E4__this;

        [Token(Token = "0x4002AB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BackendRequestParams backRequest;

        [Token(Token = "0x4002AB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private _003C_003Ec__DisplayClass40_0<T> _003C_003E8__1;

        [Token(Token = "0x4002AB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private T _003Cresult_003E5__2;

        [Token(Token = "0x4002AB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Exception _003Cexc_003E5__3;

        [Token(Token = "0x4002AB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private double _003CdownloadSeconds_003E5__4;

        [Token(Token = "0x4002AB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private double _003CparseSeconds_003E5__5;

        [Token(Token = "0x4002AB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DateTime? _003CparseStart_003E5__6;

        [Token(Token = "0x4002AB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DateTime _003CdownloadStart_003E5__7;

        [Token(Token = "0x4002ABA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<ResponseData> _003C_003Eu__1;

        [Token(Token = "0x4002ABB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<T> _003C_003Eu__2;

        [Token(Token = "0x60034AF")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034AF token=0x60034AF RVA=unavailable");
        }

        [Token(Token = "0x60034B0")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034B0 token=0x60034B0 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000728")]
    [CompilerGenerated]
    private struct _003CSendAndHandleRetries_003Ed__37<T> : IAsyncStateMachine
    {
        [Token(Token = "0x4002ABC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002ABD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4002ABE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HTTPTransportManager _003C_003E4__this;

        [Token(Token = "0x4002ABF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BackendRequestParams backRequest;

        [Token(Token = "0x4002AC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private _003C_003Ec__DisplayClass37_0<T> _003C_003E8__1;

        [Token(Token = "0x4002AC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private HTTPRequestResult<T> _003Cresult_003E5__2;

        [Token(Token = "0x4002AC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private BackendException _003CresultException_003E5__3;

        [Token(Token = "0x4002AC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _003CshouldRetry_003E5__4;

        [Token(Token = "0x4002AC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _003CexpectedError_003E5__5;

        [Token(Token = "0x4002AC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4002AC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<HTTPRequestResult<T>> _003C_003Eu__2;

        [Token(Token = "0x4002AC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003CmaxRetries_003E5__6;

        [Token(Token = "0x4002AC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003CcurTry_003E5__7;

        [Token(Token = "0x60034B1")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034B1 token=0x60034B1 RVA=unavailable");
        }

        [Token(Token = "0x60034B2")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034B2 token=0x60034B2 RVA=unavailable");
        }
    }

    [Token(Token = "0x4002A97")]
    private const int IV_LENGTH = 16;

    [Token(Token = "0x4002A98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly byte[] _key;

    [Token(Token = "0x4002A99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly Microsoft.Extensions.ObjectPool.ObjectPool<byte[]> _ivPool;

    [Token(Token = "0x4002A9A")]
    [ThreadStatic]
    private static JsonSerializer _responseJsonSerializer;

    [Token(Token = "0x4002A9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private DateTime _lastSucceedResponse;

    [Token(Token = "0x4002A9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<EBackendErrorCode, string> m_OnSessionError;

    [Token(Token = "0x4002A9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<ERequestErrorHandlingResult> m_OnErrorHandledWithResult;

    [Token(Token = "0x4002A9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_TransportLost;

    [Token(Token = "0x4002A9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_TransportRestored;

    [Token(Token = "0x4002AA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly RequestFailHandler _failHandler;

    [Token(Token = "0x4002AA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private StringBuilder _sendrequestLogSB;

    [Token(Token = "0x4002AA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool WebDiagnosticsEnabled__BackingField;

    [Token(Token = "0x170008C2")]
    public DateTime LastSucceedResponse
    {
        [Token(Token = "0x6003479")]
        [Address(RVA = "0x1C1F850", Offset = "0x1C1E250", VA = "0x181C1F850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003479 token=0x6003479 RVA=0x1C1F850"); }
        [Token(Token = "0x600347A")]
        [Address(RVA = "0x1C1F960", Offset = "0x1C1E360", VA = "0x181C1F960")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600347A token=0x600347A RVA=0x1C1F960"); }
    }

    [Token(Token = "0x170008C3")]
    private ISender _webSender
    {
        [Token(Token = "0x6003483")]
        [Address(RVA = "0x1C20270", Offset = "0x1C1EC70", VA = "0x181C20270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003483 token=0x6003483 RVA=0x1C20270"); }
    }

    [Token(Token = "0x170008C4")]
    private SenderHelper.SenderLogger Logger
    {
        [Token(Token = "0x6003484")]
        [Address(RVA = "0x1C20320", Offset = "0x1C1ED20", VA = "0x181C20320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003484 token=0x6003484 RVA=0x1C20320"); }
    }

    [Token(Token = "0x170008C5")]
    public bool WebDiagnosticsEnabled
    {
        [Token(Token = "0x6003486")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003486 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WebDiagnosticsEnabled__BackingField;
        }
        [Token(Token = "0x6003487")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003487 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WebDiagnosticsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x14000075")]
    public event Action<EBackendErrorCode, string> OnSessionError
    {
        [Token(Token = "0x600347B")]
        [Address(RVA = "0x1C1FA70", Offset = "0x1C1E470", VA = "0x181C1FA70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600347B token=0x600347B RVA=0x1C1FA70"); }
        [Token(Token = "0x600347C")]
        [Address(RVA = "0x1C1FB80", Offset = "0x1C1E580", VA = "0x181C1FB80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600347C token=0x600347C RVA=0x1C1FB80"); }
    }

    [Token(Token = "0x14000076")]
    public event Action<ERequestErrorHandlingResult> OnErrorHandledWithResult
    {
        [Token(Token = "0x600347D")]
        [Address(RVA = "0x1C1FC90", Offset = "0x1C1E690", VA = "0x181C1FC90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600347D token=0x600347D RVA=0x1C1FC90"); }
        [Token(Token = "0x600347E")]
        [Address(RVA = "0x1C1FDA0", Offset = "0x1C1E7A0", VA = "0x181C1FDA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600347E token=0x600347E RVA=0x1C1FDA0"); }
    }

    [Token(Token = "0x14000077")]
    public event Action TransportLost
    {
        [Token(Token = "0x600347F")]
        [Address(RVA = "0x1C1FEB0", Offset = "0x1C1E8B0", VA = "0x181C1FEB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600347F token=0x600347F RVA=0x1C1FEB0"); }
        [Token(Token = "0x6003480")]
        [Address(RVA = "0x1C1FFA0", Offset = "0x1C1E9A0", VA = "0x181C1FFA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003480 token=0x6003480 RVA=0x1C1FFA0"); }
    }

    [Token(Token = "0x14000078")]
    public event Action TransportRestored
    {
        [Token(Token = "0x6003481")]
        [Address(RVA = "0x1C20090", Offset = "0x1C1EA90", VA = "0x181C20090")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003481 token=0x6003481 RVA=0x1C20090"); }
        [Token(Token = "0x6003482")]
        [Address(RVA = "0x1C20180", Offset = "0x1C1EB80", VA = "0x181C20180")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003482 token=0x6003482 RVA=0x1C20180"); }
    }

    [Token(Token = "0x6003475")]
    [Address(RVA = "0x1C1EA00", Offset = "0x1C1D400", VA = "0x181C1EA00")]
    static HTTPTransportManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003475 token=0x6003475 RVA=0x1C1EA00");
    }

    [Token(Token = "0x6003476")]
    [Address(RVA = "0x1C1ECA0", Offset = "0x1C1D6A0", VA = "0x181C1ECA0")]
    private static string GetEncryptionAlgorithm(IDictionary<string, string> responseHeaders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003476 token=0x6003476 RVA=0x1C1ECA0");
    }

    [Token(Token = "0x6003477")]
    [Address(RVA = "0x1C1EDB0", Offset = "0x1C1D7B0", VA = "0x181C1EDB0")]
    private byte[] Decrypt(byte[] data, string encryption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003477 token=0x6003477 RVA=0x1C1EDB0");
    }

    [Token(Token = "0x6003478")]
    [Address(RVA = "0x1C1F200", Offset = "0x1C1DC00", VA = "0x181C1F200")]
    private static byte[] DecryptFromBytesAES(byte[] cipherText, int cipherBytesLength, byte[] Key, byte[] IV)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003478 token=0x6003478 RVA=0x1C1F200");
    }

    [Token(Token = "0x6003485")]
    [Address(RVA = "0x1C20370", Offset = "0x1C1ED70", VA = "0x181C20370")]
    internal HTTPTransportManager(string appVersion, [Optional] [CanBeNull] string phpSessionId, [Optional] RequestFailHandler failHandler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003485 token=0x6003485 RVA=0x1C20370");
    }

    [Token(Token = "0x6003488")]
    [AsyncStateMachine(typeof(_003CSendAndHandleRetries_003Ed__37<>))]
    public Task<T> SendAndHandleRetries<T>(BackendRequestParams backRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003488 token=0x6003488 RVA=unavailable");
    }

    [Token(Token = "0x6003489")]
    [Address(RVA = "0x1C205C0", Offset = "0x1C1EFC0", VA = "0x181C205C0")]
    private void LogRequest(BackendRequestParams backRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003489 token=0x6003489 RVA=0x1C205C0");
    }

    [Token(Token = "0x600348A")]
    [Address(RVA = "0x1C207F0", Offset = "0x1C1F1F0", VA = "0x181C207F0")]
    public static string ToString(IDictionary<string, string> responseHeaders, string separator = "\n")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600348A token=0x600348A RVA=0x1C207F0");
    }

    [Token(Token = "0x600348B")]
    [AsyncStateMachine(typeof(_003CExecuteRequest_003Ed__40<>))]
    private Task<HTTPRequestResult<T>> ExecuteRequest<T>(BackendRequestParams backRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600348B token=0x600348B RVA=unavailable");
    }

    [Token(Token = "0x600348C")]
    [Address(RVA = "0x1C20940", Offset = "0x1C1F340", VA = "0x181C20940")]
    private void NotifyTransportLost(HTTPNetworkException exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600348C token=0x600348C RVA=0x1C20940");
    }

    [Token(Token = "0x600348D")]
    [Address(RVA = "0x1C20A00", Offset = "0x1C1F400", VA = "0x181C20A00")]
    private void NotifyTransportRestored()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600348D token=0x600348D RVA=0x1C20A00");
    }

    [Token(Token = "0x600348E")]
    [Address(RVA = "0x1C20A70", Offset = "0x1C1F470", VA = "0x181C20A70")]
    private void RunConnectionDiagnostics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600348E token=0x600348E RVA=0x1C20A70");
    }

    [Token(Token = "0x600348F")]
    [Address(RVA = "0x1C20CB0", Offset = "0x1C1F6B0", VA = "0x181C20CB0")]
    private Dictionary<string, string> CreateHeadersForRequest(BackendRequestParams bRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600348F token=0x600348F RVA=0x1C20CB0");
    }

    [Token(Token = "0x6003490")]
    [Address(RVA = "0x1C211D0", Offset = "0x1C1FBD0", VA = "0x181C211D0")]
    private void UpdatePhpSessionId(IDictionary<string, string> responseHeaders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003490 token=0x6003490 RVA=0x1C211D0");
    }

    [Token(Token = "0x6003491")]
    [Address(RVA = "0x1C21AC0", Offset = "0x1C204C0", VA = "0x181C21AC0")]
    private static bool TryExtractPhpSessionId(string setCookieValue, out string phpSessionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003491 token=0x6003491 RVA=0x1C21AC0");
    }

    [Token(Token = "0x6003492")]
    private T ExtractZippedResponseResult<T>(BackendRequestParams backRequest, ResponseData backResponse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003492 token=0x6003492 RVA=unavailable");
    }

    [Token(Token = "0x6003493")]
    [Address(RVA = "0x1C21DF0", Offset = "0x1C207F0", VA = "0x181C21DF0")]
    private static string ReadZippedResponseText(ResponseData backResponse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003493 token=0x6003493 RVA=0x1C21DF0");
    }

    [Token(Token = "0x6003494")]
    private T ExtractResponseResult<T>(BackendRequestParams backRequest, JsonReader jsonReader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003494 token=0x6003494 RVA=unavailable");
    }

    [Token(Token = "0x6003495")]
    [Address(RVA = "0x1C22110", Offset = "0x1C20B10", VA = "0x181C22110")]
    private static JsonSerializer GetResponseJsonSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003495 token=0x6003495 RVA=0x1C22110");
    }

    [Token(Token = "0x6003496")]
    [CompilerGenerated]
    private ERequestErrorHandlingResult _003CSendAndHandleRetries_003Eg__HandleGenericException_007C37_0<T>(
        int code,
        string message,
        ref _003C_003Ec__DisplayClass37_0<T> P_2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003496 token=0x6003496 RVA=unavailable");
    }

    [Token(Token = "0x6003497")]
    [CompilerGenerated]
    private ERequestErrorHandlingResult _003CSendAndHandleRetries_003Eg__HandleNetworkException_007C37_1<T>(
        HTTPNetworkException netwExc,
        ref _003C_003Ec__DisplayClass37_0<T> P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003497 token=0x6003497 RVA=unavailable");
    }
}
