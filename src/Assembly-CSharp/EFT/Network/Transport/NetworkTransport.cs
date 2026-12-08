// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Network.Statistics;
using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D2A")]
public class NetworkTransport
{
    [Token(Token = "0x400F3E3")]
    [FieldOffset(Offset = "0x0")]
    private static NetworkTransport _instance;

    [Token(Token = "0x400F3E4")]
    [FieldOffset(Offset = "0x10")]
    private int _hostIndex;

    [Token(Token = "0x400F3E5")]
    [FieldOffset(Offset = "0x18")]
    private Dictionary<int, NetworkHostThread> _hosts;

    [Token(Token = "0x17002AEF")]
    public static NetworkTransport instance
    {
        [Token(Token = "0x6011797")]
        [Address(RVA = "0x1056300", Offset = "0x1054D00", VA = "0x181056300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011797 token=0x6011797 RVA=0x1056300"); }
    }

    [Token(Token = "0x6011798")]
    [Address(RVA = "0x1056480", Offset = "0x1054E80", VA = "0x181056480")]
    public int AddHost(NetworkConnectConfiguration configuration, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011798 token=0x6011798 RVA=0x1056480");
    }

    [Token(Token = "0x6011799")]
    [Address(RVA = "0x1056580", Offset = "0x1054F80", VA = "0x181056580")]
    public void RemoveHost(int hostIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011799 token=0x6011799 RVA=0x1056580");
    }

    [Token(Token = "0x601179A")]
    [Address(RVA = "0x1056630", Offset = "0x1055030", VA = "0x181056630")]
    public void SetNetworkCryptography(EFT.Network.NetworkConnection connection, BaseNetworkCryptography networkCryptography)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601179A token=0x601179A RVA=0x1056630");
    }

    [Token(Token = "0x601179B")]
    [Address(RVA = "0x10566D0", Offset = "0x10550D0", VA = "0x1810566D0")]
    public void RemoveNetworkCryptography(EFT.Network.NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601179B token=0x601179B RVA=0x10566D0");
    }

    [Token(Token = "0x601179C")]
    [Address(RVA = "0x1056760", Offset = "0x1055160", VA = "0x181056760")]
    public void SetConnectionSilenced(EFT.Network.NetworkConnection connection, bool silenced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601179C token=0x601179C RVA=0x1056760");
    }

    [Token(Token = "0x601179D")]
    [Address(RVA = "0x1056800", Offset = "0x1055200", VA = "0x181056800")]
    public int Connect(int hostIndex, string address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601179D token=0x601179D RVA=0x1056800");
    }

    [Token(Token = "0x601179E")]
    [Address(RVA = "0x1056A60", Offset = "0x1055460", VA = "0x181056A60")]
    public void Disconnect(int hostIndex, int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601179E token=0x601179E RVA=0x1056A60");
    }

    [Token(Token = "0x601179F")]
    [Address(RVA = "0x1056B50", Offset = "0x1055550", VA = "0x181056B50")]
    public void Send(int hostIndex, int connectionIndex, NetworkChannel channel, byte[] buffer, int bufferCount, bool needEncrypt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601179F token=0x601179F RVA=0x1056B50");
    }

    [Token(Token = "0x60117A0")]
    [Address(RVA = "0x1056C90", Offset = "0x1055690", VA = "0x181056C90")]
    public void SendPooled(int hostIndex, int connectionIndex, NetworkChannel channel, ArraySegment<byte> buffer, bool needEncrypt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A0 token=0x60117A0 RVA=0x1056C90");
    }

    [Token(Token = "0x60117A1")]
    [Address(RVA = "0x1056E30", Offset = "0x1055830", VA = "0x181056E30")]
    public bool Receive(
        int hostIndex,
        out int connectionIndex,
        out NetworkChannel channel,
        out NetworkSystemMessageType messageType,
        ref byte[] buffer,
        out int bufferCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A1 token=0x60117A1 RVA=0x1056E30");
    }

    [Token(Token = "0x60117A2")]
    [Address(RVA = "0x1057050", Offset = "0x1055A50", VA = "0x181057050")]
    public bool ReceiveMessage(int hostIndex, out int connectionIndex, out NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A2 token=0x60117A2 RVA=0x1057050");
    }

    [Token(Token = "0x60117A3")]
    [Address(RVA = "0x1057150", Offset = "0x1055B50", VA = "0x181057150")]
    public bool TryDequeueReceiveError(int hostIndex, out int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A3 token=0x60117A3 RVA=0x1057150");
    }

    [Token(Token = "0x60117A4")]
    [Address(RVA = "0x1057280", Offset = "0x1055C80", VA = "0x181057280")]
    public void GetConnectionInfo(int hostIndex, int connectionIndex, out string address, out int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A4 token=0x60117A4 RVA=0x1057280");
    }

    [Token(Token = "0x60117A5")]
    [Address(RVA = "0x1057490", Offset = "0x1055E90", VA = "0x181057490")]
    public NetworkConnectionStatistics GetStatistics(int hostIndex, int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A5 token=0x60117A5 RVA=0x1057490");
    }

    [Token(Token = "0x60117A6")]
    [Address(RVA = "0x10575E0", Offset = "0x1055FE0", VA = "0x1810575E0")]
    public DisconnectionInformation GetDisconnectionReason(int hostIndex, int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A6 token=0x60117A6 RVA=0x10575E0");
    }

    [Token(Token = "0x60117A7")]
    [Address(RVA = "0x1057780", Offset = "0x1056180", VA = "0x181057780")]
    public int GetRtt(int hostIndex, int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A7 token=0x60117A7 RVA=0x1057780");
    }

    [Token(Token = "0x60117A8")]
    [Address(RVA = "0x10578A0", Offset = "0x10562A0", VA = "0x1810578A0")]
    public int GetLossPercent(int hostIndex, int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A8 token=0x60117A8 RVA=0x10578A0");
    }

    [Token(Token = "0x60117A9")]
    [Address(RVA = "0x10579C0", Offset = "0x10563C0", VA = "0x1810579C0")]
    public int GetLossCount(int hostIndex, int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117A9 token=0x60117A9 RVA=0x10579C0");
    }

    [Token(Token = "0x60117AA")]
    [Address(RVA = "0x1057AE0", Offset = "0x10564E0", VA = "0x181057AE0")]
    public void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117AA token=0x60117AA RVA=0x1057AE0");
    }

    [Token(Token = "0x60117AB")]
    [Address(RVA = "0x1057CE0", Offset = "0x10566E0", VA = "0x181057CE0")]
    public NetworkTransport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117AB token=0x60117AB RVA=0x1057CE0");
    }
}
