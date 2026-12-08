// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001704")]
public class HostTopology
{
    [Token(Token = "0x400892F")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private ConnectionConfig m_DefConfig;

    [Token(Token = "0x4008930")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private int m_MaxDefConnections;

    [Token(Token = "0x4008931")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<ConnectionConfig> m_SpecialConnections;

    [Token(Token = "0x4008932")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ushort m_ReceivedMessagePoolSize;

    [Token(Token = "0x4008933")]
    [FieldOffset(Offset = "0x2A")]
    [SerializeField]
    private ushort m_SentMessagePoolSize;

    [Token(Token = "0x4008934")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float m_MessagePoolSizeGrowthFactor;

    [Token(Token = "0x17001669")]
    public ConnectionConfig DefaultConfig
    {
        [Token(Token = "0x600960B")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600960B nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_DefConfig;
        }
    }

    [Token(Token = "0x1700166A")]
    public int MaxDefaultConnections
    {
        [Token(Token = "0x600960C")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x0600960C nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_MaxDefConnections;
        }
    }

    [Token(Token = "0x1700166B")]
    public int SpecialConnectionConfigsCount
    {
        [Token(Token = "0x600960D")]
        [Address(RVA = "0x24F8CA0", Offset = "0x24F76A0", VA = "0x1824F8CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600960D token=0x600960D RVA=0x24F8CA0"); }
    }

    [Token(Token = "0x1700166C")]
    public List<ConnectionConfig> SpecialConnectionConfigs
    {
        [Token(Token = "0x600960E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600960E nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_SpecialConnections;
        }
    }

    [Token(Token = "0x1700166D")]
    public ushort ReceivedMessagePoolSize
    {
        [Token(Token = "0x6009610")]
        [Address(RVA = "0x1226BC0", Offset = "0x12255C0", VA = "0x181226BC0")]
        get
        {
            // Reimplemented token=0x06009610 nativeRVA=0x1226BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_ReceivedMessagePoolSize;
        }
        [Token(Token = "0x6009611")]
        [Address(RVA = "0x1226BD0", Offset = "0x12255D0", VA = "0x181226BD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009611 token=0x6009611 RVA=0x1226BD0"); }
    }

    [Token(Token = "0x1700166E")]
    public ushort SentMessagePoolSize
    {
        [Token(Token = "0x6009612")]
        [Address(RVA = "0x24F8DD0", Offset = "0x24F77D0", VA = "0x1824F8DD0")]
        get
        {
            // Reimplemented token=0x06009612 nativeRVA=0x24F8DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_SentMessagePoolSize;
        }
        [Token(Token = "0x6009613")]
        [Address(RVA = "0x24F8DE0", Offset = "0x24F77E0", VA = "0x1824F8DE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009613 token=0x6009613 RVA=0x24F8DE0"); }
    }

    [Token(Token = "0x1700166F")]
    public float MessagePoolSizeGrowthFactor
    {
        [Token(Token = "0x6009614")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x06009614 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_MessagePoolSizeGrowthFactor;
        }
        [Token(Token = "0x6009615")]
        [Address(RVA = "0x24F8DF0", Offset = "0x24F77F0", VA = "0x1824F8DF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009615 token=0x6009615 RVA=0x24F8DF0"); }
    }

    [Token(Token = "0x6009609")]
    [Address(RVA = "0x24F8820", Offset = "0x24F7220", VA = "0x1824F8820")]
    public HostTopology(ConnectionConfig defaultConfig, int maxDefaultConnections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009609 token=0x6009609 RVA=0x24F8820");
    }

    [Token(Token = "0x600960A")]
    [Address(RVA = "0x24F8BE0", Offset = "0x24F75E0", VA = "0x1824F8BE0")]
    private HostTopology()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600960A token=0x600960A RVA=0x24F8BE0");
    }

    [Token(Token = "0x600960F")]
    [Address(RVA = "0x24F8CF0", Offset = "0x24F76F0", VA = "0x1824F8CF0")]
    public ConnectionConfig GetSpecialConnectionConfig(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600960F token=0x600960F RVA=0x24F8CF0");
    }

    [Token(Token = "0x6009616")]
    [Address(RVA = "0x24F8E80", Offset = "0x24F7880", VA = "0x1824F8E80")]
    public int AddSpecialConnectionConfig(ConnectionConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009616 token=0x6009616 RVA=0x24F8E80");
    }
}
