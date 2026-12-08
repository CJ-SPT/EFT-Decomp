// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001705")]
public class ConnectionConfig
{
    [Token(Token = "0x4008935")]
    private const int g_MinPacketSize = 128;

    [Token(Token = "0x4008936")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private ushort m_PacketSize;

    [Token(Token = "0x4008937")]
    [FieldOffset(Offset = "0x12")]
    [SerializeField]
    private ushort m_FragmentSize;

    [Token(Token = "0x4008938")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private uint m_ResendTimeout;

    [Token(Token = "0x4008939")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private uint m_DisconnectTimeout;

    [Token(Token = "0x400893A")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private uint m_ConnectTimeout;

    [Token(Token = "0x400893B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private uint m_MinUpdateTimeout;

    [Token(Token = "0x400893C")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private uint m_PingTimeout;

    [Token(Token = "0x400893D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private uint m_ReducedPingTimeout;

    [Token(Token = "0x400893E")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private uint m_AllCostTimeout;

    [Token(Token = "0x400893F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private byte m_NetworkDropThreshold;

    [Token(Token = "0x4008940")]
    [FieldOffset(Offset = "0x31")]
    [SerializeField]
    private byte m_OverflowDropThreshold;

    [Token(Token = "0x4008941")]
    [FieldOffset(Offset = "0x32")]
    [SerializeField]
    private byte m_MaxConnectionAttempt;

    [Token(Token = "0x4008942")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private uint m_AckDelay;

    [Token(Token = "0x4008943")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private uint m_SendDelay;

    [Token(Token = "0x4008944")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private ushort m_MaxCombinedReliableMessageSize;

    [Token(Token = "0x4008945")]
    [FieldOffset(Offset = "0x3E")]
    [SerializeField]
    private ushort m_MaxCombinedReliableMessageCount;

    [Token(Token = "0x4008946")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private ushort m_MaxSentMessageQueueSize;

    [Token(Token = "0x4008947")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private ConnectionAcksType m_AcksType;

    [Token(Token = "0x4008948")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private bool m_UsePlatformSpecificProtocols;

    [Token(Token = "0x4008949")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private uint m_InitialBandwidth;

    [Token(Token = "0x400894A")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float m_BandwidthPeakFactor;

    [Token(Token = "0x400894B")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private ushort m_WebSocketReceiveBufferMaxSize;

    [Token(Token = "0x400894C")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private uint m_UdpSocketReceiveBufferMaxSize;

    [Token(Token = "0x400894D")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private string m_SSLCertFilePath;

    [Token(Token = "0x400894E")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private string m_SSLPrivateKeyFilePath;

    [Token(Token = "0x400894F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private string m_SSLCAFilePath;

    [Token(Token = "0x4008950")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    internal List<ChannelQOS> m_Channels;

    [Token(Token = "0x4008951")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    internal List<List<byte>> m_SharedOrderChannels;

    [Token(Token = "0x17001670")]
    public ushort PacketSize
    {
        [Token(Token = "0x600961A")]
        [Address(RVA = "0x760300", Offset = "0x75ED00", VA = "0x180760300")]
        get
        {
            // Reimplemented token=0x0600961A nativeRVA=0x760300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_PacketSize;
        }
        [Token(Token = "0x600961B")]
        [Address(RVA = "0x760310", Offset = "0x75ED10", VA = "0x180760310")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600961B token=0x600961B RVA=0x760310"); }
    }

    [Token(Token = "0x17001671")]
    public ushort FragmentSize
    {
        [Token(Token = "0x600961C")]
        [Address(RVA = "0x24F5C40", Offset = "0x24F4640", VA = "0x1824F5C40")]
        get
        {
            // Reimplemented token=0x0600961C nativeRVA=0x24F5C40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_FragmentSize;
        }
        [Token(Token = "0x600961D")]
        [Address(RVA = "0x24F5C50", Offset = "0x24F4650", VA = "0x1824F5C50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600961D token=0x600961D RVA=0x24F5C50"); }
    }

    [Token(Token = "0x17001672")]
    public uint ResendTimeout
    {
        [Token(Token = "0x600961E")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get
        {
            // Reimplemented token=0x0600961E nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_ResendTimeout;
        }
        [Token(Token = "0x600961F")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        set
        {
            // Reimplemented token=0x0600961F nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_ResendTimeout = value;
        }
    }

    [Token(Token = "0x17001673")]
    public uint DisconnectTimeout
    {
        [Token(Token = "0x6009620")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06009620 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_DisconnectTimeout;
        }
        [Token(Token = "0x6009621")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        set
        {
            // Reimplemented token=0x06009621 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_DisconnectTimeout = value;
        }
    }

    [Token(Token = "0x17001674")]
    public uint ConnectTimeout
    {
        [Token(Token = "0x6009622")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x06009622 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_ConnectTimeout;
        }
        [Token(Token = "0x6009623")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        set
        {
            // Reimplemented token=0x06009623 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_ConnectTimeout = value;
        }
    }

    [Token(Token = "0x17001675")]
    public uint MinUpdateTimeout
    {
        [Token(Token = "0x6009624")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06009624 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_MinUpdateTimeout;
        }
        [Token(Token = "0x6009625")]
        [Address(RVA = "0x24F9C10", Offset = "0x24F8610", VA = "0x1824F9C10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009625 token=0x6009625 RVA=0x24F9C10"); }
    }

    [Token(Token = "0x17001676")]
    public uint PingTimeout
    {
        [Token(Token = "0x6009626")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x06009626 nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_PingTimeout;
        }
        [Token(Token = "0x6009627")]
        [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
        set
        {
            // Reimplemented token=0x06009627 nativeRVA=0x871A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_PingTimeout = value;
        }
    }

    [Token(Token = "0x17001677")]
    public uint ReducedPingTimeout
    {
        [Token(Token = "0x6009628")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x06009628 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_ReducedPingTimeout;
        }
        [Token(Token = "0x6009629")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        set
        {
            // Reimplemented token=0x06009629 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_ReducedPingTimeout = value;
        }
    }

    [Token(Token = "0x17001678")]
    public uint AllCostTimeout
    {
        [Token(Token = "0x600962A")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get
        {
            // Reimplemented token=0x0600962A nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_AllCostTimeout;
        }
        [Token(Token = "0x600962B")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        set
        {
            // Reimplemented token=0x0600962B nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_AllCostTimeout = value;
        }
    }

    [Token(Token = "0x17001679")]
    public byte NetworkDropThreshold
    {
        [Token(Token = "0x600962C")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x0600962C nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_NetworkDropThreshold;
        }
        [Token(Token = "0x600962D")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        set
        {
            // Reimplemented token=0x0600962D nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_NetworkDropThreshold = value;
        }
    }

    [Token(Token = "0x1700167A")]
    public byte OverflowDropThreshold
    {
        [Token(Token = "0x600962E")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        get
        {
            // Reimplemented token=0x0600962E nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_OverflowDropThreshold;
        }
        [Token(Token = "0x600962F")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
        set
        {
            // Reimplemented token=0x0600962F nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_OverflowDropThreshold = value;
        }
    }

    [Token(Token = "0x1700167B")]
    public byte MaxConnectionAttempt
    {
        [Token(Token = "0x6009630")]
        [Address(RVA = "0xD5CA20", Offset = "0xD5B420", VA = "0x180D5CA20")]
        get
        {
            // Reimplemented token=0x06009630 nativeRVA=0xD5CA20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_MaxConnectionAttempt;
        }
        [Token(Token = "0x6009631")]
        [Address(RVA = "0xD5CA30", Offset = "0xD5B430", VA = "0x180D5CA30")]
        set
        {
            // Reimplemented token=0x06009631 nativeRVA=0xD5CA30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_MaxConnectionAttempt = value;
        }
    }

    [Token(Token = "0x1700167C")]
    public uint AckDelay
    {
        [Token(Token = "0x6009632")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        get
        {
            // Reimplemented token=0x06009632 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_AckDelay;
        }
        [Token(Token = "0x6009633")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        set
        {
            // Reimplemented token=0x06009633 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_AckDelay = value;
        }
    }

    [Token(Token = "0x1700167D")]
    public uint SendDelay
    {
        [Token(Token = "0x6009634")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x06009634 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_SendDelay;
        }
        [Token(Token = "0x6009635")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        set
        {
            // Reimplemented token=0x06009635 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_SendDelay = value;
        }
    }

    [Token(Token = "0x1700167E")]
    public ushort MaxCombinedReliableMessageSize
    {
        [Token(Token = "0x6009636")]
        [Address(RVA = "0x24F9C80", Offset = "0x24F8680", VA = "0x1824F9C80")]
        get
        {
            // Reimplemented token=0x06009636 nativeRVA=0x24F9C80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_MaxCombinedReliableMessageSize;
        }
        [Token(Token = "0x6009637")]
        [Address(RVA = "0x24F9C90", Offset = "0x24F8690", VA = "0x1824F9C90")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009637 token=0x6009637 RVA=0x24F9C90"); }
    }

    [Token(Token = "0x1700167F")]
    public ushort MaxCombinedReliableMessageCount
    {
        [Token(Token = "0x6009638")]
        [Address(RVA = "0x24F9CA0", Offset = "0x24F86A0", VA = "0x1824F9CA0")]
        get
        {
            // Reimplemented token=0x06009638 nativeRVA=0x24F9CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_MaxCombinedReliableMessageCount;
        }
        [Token(Token = "0x6009639")]
        [Address(RVA = "0x24F9CB0", Offset = "0x24F86B0", VA = "0x1824F9CB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009639 token=0x6009639 RVA=0x24F9CB0"); }
    }

    [Token(Token = "0x17001680")]
    public ushort MaxSentMessageQueueSize
    {
        [Token(Token = "0x600963A")]
        [Address(RVA = "0x24F9CC0", Offset = "0x24F86C0", VA = "0x1824F9CC0")]
        get
        {
            // Reimplemented token=0x0600963A nativeRVA=0x24F9CC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_MaxSentMessageQueueSize;
        }
        [Token(Token = "0x600963B")]
        [Address(RVA = "0x24F9CD0", Offset = "0x24F86D0", VA = "0x1824F9CD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600963B token=0x600963B RVA=0x24F9CD0"); }
    }

    [Token(Token = "0x17001681")]
    public ConnectionAcksType AcksType
    {
        [Token(Token = "0x600963C")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        get
        {
            // Reimplemented token=0x0600963C nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_AcksType;
        }
        [Token(Token = "0x600963D")]
        [Address(RVA = "0x954C00", Offset = "0x953600", VA = "0x180954C00")]
        set
        {
            // Reimplemented token=0x0600963D nativeRVA=0x954C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_AcksType = value;
        }
    }

    [Token(Token = "0x17001682")]
    [Obsolete("IsAcksLong is deprecated. Use AcksType = ConnectionAcksType.Acks64", false)]
    public bool IsAcksLong
    {
        [Token(Token = "0x600963E")]
        [Address(RVA = "0x24F9CE0", Offset = "0x24F86E0", VA = "0x1824F9CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600963E token=0x600963E RVA=0x24F9CE0"); }
        [Token(Token = "0x600963F")]
        [Address(RVA = "0x24F9CF0", Offset = "0x24F86F0", VA = "0x1824F9CF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600963F token=0x600963F RVA=0x24F9CF0"); }
    }

    [Token(Token = "0x17001683")]
    public bool UsePlatformSpecificProtocols
    {
        [Token(Token = "0x6009640")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        get
        {
            // Reimplemented token=0x06009640 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_UsePlatformSpecificProtocols;
        }
        [Token(Token = "0x6009641")]
        [Address(RVA = "0x24F9D10", Offset = "0x24F8710", VA = "0x1824F9D10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009641 token=0x6009641 RVA=0x24F9D10"); }
    }

    [Token(Token = "0x17001684")]
    public uint InitialBandwidth
    {
        [Token(Token = "0x6009642")]
        [Address(RVA = "0xC6E450", Offset = "0xC6CE50", VA = "0x180C6E450")]
        get
        {
            // Reimplemented token=0x06009642 nativeRVA=0xC6E450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_InitialBandwidth;
        }
        [Token(Token = "0x6009643")]
        [Address(RVA = "0xE16DD0", Offset = "0xE157D0", VA = "0x180E16DD0")]
        set
        {
            // Reimplemented token=0x06009643 nativeRVA=0xE16DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_InitialBandwidth = value;
        }
    }

    [Token(Token = "0x17001685")]
    public float BandwidthPeakFactor
    {
        [Token(Token = "0x6009644")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x06009644 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_BandwidthPeakFactor;
        }
        [Token(Token = "0x6009645")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        set
        {
            // Reimplemented token=0x06009645 nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_BandwidthPeakFactor = value;
        }
    }

    [Token(Token = "0x17001686")]
    public ushort WebSocketReceiveBufferMaxSize
    {
        [Token(Token = "0x6009646")]
        [Address(RVA = "0x24F9E00", Offset = "0x24F8800", VA = "0x1824F9E00")]
        get
        {
            // Reimplemented token=0x06009646 nativeRVA=0x24F9E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_WebSocketReceiveBufferMaxSize;
        }
        [Token(Token = "0x6009647")]
        [Address(RVA = "0x24F9E10", Offset = "0x24F8810", VA = "0x1824F9E10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009647 token=0x6009647 RVA=0x24F9E10"); }
    }

    [Token(Token = "0x17001687")]
    public uint UdpSocketReceiveBufferMaxSize
    {
        [Token(Token = "0x6009648")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        get
        {
            // Reimplemented token=0x06009648 nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_UdpSocketReceiveBufferMaxSize;
        }
        [Token(Token = "0x6009649")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        set
        {
            // Reimplemented token=0x06009649 nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.m_UdpSocketReceiveBufferMaxSize = value;
        }
    }

    [Token(Token = "0x17001688")]
    public string SSLCertFilePath
    {
        [Token(Token = "0x600964A")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x0600964A nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_SSLCertFilePath;
        }
        [Token(Token = "0x600964B")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600964B token=0x600964B RVA=0x7227D0"); }
    }

    [Token(Token = "0x17001689")]
    public string SSLPrivateKeyFilePath
    {
        [Token(Token = "0x600964C")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x0600964C nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_SSLPrivateKeyFilePath;
        }
        [Token(Token = "0x600964D")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600964D token=0x600964D RVA=0x722840"); }
    }

    [Token(Token = "0x1700168A")]
    public string SSLCAFilePath
    {
        [Token(Token = "0x600964E")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x0600964E nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_SSLCAFilePath;
        }
        [Token(Token = "0x600964F")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600964F token=0x600964F RVA=0x7228A0"); }
    }

    [Token(Token = "0x1700168B")]
    public int ChannelCount
    {
        [Token(Token = "0x6009650")]
        [Address(RVA = "0x24F9E20", Offset = "0x24F8820", VA = "0x1824F9E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009650 token=0x6009650 RVA=0x24F9E20"); }
    }

    [Token(Token = "0x1700168C")]
    public int SharedOrderChannelCount
    {
        [Token(Token = "0x6009651")]
        [Address(RVA = "0x24F9E70", Offset = "0x24F8870", VA = "0x1824F9E70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009651 token=0x6009651 RVA=0x24F9E70"); }
    }

    [Token(Token = "0x1700168D")]
    public List<ChannelQOS> Channels
    {
        [Token(Token = "0x6009656")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06009656 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_Channels;
        }
    }

    [Token(Token = "0x6009617")]
    [Address(RVA = "0x24F8FF0", Offset = "0x24F79F0", VA = "0x1824F8FF0")]
    public ConnectionConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009617 token=0x6009617 RVA=0x24F8FF0");
    }

    [Token(Token = "0x6009618")]
    [Address(RVA = "0x24F92C0", Offset = "0x24F7CC0", VA = "0x1824F92C0")]
    public ConnectionConfig(ConnectionConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009618 token=0x6009618 RVA=0x24F92C0");
    }

    [Token(Token = "0x6009619")]
    [Address(RVA = "0x24F9A70", Offset = "0x24F8470", VA = "0x1824F9A70")]
    public static void Validate(ConnectionConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009619 token=0x6009619 RVA=0x24F9A70");
    }

    [Token(Token = "0x6009652")]
    [Address(RVA = "0x24F9EC0", Offset = "0x24F88C0", VA = "0x1824F9EC0")]
    public byte AddChannel(QosType value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009652 token=0x6009652 RVA=0x24F9EC0");
    }

    [Token(Token = "0x6009653")]
    [Address(RVA = "0x24FA160", Offset = "0x24F8B60", VA = "0x1824FA160")]
    public void MakeChannelsSharedOrder(List<byte> channelIndices)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009653 token=0x6009653 RVA=0x24FA160");
    }

    [Token(Token = "0x6009654")]
    [Address(RVA = "0x24FA550", Offset = "0x24F8F50", VA = "0x1824FA550")]
    public QosType GetChannel(byte idx)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009654 token=0x6009654 RVA=0x24FA550");
    }

    [Token(Token = "0x6009655")]
    [Address(RVA = "0x24FA630", Offset = "0x24F9030", VA = "0x1824FA630")]
    public IList<byte> GetSharedOrderChannels(byte idx)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009655 token=0x6009655 RVA=0x24FA630");
    }
}
