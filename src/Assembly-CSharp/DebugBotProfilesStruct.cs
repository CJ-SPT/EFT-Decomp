// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200022A")]
public class DebugBotProfilesStruct
{
    [Token(Token = "0x4000ABB")]
    [FieldOffset(Offset = "0x10")]
    public BotDifficulty[] Dif;

    [Token(Token = "0x4000ABC")]
    [FieldOffset(Offset = "0x18")]
    public WildSpawnType[] Roles;

    [Token(Token = "0x4000ABD")]
    [FieldOffset(Offset = "0x20")]
    public int[] Counts;

    [Token(Token = "0x4000ABE")]
    [FieldOffset(Offset = "0x28")]
    public int TotalCount;

    [Token(Token = "0x4000ABF")]
    [FieldOffset(Offset = "0x2C")]
    public int LoadCount;

    [Token(Token = "0x4000AC0")]
    [FieldOffset(Offset = "0x30")]
    public int TotalBackups;

    [Token(Token = "0x4000AC1")]
    [FieldOffset(Offset = "0x34")]
    public int LastSecondsPeriod;

    [Token(Token = "0x6000C0C")]
    [Address(RVA = "0x1FEB8F0", Offset = "0x1FEA2F0", VA = "0x181FEB8F0")]
    public void SetData(TwoDimensionalDictionary<WildSpawnType, BotDifficulty, IntContainer> listRole)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C0C token=0x6000C0C RVA=0x1FEB8F0");
    }

    [Token(Token = "0x6000C0D")]
    [Address(RVA = "0x1FEBD50", Offset = "0x1FEA750", VA = "0x181FEBD50")]
    public static DebugBotProfilesStruct Deserialize(IBitReaderStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C0D token=0x6000C0D RVA=0x1FEBD50");
    }

    [Token(Token = "0x6000C0E")]
    [Address(RVA = "0x1FEC1C0", Offset = "0x1FEABC0", VA = "0x181FEC1C0")]
    public string MessageInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C0E token=0x6000C0E RVA=0x1FEC1C0");
    }

    [Token(Token = "0x6000C0F")]
    [Address(RVA = "0x1FEC540", Offset = "0x1FEAF40", VA = "0x181FEC540")]
    public static void Serialize(DebugBotProfilesStruct data, IBitWriterStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C0F token=0x6000C0F RVA=0x1FEC540");
    }

    [Token(Token = "0x6000C10")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DebugBotProfilesStruct()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C10 token=0x6000C10 RVA=0x6C2000");
    }
}
