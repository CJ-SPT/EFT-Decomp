// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001706")]
public class ChannelQOS
{
    [Token(Token = "0x4008952")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    internal QosType m_Type;

    [Token(Token = "0x4008953")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    internal bool m_BelongsSharedOrderChannel;

    [Token(Token = "0x1700168E")]
    public QosType QOS
    {
        [Token(Token = "0x600965A")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x0600965A nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_Type;
        }
    }

    [Token(Token = "0x1700168F")]
    public bool BelongsToSharedOrderChannel
    {
        [Token(Token = "0x600965B")]
        [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0")]
        get
        {
            // Reimplemented token=0x0600965B nativeRVA=0xBFB2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_BelongsSharedOrderChannel;
        }
    }

    [Token(Token = "0x6009657")]
    [Address(RVA = "0x24FA7A0", Offset = "0x24F91A0", VA = "0x1824FA7A0")]
    public ChannelQOS(QosType value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009657 token=0x6009657 RVA=0x24FA7A0");
    }

    [Token(Token = "0x6009658")]
    [Address(RVA = "0xF0E960", Offset = "0xF0D360", VA = "0x180F0E960")]
    public ChannelQOS()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009658 token=0x6009658 RVA=0xF0E960");
    }

    [Token(Token = "0x6009659")]
    [Address(RVA = "0x24FA7B0", Offset = "0x24F91B0", VA = "0x1824FA7B0")]
    public ChannelQOS(ChannelQOS channel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009659 token=0x6009659 RVA=0x24FA7B0");
    }
}
