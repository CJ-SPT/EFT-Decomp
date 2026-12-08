// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using EFT.Network.Statistics;
using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D22")]
public class NetworkHostThread
{
    [Token(Token = "0x2002D23")]
    private struct ConnectQueueData
    {
        [Token(Token = "0x400F3D3")]
        [FieldOffset(Offset = "0x0")]
        public int Connection;

        [Token(Token = "0x400F3D4")]
        [FieldOffset(Offset = "0x8")]
        public string Address;

        [Token(Token = "0x400F3D5")]
        [FieldOffset(Offset = "0x10")]
        public int Port;
    }

    [Token(Token = "0x2002D24")]
    private struct DisconnectQueueData
    {
        [Token(Token = "0x400F3D6")]
        [FieldOffset(Offset = "0x0")]
        public int Connection;
    }

    [Token(Token = "0x2002D25")]
    private struct ReceiveQueueData
    {
        [Token(Token = "0x400F3D7")]
        [FieldOffset(Offset = "0x0")]
        public int Connection;

        [Token(Token = "0x400F3D8")]
        [FieldOffset(Offset = "0x8")]
        public NetworkMessagePooled Message;
    }

    [Token(Token = "0x2002D26")]
    private struct SendQueueData
    {
        [Token(Token = "0x400F3D9")]
        [FieldOffset(Offset = "0x0")]
        public int Connection;

        [Token(Token = "0x400F3DA")]
        [FieldOffset(Offset = "0x4")]
        public bool NeedEncrypt;

        [Token(Token = "0x400F3DB")]
        [FieldOffset(Offset = "0x5")]
        public NetworkChannel Channel;

        [Token(Token = "0x400F3DC")]
        [FieldOffset(Offset = "0x8")]
        public ArraySegment<byte> Buffer;
    }

    [Token(Token = "0x400F3C6")]
    private const int SLEEP_TIMEOUT = 10;

    [Token(Token = "0x400F3C7")]
    private const int PROCESSING_LIMIT = 2000;

    [Token(Token = "0x400F3C8")]
    private const int MESSAGE_TYPE_OVERHEAD = 2;

    [Token(Token = "0x400F3C9")]
    [FieldOffset(Offset = "0x10")]
    private NetworkHost _networkHost;

    [Token(Token = "0x400F3CA")]
    [FieldOffset(Offset = "0x18")]
    private Thread _thread;

    [Token(Token = "0x400F3CB")]
    [FieldOffset(Offset = "0x20")]
    private readonly ConcurrentQueue<ConnectQueueData> _connectQueue;

    [Token(Token = "0x400F3CC")]
    [FieldOffset(Offset = "0x28")]
    private readonly ConcurrentQueue<DisconnectQueueData> _disconnectQueue;

    [Token(Token = "0x400F3CD")]
    [FieldOffset(Offset = "0x30")]
    private readonly ConcurrentQueue<ReceiveQueueData> _receiveQueue;

    [Token(Token = "0x400F3CE")]
    [FieldOffset(Offset = "0x38")]
    private readonly ConcurrentQueue<SendQueueData> _sendQueue;

    [Token(Token = "0x400F3CF")]
    [FieldOffset(Offset = "0x40")]
    private readonly ConcurrentQueue<int> _receiveErrorQueue;

    [Token(Token = "0x400F3D0")]
    [FieldOffset(Offset = "0x48")]
    private readonly Dictionary<int, BaseNetworkCryptography> _networkCryptographies;

    [Token(Token = "0x400F3D1")]
    [FieldOffset(Offset = "0x50")]
    private readonly object _lockObject;

    [Token(Token = "0x400F3D2")]
    [FieldOffset(Offset = "0x58")]
    private readonly HashSet<int> _silencedConnections;

    [Token(Token = "0x17002AED")]
    public NetworkConnectionLogger Logger
    {
        [Token(Token = "0x6011770")]
        [Address(RVA = "0x104A1C0", Offset = "0x1048BC0", VA = "0x18104A1C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011770 token=0x6011770 RVA=0x104A1C0"); }
    }

    [Token(Token = "0x17002AEE")]
    public int Index
    {
        [Token(Token = "0x6011771")]
        [Address(RVA = "0x1051370", Offset = "0x104FD70", VA = "0x181051370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011771 token=0x6011771 RVA=0x1051370"); }
    }

    [Token(Token = "0x6011772")]
    [Address(RVA = "0x1051390", Offset = "0x104FD90", VA = "0x181051390")]
    public NetworkHostThread(NetworkConnectConfiguration configuration, int index, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011772 token=0x6011772 RVA=0x1051390");
    }

    [Token(Token = "0x6011773")]
    [Address(RVA = "0x10522A0", Offset = "0x1050CA0", VA = "0x1810522A0")]
    public void SetNetworkCryptography(int connectionId, BaseNetworkCryptography networkCryptography)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011773 token=0x6011773 RVA=0x10522A0");
    }

    [Token(Token = "0x6011774")]
    [Address(RVA = "0x1052430", Offset = "0x1050E30", VA = "0x181052430")]
    public void RemoveNetworkCryptography(int connectionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011774 token=0x6011774 RVA=0x1052430");
    }

    [Token(Token = "0x6011775")]
    [Address(RVA = "0x1052590", Offset = "0x1050F90", VA = "0x181052590")]
    public void SetConnectionSilenced(int connectionId, bool silenced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011775 token=0x6011775 RVA=0x1052590");
    }

    [Token(Token = "0x6011776")]
    [Address(RVA = "0x1052780", Offset = "0x1051180", VA = "0x181052780")]
    private void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011776 token=0x6011776 RVA=0x1052780");
    }

    [Token(Token = "0x6011777")]
    [Address(RVA = "0x1052810", Offset = "0x1051210", VA = "0x181052810")]
    private void RunInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011777 token=0x6011777 RVA=0x1052810");
    }

    [Token(Token = "0x6011778")]
    [Address(RVA = "0x1052E90", Offset = "0x1051890", VA = "0x181052E90")]
    private void ProcessConnectQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011778 token=0x6011778 RVA=0x1052E90");
    }

    [Token(Token = "0x6011779")]
    [Address(RVA = "0x10531E0", Offset = "0x1051BE0", VA = "0x1810531E0")]
    private void ProcessReceivedMessages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011779 token=0x6011779 RVA=0x10531E0");
    }

    [Token(Token = "0x601177A")]
    [Address(RVA = "0x1053350", Offset = "0x1051D50", VA = "0x181053350")]
    private void ProcessReceivedMessage(int index, NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601177A token=0x601177A RVA=0x1053350");
    }

    [Token(Token = "0x601177B")]
    [Address(RVA = "0x1053B80", Offset = "0x1052580", VA = "0x181053B80")]
    private void ProcessSendQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601177B token=0x601177B RVA=0x1053B80");
    }

    [Token(Token = "0x601177C")]
    [Address(RVA = "0x1053D30", Offset = "0x1052730", VA = "0x181053D30")]
    private void SendQueuedData(SendQueueData sendQueueData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601177C token=0x601177C RVA=0x1053D30");
    }

    [Token(Token = "0x601177D")]
    [Address(RVA = "0x1054250", Offset = "0x1052C50", VA = "0x181054250")]
    private void ProcessDisconnectQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601177D token=0x601177D RVA=0x1054250");
    }

    [Token(Token = "0x601177E")]
    [Address(RVA = "0x10545C0", Offset = "0x1052FC0", VA = "0x1810545C0")]
    public int Connect(string address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601177E token=0x601177E RVA=0x10545C0");
    }

    [Token(Token = "0x601177F")]
    [Address(RVA = "0x10547A0", Offset = "0x10531A0", VA = "0x1810547A0")]
    public bool Disconnect(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601177F token=0x601177F RVA=0x10547A0");
    }

    [Token(Token = "0x6011780")]
    [Address(RVA = "0x1054840", Offset = "0x1053240", VA = "0x181054840")]
    public void GetConnectionInfo(int index, out string address, out int port, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011780 token=0x6011780 RVA=0x1054840");
    }

    [Token(Token = "0x6011781")]
    [Address(RVA = "0x10549C0", Offset = "0x10533C0", VA = "0x1810549C0")]
    public int GetRtt(int index, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011781 token=0x6011781 RVA=0x10549C0");
    }

    [Token(Token = "0x6011782")]
    [Address(RVA = "0x1054A90", Offset = "0x1053490", VA = "0x181054A90")]
    public int GetLossPercent(int index, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011782 token=0x6011782 RVA=0x1054A90");
    }

    [Token(Token = "0x6011783")]
    [Address(RVA = "0x1054B60", Offset = "0x1053560", VA = "0x181054B60")]
    public int GetLossCount(int index, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011783 token=0x6011783 RVA=0x1054B60");
    }

    [Token(Token = "0x6011784")]
    [Address(RVA = "0x1054C30", Offset = "0x1053630", VA = "0x181054C30")]
    public bool Send(int connection, NetworkChannel channel, byte[] buffer, int bufferSize, bool needEncrypt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011784 token=0x6011784 RVA=0x1054C30");
    }

    [Token(Token = "0x6011785")]
    [Address(RVA = "0x1054D00", Offset = "0x1053700", VA = "0x181054D00")]
    public bool SendPooled(int connection, NetworkChannel channel, ArraySegment<byte> buffer, bool needEncrypt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011785 token=0x6011785 RVA=0x1054D00");
    }

    [Token(Token = "0x6011786")]
    [Address(RVA = "0x1054D40", Offset = "0x1053740", VA = "0x181054D40")]
    private bool Send(int connection, NetworkChannel channel, ArraySegment<byte> buffer, bool takeOwnership, bool needEncrypt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011786 token=0x6011786 RVA=0x1054D40");
    }

    [Token(Token = "0x6011787")]
    [Address(RVA = "0x1055050", Offset = "0x1053A50", VA = "0x181055050")]
    public bool Receive(
        out int index,
        out NetworkChannel channel,
        out NetworkSystemMessageType systemMessageType,
        ref byte[] buffer,
        out int bufferSize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011787 token=0x6011787 RVA=0x1055050");
    }

    [Token(Token = "0x6011788")]
    [Address(RVA = "0x10551F0", Offset = "0x1053BF0", VA = "0x1810551F0")]
    public bool TryDequeueReceiveError(out int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011788 token=0x6011788 RVA=0x10551F0");
    }

    [Token(Token = "0x6011789")]
    [Address(RVA = "0x10552B0", Offset = "0x1053CB0", VA = "0x1810552B0")]
    public bool ReceiveMessage(out int index, out NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011789 token=0x6011789 RVA=0x10552B0");
    }

    [Token(Token = "0x601178A")]
    [Address(RVA = "0x1055440", Offset = "0x1053E40", VA = "0x181055440")]
    public void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601178A token=0x601178A RVA=0x1055440");
    }

    [Token(Token = "0x601178B")]
    [Address(RVA = "0x1055510", Offset = "0x1053F10", VA = "0x181055510")]
    public NetworkConnectionStatistics GetStatistics(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601178B token=0x601178B RVA=0x1055510");
    }

    [Token(Token = "0x601178C")]
    [Address(RVA = "0x10555E0", Offset = "0x1053FE0", VA = "0x1810555E0")]
    public DisconnectionInformation GetDisconnectionInformation(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601178C token=0x601178C RVA=0x10555E0");
    }
}
