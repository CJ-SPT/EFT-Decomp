// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine.Networking;

[Token(Token = "0x2000737")]
internal class UnityWebSender : ISender
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000738")]
    [CompilerGenerated]
    private struct _003CExecuteOperationCoroutine_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x4002B04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002B05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ResponseData> _003C_003Et__builder;

        [Token(Token = "0x4002B06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UnityWebRequest request;

        [Token(Token = "0x4002B07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string url;

        [Token(Token = "0x4002B08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private UnityWebRequestAsyncOperation _003Cwww_003E5__2;

        [Token(Token = "0x4002B09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60034DA")]
        [Address(RVA = "0x1C27020", Offset = "0x1C25A20", VA = "0x181C27020", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034DA token=0x60034DA RVA=0x1C27020");
        }

        [Token(Token = "0x60034DB")]
        [Address(RVA = "0x1C27AE0", Offset = "0x1C264E0", VA = "0x181C27AE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034DB token=0x60034DB RVA=0x1C27AE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000739")]
    [CompilerGenerated]
    private struct _003CWaitResponse_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x4002B0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002B0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ResponseData> _003C_003Et__builder;

        [Token(Token = "0x4002B0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string url;

        [Token(Token = "0x4002B0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string method;

        [Token(Token = "0x4002B0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public byte[] data;

        [Token(Token = "0x4002B0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool headersOnly;

        [Token(Token = "0x4002B10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public int timeoutSeconds;

        [Token(Token = "0x4002B11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Dictionary<string, string> headers;

        [Token(Token = "0x4002B12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public UnityWebSender _003C_003E4__this;

        [Token(Token = "0x4002B13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private UnityWebRequest _003Crequest_003E5__2;

        [Token(Token = "0x4002B14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<ResponseData> _003C_003Eu__1;

        [Token(Token = "0x60034DC")]
        [Address(RVA = "0x1C27B50", Offset = "0x1C26550", VA = "0x181C27B50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034DC token=0x60034DC RVA=0x1C27B50");
        }

        [Token(Token = "0x60034DD")]
        [Address(RVA = "0x1C285C0", Offset = "0x1C26FC0", VA = "0x181C285C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034DD token=0x60034DD RVA=0x1C285C0");
        }
    }

    [Token(Token = "0x60034D7")]
    [Address(RVA = "0x1C26B20", Offset = "0x1C25520", VA = "0x181C26B20", Slot = "4")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D7 token=0x60034D7 RVA=0x1C26B20");
    }

    [Token(Token = "0x60034D8")]
    [Address(RVA = "0x1C26E30", Offset = "0x1C25830", VA = "0x181C26E30")]
    [AsyncStateMachine(typeof(_003CExecuteOperationCoroutine_003Ed__1))]
    private Task<ResponseData> ExecuteOperationCoroutine(string url, UnityWebRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D8 token=0x60034D8 RVA=0x1C26E30");
    }

    [Token(Token = "0x60034D9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UnityWebSender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034D9 token=0x60034D9 RVA=0x6C2000");
    }
}
