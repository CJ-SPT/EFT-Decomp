// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C7")]
public sealed class CreateCorpsePacket
{
    [Token(Token = "0x400E73E")]
    [FieldOffset(Offset = "0x10")]
    public int PlayeRaidId;

    [Token(Token = "0x400E73F")]
    [FieldOffset(Offset = "0x14")]
    public CorpseImpulse CorpseImpulse;

    [Token(Token = "0x400E740")]
    [FieldOffset(Offset = "0x40")]
    public EBodyPart LastDamagedBodyPart;

    [Token(Token = "0x400E741")]
    [FieldOffset(Offset = "0x44")]
    public EDamageType LastDamageType;

    [Token(Token = "0x400E742")]
    [FieldOffset(Offset = "0x48")]
    public ItemDescriptor Equipment;

    [Token(Token = "0x400E743")]
    [FieldOffset(Offset = "0x50")]
    public List<DetailTraumaStageState> DetailTraumaStages;

    [Token(Token = "0x601049B")]
    [Address(RVA = "0xF0B7F0", Offset = "0xF0A1F0", VA = "0x180F0B7F0")]
    public byte[] Serialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601049B token=0x601049B RVA=0xF0B7F0");
    }

    [Token(Token = "0x601049C")]
    [Address(RVA = "0xF0BB00", Offset = "0xF0A500", VA = "0x180F0BB00")]
    public static CreateCorpsePacket Deserialize(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601049C token=0x601049C RVA=0xF0BB00");
    }

    [Token(Token = "0x601049D")]
    [Address(RVA = "0xF0BF50", Offset = "0xF0A950", VA = "0x180F0BF50")]
    private void WriteDetailTraumaStages(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601049D token=0x601049D RVA=0xF0BF50");
    }

    [Token(Token = "0x601049E")]
    [Address(RVA = "0xF0C110", Offset = "0xF0AB10", VA = "0x180F0C110")]
    private static List<DetailTraumaStageState> ReadDetailTraumaStages(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601049E token=0x601049E RVA=0xF0C110");
    }

    [Token(Token = "0x601049F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CreateCorpsePacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601049F token=0x601049F RVA=0x6C2000");
    }
}
