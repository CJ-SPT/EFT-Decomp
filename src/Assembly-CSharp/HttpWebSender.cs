// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Il2CppDummyDll;

[Token(Token = "0x200072A")]
internal class HttpWebSender : ISender
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200072B")]
    [CompilerGenerated]
    private struct _003CExecuteOperationCoroutine_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x4002AC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002ACA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ResponseData> _003C_003Et__builder;

        [Token(Token = "0x4002ACB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HttpWebRequest request;

        [Token(Token = "0x4002ACC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool headersOnly;

        [Token(Token = "0x4002ACD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string url;

        [Token(Token = "0x4002ACE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private HttpWebResponse _003Cresponse_003E5__2;

        [Token(Token = "0x4002ACF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<WebResponse> _003C_003Eu__1;

        [Token(Token = "0x4002AD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private string _003CerrorText_003E5__3;

        [Token(Token = "0x4002AD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private HttpStatusCode _003CresponseCode_003E5__4;

        [Token(Token = "0x4002AD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private Dictionary<string, string> _003CresponseHeaders_003E5__5;

        [Token(Token = "0x4002AD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private bool _003CcaptureResponseText_003E5__6;

        [Token(Token = "0x4002AD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private StringBuilder _003CresponseText_003E5__7;

        [Token(Token = "0x4002AD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private byte[] _003Cbuffer_003E5__8;

        [Token(Token = "0x4002AD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private byte[] _003CresponseBytes_003E5__9;

        [Token(Token = "0x4002AD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private int _003CresponseBytesCount_003E5__10;

        [Token(Token = "0x4002AD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private Stream _003CresponseStream_003E5__11;

        [Token(Token = "0x4002AD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private int _003CsanityCounter_003E5__12;

        [Token(Token = "0x4002ADA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private TaskAwaiter<int> _003C_003Eu__2;

        [Token(Token = "0x60034B9")]
        [Address(RVA = "0x1C23310", Offset = "0x1C21D10", VA = "0x181C23310", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034B9 token=0x60034B9 RVA=0x1C23310");
        }

        [Token(Token = "0x60034BA")]
        [Address(RVA = "0x1C24A80", Offset = "0x1C23480", VA = "0x181C24A80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034BA token=0x60034BA RVA=0x1C24A80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200072C")]
    [CompilerGenerated]
    private struct _003CWaitResponse_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x4002ADB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002ADC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ResponseData> _003C_003Et__builder;

        [Token(Token = "0x4002ADD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string url;

        [Token(Token = "0x4002ADE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int timeoutSeconds;

        [Token(Token = "0x4002ADF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string method;

        [Token(Token = "0x4002AE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public byte[] data;

        [Token(Token = "0x4002AE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public HttpWebSender _003C_003E4__this;

        [Token(Token = "0x4002AE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Dictionary<string, string> headers;

        [Token(Token = "0x4002AE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public bool headersOnly;

        [Token(Token = "0x4002AE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private HttpWebRequest _003ChttpRequest_003E5__2;

        [Token(Token = "0x4002AE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Stream _003CdataStream_003E5__3;

        [Token(Token = "0x4002AE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<Stream> _003C_003Eu__1;

        [Token(Token = "0x4002AE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x4002AE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter<ResponseData> _003C_003Eu__3;

        [Token(Token = "0x60034BB")]
        [Address(RVA = "0x1C24AF0", Offset = "0x1C234F0", VA = "0x181C24AF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034BB token=0x60034BB RVA=0x1C24AF0");
        }

        [Token(Token = "0x60034BC")]
        [Address(RVA = "0x1C25B80", Offset = "0x1C24580", VA = "0x181C25B80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034BC token=0x60034BC RVA=0x1C25B80");
        }
    }

    [Token(Token = "0x60034B5")]
    [Address(RVA = "0x1C22C20", Offset = "0x1C21620", VA = "0x181C22C20", Slot = "4")]
    [AsyncStateMachine(typeof(_003CWaitResponse_003Ed__0))]
    public Task<ResponseData> WaitResponse(
        string url,
        byte[] data,
        Dictionary<string, string> headers,
        int timeoutSeconds,
        string method = "POST",
        bool headersOnly = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034B5 token=0x60034B5 RVA=0x1C22C20");
    }

    [Token(Token = "0x60034B6")]
    [Address(RVA = "0x1C22F40", Offset = "0x1C21940", VA = "0x181C22F40")]
    [AsyncStateMachine(typeof(_003CExecuteOperationCoroutine_003Ed__1))]
    private Task<ResponseData> ExecuteOperationCoroutine(string url, HttpWebRequest request, bool headersOnly)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034B6 token=0x60034B6 RVA=0x1C22F40");
    }

    [Token(Token = "0x60034B7")]
    [Address(RVA = "0x1C23170", Offset = "0x1C21B70", VA = "0x181C23170")]
    private bool OnCertificateValidation(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslpolicyerrors)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034B7 token=0x60034B7 RVA=0x1C23170");
    }

    [Token(Token = "0x60034B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HttpWebSender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034B8 token=0x60034B8 RVA=0x6C2000");
    }
}
