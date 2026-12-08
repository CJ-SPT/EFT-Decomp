// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using EFT.Network.Statistics;
using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D21")]
public class NetworkHost
{
    [Token(Token = "0x400F3B9")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<int, NetworkConnection> _connectionsByIndex;

    [Token(Token = "0x400F3BA")]
    [FieldOffset(Offset = "0x18")]
    private Dictionary<int, NetworkConnection> _connectionsByHash;

    [Token(Token = "0x400F3BB")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<int, DisconnectionInformation> _disconnectionInformationByIndex;

    [Token(Token = "0x400F3BC")]
    [FieldOffset(Offset = "0x28")]
    private int _connectionsIndex;

    [Token(Token = "0x400F3BD")]
    [FieldOffset(Offset = "0x30")]
    private UdpSocket _socket;

    [Token(Token = "0x400F3BE")]
    [FieldOffset(Offset = "0x38")]
    private IPEndPointNonAlloc _address;

    [Token(Token = "0x400F3BF")]
    [FieldOffset(Offset = "0x40")]
    private IPEndPoint _copyAddress;

    [Token(Token = "0x400F3C0")]
    [FieldOffset(Offset = "0x48")]
    private NetworkConnectConfiguration _configuration;

    [Token(Token = "0x400F3C1")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly int Index__BackingField;

    [Token(Token = "0x400F3C2")]
    [FieldOffset(Offset = "0x58")]
    private readonly byte[] _buffer;

    [Token(Token = "0x400F3C3")]
    [FieldOffset(Offset = "0x60")]
    private int _bufferCount;

    [Token(Token = "0x400F3C4")]
    [FieldOffset(Offset = "0x68")]
    private Stopwatch _timeoutSw;

    [Token(Token = "0x400F3C5")]
    [FieldOffset(Offset = "0x70")]
    private List<NetworkConnection> _connectionsToRemove;

    [Token(Token = "0x17002AE9")]
    public NetworkConnectionLogger Logger
    {
        [Token(Token = "0x6011757")]
        [Address(RVA = "0x104A1C0", Offset = "0x1048BC0", VA = "0x18104A1C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011757 token=0x6011757 RVA=0x104A1C0"); }
    }

    [Token(Token = "0x17002AEA")]
    public int NextConnectionIndex
    {
        [Token(Token = "0x6011758")]
        [Address(RVA = "0x104EA60", Offset = "0x104D460", VA = "0x18104EA60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011758 token=0x6011758 RVA=0x104EA60"); }
    }

    [Token(Token = "0x17002AEB")]
    public int Index
    {
        [Token(Token = "0x6011759")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011759 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Index__BackingField;
        }
    }

    [Token(Token = "0x17002AEC")]
    private bool ConnectionLimitExceeded
    {
        [Token(Token = "0x601175B")]
        [Address(RVA = "0x104EFE0", Offset = "0x104D9E0", VA = "0x18104EFE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601175B token=0x601175B RVA=0x104EFE0"); }
    }

    [Token(Token = "0x601175A")]
    [Address(RVA = "0x104EA70", Offset = "0x104D470", VA = "0x18104EA70")]
    public NetworkHost(NetworkConnectConfiguration configuration, int index, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601175A token=0x601175A RVA=0x104EA70");
    }

    [Token(Token = "0x601175C")]
    [Address(RVA = "0x104F040", Offset = "0x104DA40", VA = "0x18104F040")]
    private bool TryGetConnectionByIndex(int key, out NetworkConnection connection, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601175C token=0x601175C RVA=0x104F040");
    }

    [Token(Token = "0x601175D")]
    [Address(RVA = "0x104F0C0", Offset = "0x104DAC0", VA = "0x18104F0C0")]
    private bool TryGetConnectionByAddress(EndPoint address, out NetworkConnection connection, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601175D token=0x601175D RVA=0x104F0C0");
    }

    [Token(Token = "0x601175E")]
    [Address(RVA = "0x104F160", Offset = "0x104DB60", VA = "0x18104F160")]
    private bool TryGetConnection(Dictionary<int, NetworkConnection> dictionary, int key, out NetworkConnection connection, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601175E token=0x601175E RVA=0x104F160");
    }

    [Token(Token = "0x601175F")]
    [Address(RVA = "0x104F1F0", Offset = "0x104DBF0", VA = "0x18104F1F0")]
    private NetworkConnection AddConnection(int index, IPEndPointNonAlloc address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601175F token=0x601175F RVA=0x104F1F0");
    }

    [Token(Token = "0x6011760")]
    [Address(RVA = "0x104F3A0", Offset = "0x104DDA0", VA = "0x18104F3A0")]
    private void RemoveConnection(NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011760 token=0x6011760 RVA=0x104F3A0");
    }

    [Token(Token = "0x6011761")]
    [Address(RVA = "0x104F440", Offset = "0x104DE40", VA = "0x18104F440")]
    private void CompleteRemovalConnection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011761 token=0x6011761 RVA=0x104F440");
    }

    [Token(Token = "0x6011762")]
    [Address(RVA = "0x104F650", Offset = "0x104E050", VA = "0x18104F650")]
    private void HandleDisconnected(NetworkConnection connection, ArraySegment<byte> buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011762 token=0x6011762 RVA=0x104F650");
    }

    [Token(Token = "0x6011763")]
    [Address(RVA = "0x104F8C0", Offset = "0x104E2C0", VA = "0x18104F8C0")]
    public int Connect(int index, string address, int port, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011763 token=0x6011763 RVA=0x104F8C0");
    }

    [Token(Token = "0x6011764")]
    [Address(RVA = "0x104FBC0", Offset = "0x104E5C0", VA = "0x18104FBC0")]
    public bool Disconnect(int index, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011764 token=0x6011764 RVA=0x104FBC0");
    }

    [Token(Token = "0x6011765")]
    [Address(RVA = "0x104FC70", Offset = "0x104E670", VA = "0x18104FC70")]
    public void GetConnectionInfo(int index, out string address, out int port, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011765 token=0x6011765 RVA=0x104FC70");
    }

    [Token(Token = "0x6011766")]
    [Address(RVA = "0x104FDD0", Offset = "0x104E7D0", VA = "0x18104FDD0")]
    public int GetRtt(int index, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011766 token=0x6011766 RVA=0x104FDD0");
    }

    [Token(Token = "0x6011767")]
    [Address(RVA = "0x104FE90", Offset = "0x104E890", VA = "0x18104FE90")]
    public int GetLossPercent(int index, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011767 token=0x6011767 RVA=0x104FE90");
    }

    [Token(Token = "0x6011768")]
    [Address(RVA = "0x104FF50", Offset = "0x104E950", VA = "0x18104FF50")]
    public int GetLossCount(int index, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011768 token=0x6011768 RVA=0x104FF50");
    }

    [Token(Token = "0x6011769")]
    [Address(RVA = "0x1050010", Offset = "0x104EA10", VA = "0x181050010")]
    public int EarlyUpdate(float maxSpendTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011769 token=0x6011769 RVA=0x1050010");
    }

    [Token(Token = "0x601176A")]
    [Address(RVA = "0x1050710", Offset = "0x104F110", VA = "0x181050710")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601176A token=0x601176A RVA=0x1050710");
    }

    [Token(Token = "0x601176B")]
    [Address(RVA = "0x1050A70", Offset = "0x104F470", VA = "0x181050A70")]
    public bool Send(int index, NetworkMessagePooled message, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601176B token=0x601176B RVA=0x1050A70");
    }

    [Token(Token = "0x601176C")]
    [Address(RVA = "0x1050BF0", Offset = "0x104F5F0", VA = "0x181050BF0")]
    public bool Receive(out int index, out NetworkMessagePooled message, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601176C token=0x601176C RVA=0x1050BF0");
    }

    [Token(Token = "0x601176D")]
    [Address(RVA = "0x1051130", Offset = "0x104FB30", VA = "0x181051130")]
    public void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601176D token=0x601176D RVA=0x1051130");
    }

    [Token(Token = "0x601176E")]
    [Address(RVA = "0x10511A0", Offset = "0x104FBA0", VA = "0x1810511A0")]
    public NetworkConnectionStatistics GetStatistics(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601176E token=0x601176E RVA=0x10511A0");
    }

    [Token(Token = "0x601176F")]
    [Address(RVA = "0x1051260", Offset = "0x104FC60", VA = "0x181051260")]
    public DisconnectionInformation GetDisconnectionInformation(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601176F token=0x601176F RVA=0x1051260");
    }
}
