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
using kcp2k;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D1E")]
public class NetworkConnection
{
    [Token(Token = "0x400F39B")]
    [FieldOffset(Offset = "0x10")]
    private ConnectionState _state;

    [Token(Token = "0x400F39C")]
    [FieldOffset(Offset = "0x18")]
    private UdpSocket _socket;

    [Token(Token = "0x400F39D")]
    [FieldOffset(Offset = "0x20")]
    private IPEndPointNonAlloc _socketAddress;

    [Token(Token = "0x400F39E")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string Address__BackingField;

    [Token(Token = "0x400F39F")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly int Port__BackingField;

    [Token(Token = "0x400F3A0")]
    [FieldOffset(Offset = "0x38")]
    private Kcp _kcp;

    [Token(Token = "0x400F3A1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly NetworkConnectConfiguration Configuration__BackingField;

    [Token(Token = "0x400F3A2")]
    [FieldOffset(Offset = "0x48")]
    private readonly Stopwatch _stopwatch;

    [Token(Token = "0x400F3A3")]
    [FieldOffset(Offset = "0x50")]
    private readonly NetworkStatistics _networkStatistics;

    [Token(Token = "0x400F3A4")]
    [FieldOffset(Offset = "0x58")]
    public uint LastReceiveTime;

    [Token(Token = "0x400F3A5")]
    [FieldOffset(Offset = "0x5C")]
    private uint _lastPingTime;

    [Token(Token = "0x400F3A6")]
    [FieldOffset(Offset = "0x60")]
    private uint _lastLoseTime;

    [Token(Token = "0x400F3A7")]
    private const int CHANNEL_HEADER_SIZE = 1;

    [Token(Token = "0x400F3A8")]
    private const int INDEX_HEADER_SIZE = 2;

    [Token(Token = "0x400F3A9")]
    private const int TYPE_HEADER_SIZE = 1;

    [Token(Token = "0x400F3AA")]
    [FieldOffset(Offset = "0x68")]
    private readonly byte[] _reliableMessageBuffer;

    [Token(Token = "0x400F3AB")]
    [FieldOffset(Offset = "0x70")]
    private readonly byte[] _messageBuffer;

    [Token(Token = "0x400F3AC")]
    private const int KCP_NO_DELAY = 1;

    [Token(Token = "0x400F3AD")]
    private const int KCP_PROCESSING_INTERVAL = 30;

    [Token(Token = "0x400F3AE")]
    private const int KCP_RESEND = 3;

    [Token(Token = "0x400F3AF")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly int Index__BackingField;

    [Token(Token = "0x400F3B0")]
    [FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private readonly int Hash__BackingField;

    [Token(Token = "0x400F3B1")]
    [FieldOffset(Offset = "0x80")]
    private ushort _unreliableIndex;

    [Token(Token = "0x400F3B2")]
    [FieldOffset(Offset = "0x82")]
    private ushort _prevUnreliableIndex;

    [Token(Token = "0x400F3B3")]
    [FieldOffset(Offset = "0x88")]
    public Queue<NetworkMessagePooled> SendQueue;

    [Token(Token = "0x400F3B4")]
    [FieldOffset(Offset = "0x90")]
    public readonly Queue<NetworkMessagePooled> ReceiveQueue;

    [Token(Token = "0x17002AE1")]
    public NetworkConnectionLogger Logger
    {
        [Token(Token = "0x6011729")]
        [Address(RVA = "0x104A1C0", Offset = "0x1048BC0", VA = "0x18104A1C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011729 token=0x6011729 RVA=0x104A1C0"); }
    }

    [Token(Token = "0x17002AE2")]
    public uint CurrentTime
    {
        [Token(Token = "0x601172A")]
        [Address(RVA = "0x104A1D0", Offset = "0x1048BD0", VA = "0x18104A1D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601172A token=0x601172A RVA=0x104A1D0"); }
    }

    [Token(Token = "0x17002AE3")]
    public string Address
    {
        [Token(Token = "0x601172B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601172B nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Address__BackingField;
        }
    }

    [Token(Token = "0x17002AE4")]
    public int Port
    {
        [Token(Token = "0x601172C")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601172C nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Port__BackingField;
        }
    }

    [Token(Token = "0x17002AE5")]
    public NetworkConnectConfiguration Configuration
    {
        [Token(Token = "0x601172D")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601172D nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Configuration__BackingField;
        }
    }

    [Token(Token = "0x17002AE6")]
    public int Index
    {
        [Token(Token = "0x601172E")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601172E nativeRVA=0x927290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Index__BackingField;
        }
    }

    [Token(Token = "0x17002AE7")]
    public int Hash
    {
        [Token(Token = "0x601172F")]
        [Address(RVA = "0x104A1F0", Offset = "0x1048BF0", VA = "0x18104A1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601172F nativeRVA=0x104A1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Hash__BackingField;
        }
    }

    [Token(Token = "0x6011727")]
    [Address(RVA = "0x104A0F0", Offset = "0x1048AF0", VA = "0x18104A0F0")]
    public static int CreateHash(EndPoint address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011727 token=0x6011727 RVA=0x104A0F0");
    }

    [Token(Token = "0x6011728")]
    [Address(RVA = "0x104A120", Offset = "0x1048B20", VA = "0x18104A120")]
    public void ChangeState(ConnectionState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011728 token=0x6011728 RVA=0x104A120");
    }

    [Token(Token = "0x6011730")]
    [Address(RVA = "0x104A200", Offset = "0x1048C00", VA = "0x18104A200")]
    public NetworkConnection(int index, UdpSocket socket, IPEndPointNonAlloc socketAddress, NetworkConnectConfiguration configuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011730 token=0x6011730 RVA=0x104A200");
    }

    [Token(Token = "0x6011731")]
    [Address(RVA = "0x104A9A0", Offset = "0x10493A0", VA = "0x18104A9A0")]
    private void SetupKcp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011731 token=0x6011731 RVA=0x104A9A0");
    }

    [Token(Token = "0x6011732")]
    [Address(RVA = "0x104AB00", Offset = "0x1049500", VA = "0x18104AB00")]
    public void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011732 token=0x6011732 RVA=0x104AB00");
    }

    [Token(Token = "0x6011733")]
    [Address(RVA = "0x104AC70", Offset = "0x1049670", VA = "0x18104AC70")]
    public void Disconnect(byte reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011733 token=0x6011733 RVA=0x104AC70");
    }

    [Token(Token = "0x6011734")]
    [Address(RVA = "0x104ADE0", Offset = "0x10497E0", VA = "0x18104ADE0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011734 token=0x6011734 RVA=0x104ADE0");
    }

    [Token(Token = "0x6011735")]
    [Address(RVA = "0x104AE30", Offset = "0x1049830", VA = "0x18104AE30")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011735 token=0x6011735 RVA=0x104AE30");
    }

    [Token(Token = "0x6011736")]
    [Address(RVA = "0x104AE60", Offset = "0x1049860", VA = "0x18104AE60")]
    public void KcpUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011736 token=0x6011736 RVA=0x104AE60");
    }

    [Token(Token = "0x6011737")]
    [Address(RVA = "0x104AEE0", Offset = "0x10498E0", VA = "0x18104AEE0")]
    public void HandlePingReceiving(byte[] buffer, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011737 token=0x6011737 RVA=0x104AEE0");
    }

    [Token(Token = "0x6011738")]
    [Address(RVA = "0x104AFB0", Offset = "0x10499B0", VA = "0x18104AFB0")]
    public void HandlePongReceiving(byte[] buffer, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011738 token=0x6011738 RVA=0x104AFB0");
    }

    [Token(Token = "0x6011739")]
    [Address(RVA = "0x104B070", Offset = "0x1049A70", VA = "0x18104B070")]
    public void HandleDisconnectReceiving(byte[] buffer, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011739 token=0x6011739 RVA=0x104B070");
    }

    [Token(Token = "0x601173A")]
    [Address(RVA = "0x104B280", Offset = "0x1049C80", VA = "0x18104B280")]
    public void ReturnConnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601173A token=0x601173A RVA=0x104B280");
    }

    [Token(Token = "0x601173B")]
    [Address(RVA = "0x104B3C0", Offset = "0x1049DC0", VA = "0x18104B3C0")]
    public void ReturnDisconnect(byte reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601173B token=0x601173B RVA=0x104B3C0");
    }

    [Token(Token = "0x601173C")]
    [Address(RVA = "0x104B4A0", Offset = "0x1049EA0", VA = "0x18104B4A0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601173C token=0x601173C RVA=0x104B4A0");
    }

    [Token(Token = "0x601173D")]
    [Address(RVA = "0x104B590", Offset = "0x1049F90", VA = "0x18104B590")]
    public void SendConnect(bool syn, bool asc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601173D token=0x601173D RVA=0x104B590");
    }

    [Token(Token = "0x601173E")]
    [Address(RVA = "0x104B940", Offset = "0x104A340", VA = "0x18104B940")]
    public void SendDisconnect(byte reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601173E token=0x601173E RVA=0x104B940");
    }

    [Token(Token = "0x601173F")]
    [Address(RVA = "0x104BB70", Offset = "0x104A570", VA = "0x18104BB70")]
    public void SendPing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601173F token=0x601173F RVA=0x104BB70");
    }

    [Token(Token = "0x6011740")]
    [Address(RVA = "0x104BC70", Offset = "0x104A670", VA = "0x18104BC70")]
    public void HandleDeadLink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011740 token=0x6011740 RVA=0x104BC70");
    }

    [Token(Token = "0x6011741")]
    [Address(RVA = "0x104BDF0", Offset = "0x104A7F0", VA = "0x18104BDF0")]
    public void HandlePing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011741 token=0x6011741 RVA=0x104BDF0");
    }

    [Token(Token = "0x6011742")]
    [Address(RVA = "0x104BF30", Offset = "0x104A930", VA = "0x18104BF30")]
    public void HandleOverflow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011742 token=0x6011742 RVA=0x104BF30");
    }

    [Token(Token = "0x6011743")]
    [Address(RVA = "0x104C3B0", Offset = "0x104ADB0", VA = "0x18104C3B0")]
    private void HandleStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011743 token=0x6011743 RVA=0x104C3B0");
    }

    [Token(Token = "0x6011744")]
    [Address(RVA = "0x104C650", Offset = "0x104B050", VA = "0x18104C650")]
    public void WriteStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011744 token=0x6011744 RVA=0x104C650");
    }

    [Token(Token = "0x6011745")]
    [Address(RVA = "0x104CA50", Offset = "0x104B450", VA = "0x18104CA50")]
    public void GetInformation(out string address, out int port, out byte error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011745 token=0x6011745 RVA=0x104CA50");
    }

    [Token(Token = "0x6011746")]
    [Address(RVA = "0x104CAB0", Offset = "0x104B4B0", VA = "0x18104CAB0")]
    public int GetRtt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011746 token=0x6011746 RVA=0x104CAB0");
    }

    [Token(Token = "0x6011747")]
    [Address(RVA = "0x104CAE0", Offset = "0x104B4E0", VA = "0x18104CAE0")]
    public int GetLossPercent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011747 token=0x6011747 RVA=0x104CAE0");
    }

    [Token(Token = "0x6011748")]
    [Address(RVA = "0x104CB20", Offset = "0x104B520", VA = "0x18104CB20")]
    public int GetLossCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011748 token=0x6011748 RVA=0x104CB20");
    }

    [Token(Token = "0x6011749")]
    [Address(RVA = "0x104CB50", Offset = "0x104B550", VA = "0x18104CB50")]
    public void Send(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011749 token=0x6011749 RVA=0x104CB50");
    }

    [Token(Token = "0x601174A")]
    [Address(RVA = "0x104CB80", Offset = "0x104B580", VA = "0x18104CB80")]
    public void SendFinite(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601174A token=0x601174A RVA=0x104CB80");
    }

    [Token(Token = "0x601174B")]
    [Address(RVA = "0x104CBC0", Offset = "0x104B5C0", VA = "0x18104CBC0")]
    public void SendUnreliable(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601174B token=0x601174B RVA=0x104CBC0");
    }

    [Token(Token = "0x601174C")]
    [Address(RVA = "0x104D130", Offset = "0x104BB30", VA = "0x18104D130")]
    private void SendReliableInitial(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601174C token=0x601174C RVA=0x104D130");
    }

    [Token(Token = "0x601174D")]
    [Address(RVA = "0x104D660", Offset = "0x104C060", VA = "0x18104D660")]
    private void SendReliableFinite(byte[] buffer, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601174D token=0x601174D RVA=0x104D660");
    }

    [Token(Token = "0x601174E")]
    [Address(RVA = "0x104D840", Offset = "0x104C240", VA = "0x18104D840")]
    private void SendRaw(byte[] buffer, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601174E token=0x601174E RVA=0x104D840");
    }

    [Token(Token = "0x601174F")]
    [Address(RVA = "0x104D9A0", Offset = "0x104C3A0", VA = "0x18104D9A0")]
    public bool Receive(out NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601174F token=0x601174F RVA=0x104D9A0");
    }

    [Token(Token = "0x6011750")]
    [Address(RVA = "0x104DAD0", Offset = "0x104C4D0", VA = "0x18104DAD0")]
    public void HandelReceive(byte[] buffer, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011750 token=0x6011750 RVA=0x104DAD0");
    }

    [Token(Token = "0x6011751")]
    [Address(RVA = "0x104DD70", Offset = "0x104C770", VA = "0x18104DD70")]
    private void HandelReceiveUnreliable(byte[] buffer, int bufferSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011751 token=0x6011751 RVA=0x104DD70");
    }

    [Token(Token = "0x6011752")]
    [Address(RVA = "0x104DF90", Offset = "0x104C990", VA = "0x18104DF90")]
    private void HandelReceiveReliableInitial(byte[] buffer, int bufferSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011752 token=0x6011752 RVA=0x104DF90");
    }

    [Token(Token = "0x6011753")]
    [Address(RVA = "0x104E380", Offset = "0x104CD80", VA = "0x18104E380")]
    public void HandelReceiveReliableFinite()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011753 token=0x6011753 RVA=0x104E380");
    }

    [Token(Token = "0x6011754")]
    [Address(RVA = "0x104E6C0", Offset = "0x104D0C0", VA = "0x18104E6C0")]
    public NetworkConnectionStatistics GetStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011754 token=0x6011754 RVA=0x104E6C0");
    }
}
