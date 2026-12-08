// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network.Statistics;
using EFT.Network.Transport;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D0A")]
public class NetworkConnection
{
    [Token(Token = "0x400F355")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int HostIndex__BackingField;

    [Token(Token = "0x400F356")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int ConnectionIndex__BackingField;

    [Token(Token = "0x400F357")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string Address__BackingField;

    [Token(Token = "0x400F358")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int Port__BackingField;

    [Token(Token = "0x400F359")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool IsConnected__BackingField;

    [Token(Token = "0x400F35A")]
    public const int MESSAGE_TYPE_OVERHEAD = 2;

    [Token(Token = "0x400F35B")]
    [FieldOffset(Offset = "0x28")]
    private Action<NetworkChannel, short, byte[], int, int> _listenersWithOffset;

    [Token(Token = "0x400F35C")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_PacketProcessingError;

    [Token(Token = "0x17002AD2")]
    public int HostIndex
    {
        [Token(Token = "0x60116A3")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060116A3 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HostIndex__BackingField;
        }
        [Token(Token = "0x60116A4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060116A4 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HostIndex__BackingField = value;
        }
    }

    [Token(Token = "0x17002AD3")]
    public int ConnectionIndex
    {
        [Token(Token = "0x60116A5")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060116A5 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ConnectionIndex__BackingField;
        }
        [Token(Token = "0x60116A6")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060116A6 nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ConnectionIndex__BackingField = value;
        }
    }

    [Token(Token = "0x17002AD4")]
    public string Address
    {
        [Token(Token = "0x60116A7")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060116A7 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Address__BackingField;
        }
        [Token(Token = "0x60116A8")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116A8 token=0x60116A8 RVA=0x759C30"); }
    }

    [Token(Token = "0x17002AD5")]
    public int Port
    {
        [Token(Token = "0x60116A9")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060116A9 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Port__BackingField;
        }
        [Token(Token = "0x60116AA")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060116AA nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Port__BackingField = value;
        }
    }

    [Token(Token = "0x17002AD6")]
    public bool IsConnected
    {
        [Token(Token = "0x60116AB")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060116AB nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsConnected__BackingField;
        }
        [Token(Token = "0x60116AC")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060116AC nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsConnected__BackingField = value;
        }
    }

    [Token(Token = "0x1400039A")]
    public event Action PacketProcessingError
    {
        [Token(Token = "0x60116AE")]
        [Address(RVA = "0x1043800", Offset = "0x1042200", VA = "0x181043800")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116AE token=0x60116AE RVA=0x1043800"); }
        [Token(Token = "0x60116AF")]
        [Address(RVA = "0x10438F0", Offset = "0x10422F0", VA = "0x1810438F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116AF token=0x60116AF RVA=0x10438F0"); }
    }

    [Token(Token = "0x60116AD")]
    [Address(RVA = "0x1043790", Offset = "0x1042190", VA = "0x181043790")]
    public NetworkConnection(int hostIndex, int connectionIndex, string address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116AD token=0x60116AD RVA=0x1043790");
    }

    [Token(Token = "0x60116B0")]
    [Address(RVA = "0xCA0860", Offset = "0xC9F260", VA = "0x180CA0860")]
    public void NotifyPacketProcessingError()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B0 token=0x60116B0 RVA=0xCA0860");
    }

    [Token(Token = "0x60116B1")]
    [Address(RVA = "0x10439E0", Offset = "0x10423E0", VA = "0x1810439E0")]
    public void InvokeMessageListener(NetworkChannel channel, short messageType, byte[] buffer, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B1 token=0x60116B1 RVA=0x10439E0");
    }

    [Token(Token = "0x60116B2")]
    [Address(RVA = "0x1043A10", Offset = "0x1042410", VA = "0x181043A10")]
    public void InvokeMessageListener(NetworkChannel channel, short messageType, byte[] buffer, int bufferOffset, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B2 token=0x60116B2 RVA=0x1043A10");
    }

    [Token(Token = "0x60116B3")]
    [Address(RVA = "0x1043B30", Offset = "0x1042530", VA = "0x181043B30")]
    public void SetNetworkCryptography(BaseNetworkCryptography networkCryptography)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B3 token=0x60116B3 RVA=0x1043B30");
    }

    [Token(Token = "0x60116B4")]
    [Address(RVA = "0x1043BE0", Offset = "0x10425E0", VA = "0x181043BE0")]
    public void RemoveNetworkCryptography()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B4 token=0x60116B4 RVA=0x1043BE0");
    }

    [Token(Token = "0x60116B5")]
    [Address(RVA = "0x1043C80", Offset = "0x1042680", VA = "0x181043C80")]
    public void AddMessageListener(Action<NetworkChannel, short, byte[], int, int> listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B5 token=0x60116B5 RVA=0x1043C80");
    }

    [Token(Token = "0x60116B6")]
    [Address(RVA = "0x1043D80", Offset = "0x1042780", VA = "0x181043D80")]
    public void RemoveMessageListener(Action<NetworkChannel, short, byte[], int, int> listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B6 token=0x60116B6 RVA=0x1043D80");
    }

    [Token(Token = "0x60116B7")]
    [Address(RVA = "0x1043E80", Offset = "0x1042880", VA = "0x181043E80")]
    public void Send(NetworkChannel channel, short messageType, ISerializableMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B7 token=0x60116B7 RVA=0x1043E80");
    }

    [Token(Token = "0x60116B8")]
    [Address(RVA = "0x1044050", Offset = "0x1042A50", VA = "0x181044050")]
    public void Send(NetworkChannel channel, short messageType, ArraySegment<byte> buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B8 token=0x60116B8 RVA=0x1044050");
    }

    [Token(Token = "0x60116B9")]
    [Address(RVA = "0x1044120", Offset = "0x1042B20", VA = "0x181044120")]
    public void Send(NetworkChannel channel, short messageType, byte[] buffer, int bufferOffset, int bufferCount, bool needEncrypt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116B9 token=0x60116B9 RVA=0x1044120");
    }

    [Token(Token = "0x60116BA")]
    [Address(RVA = "0x1044440", Offset = "0x1042E40", VA = "0x181044440")]
    public void Send(NetworkChannel channel, short messageType, byte[] buffer, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116BA token=0x60116BA RVA=0x1044440");
    }

    [Token(Token = "0x60116BB")]
    [Address(RVA = "0x1044470", Offset = "0x1042E70", VA = "0x181044470")]
    public void Send(NetworkChannel channel, short messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116BB token=0x60116BB RVA=0x1044470");
    }

    [Token(Token = "0x60116BC")]
    [Address(RVA = "0x1044530", Offset = "0x1042F30", VA = "0x181044530")]
    public void Send(NetworkChannel channel, byte[] buffer, int bufferCount, bool needEncrypt = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116BC token=0x60116BC RVA=0x1044530");
    }

    [Token(Token = "0x60116BD")]
    [Address(RVA = "0x10446A0", Offset = "0x10430A0", VA = "0x1810446A0")]
    public void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116BD token=0x60116BD RVA=0x10446A0");
    }

    [Token(Token = "0x60116BE")]
    [Address(RVA = "0x10447C0", Offset = "0x10431C0", VA = "0x1810447C0")]
    public NetworkConnectionStatistics GetStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116BE token=0x60116BE RVA=0x10447C0");
    }

    [Token(Token = "0x60116BF")]
    [Address(RVA = "0x1044910", Offset = "0x1043310", VA = "0x181044910")]
    public DisconnectionInformation GetDisconnectionReason()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116BF token=0x60116BF RVA=0x1044910");
    }

    [Token(Token = "0x60116C0")]
    [Address(RVA = "0x1044970", Offset = "0x1043370", VA = "0x181044970")]
    public int GetRtt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C0 token=0x60116C0 RVA=0x1044970");
    }

    [Token(Token = "0x60116C1")]
    [Address(RVA = "0x1044AA0", Offset = "0x10434A0", VA = "0x181044AA0")]
    public int GetLossPercent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C1 token=0x60116C1 RVA=0x1044AA0");
    }

    [Token(Token = "0x60116C2")]
    [Address(RVA = "0x1044BD0", Offset = "0x10435D0", VA = "0x181044BD0")]
    public int GetLossCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C2 token=0x60116C2 RVA=0x1044BD0");
    }
}
