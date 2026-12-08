// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Comfort.Net.Monitoring;
using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x200001D")]
public static class TcpClientFactory
{
    [Token(Token = "0x200001E")]
    [CompilerGenerated]
    private sealed class _E00A
    {
        [Token(Token = "0x400002D")]
        [FieldOffset(Offset = "0x10")]
        public ConnectionAcceptor _E000;

        [Token(Token = "0x400002E")]
        [FieldOffset(Offset = "0x18")]
        public NetClientMonitor _E001;

        [Token(Token = "0x600006D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E00A()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006D token=0x600006D RVA=0x6C2000");
        }

        [Token(Token = "0x600006E")]
        [Address(RVA = "0x2775500", Offset = "0x2773F00", VA = "0x182775500")]
        internal _E012 _E000(_E002._E003 _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006E token=0x600006E RVA=0x2775500");
        }
    }

    [Token(Token = "0x600006C")]
    [Address(RVA = "0x2775180", Offset = "0x2773B80", VA = "0x182775180")]
    public static ITcpClient CreateClient(ConnectionAcceptor acceptor, IUnityScheduller scheduller, bool softReconnect = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=0x2775180");
    }
}
