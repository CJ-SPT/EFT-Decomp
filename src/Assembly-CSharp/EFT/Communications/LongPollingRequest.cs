// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT.Communications;

[Token(Token = "0x200238D")]
internal sealed class LongPollingRequest : LongPollingRequestAbstract
{
    [Token(Token = "0x200238E")]
    [CompilerGenerated]
    private sealed class _003CRequest_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400CBD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400CBD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400CBD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LongPollingRequest _003C_003E4__this;

        [Token(Token = "0x400CBD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Uri _003Curi_003E5__2;

        [Token(Token = "0x400CBD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private UnityWebRequest _003Crequest_003E5__3;

        [Token(Token = "0x17002027")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600E243")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E243 token=0x600E243 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002028")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600E245")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E245 token=0x600E245 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600E23F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRequest_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E23F token=0x600E23F RVA=0x6C2010");
        }

        [Token(Token = "0x600E240")]
        [Address(RVA = "0xC8B4F0", Offset = "0xC89EF0", VA = "0x180C8B4F0", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E240 token=0x600E240 RVA=0xC8B4F0");
        }

        [Token(Token = "0x600E241")]
        [Address(RVA = "0xC8B5C0", Offset = "0xC89FC0", VA = "0x180C8B5C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E241 token=0x600E241 RVA=0xC8B5C0");
        }

        [Token(Token = "0x600E242")]
        [Address(RVA = "0xC8CE90", Offset = "0xC8B890", VA = "0x180C8CE90")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E242 token=0x600E242 RVA=0xC8CE90");
        }

        [Token(Token = "0x600E244")]
        [Address(RVA = "0xC8CEF0", Offset = "0xC8B8F0", VA = "0x180C8CEF0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E244 token=0x600E244 RVA=0xC8CEF0");
        }
    }

    [Token(Token = "0x400CBD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Coroutine _requestCoroutine;

    [Token(Token = "0x400CBD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private UnityWebRequest _request;

    [Token(Token = "0x400CBD4")]
    private const int REQUEST_TIMEOUT = 900;

    [Token(Token = "0x17002025")]
    protected override string TypeName
    {
        [Token(Token = "0x600E239")]
        [Address(RVA = "0xC8AE30", Offset = "0xC89830", VA = "0x180C8AE30", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E239 token=0x600E239 RVA=0xC8AE30"); }
    }

    [Token(Token = "0x17002026")]
    public override ENotificationTransportType TransportType
    {
        [Token(Token = "0x600E23B")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E23B token=0x600E23B RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600E23A")]
    [Address(RVA = "0xC8AE70", Offset = "0xC89870", VA = "0x180C8AE70")]
    internal LongPollingRequest(
        [Optional] string uri,
        [Optional] IReadOnlyDictionary<string, string> uriParams,
        [Optional] IReadOnlyDictionary<string, string> requestHeaders
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E23A token=0x600E23A RVA=0xC8AE70");
    }

    [Token(Token = "0x600E23C")]
    [Address(RVA = "0xC8AFA0", Offset = "0xC899A0", VA = "0x180C8AFA0", Slot = "15")]
    protected override void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E23C token=0x600E23C RVA=0xC8AFA0");
    }

    [Token(Token = "0x600E23D")]
    [Address(RVA = "0xC8B220", Offset = "0xC89C20", VA = "0x180C8B220", Slot = "16")]
    protected override void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E23D token=0x600E23D RVA=0xC8B220");
    }

    [Token(Token = "0x600E23E")]
    [Address(RVA = "0xC8B450", Offset = "0xC89E50", VA = "0x180C8B450")]
    [IteratorStateMachine(typeof(_003CRequest_003Ed__10))]
    private IEnumerator Request()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E23E token=0x600E23E RVA=0xC8B450");
    }
}
