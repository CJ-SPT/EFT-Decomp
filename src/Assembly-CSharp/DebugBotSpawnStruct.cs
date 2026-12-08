// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200022B")]
public struct DebugBotSpawnStruct
{
    [Token(Token = "0x4000AC2")]
    [FieldOffset(Offset = "0x0")]
    public int Alive;

    [Token(Token = "0x4000AC3")]
    [FieldOffset(Offset = "0x4")]
    public int ProfileWait;

    [Token(Token = "0x4000AC4")]
    [FieldOffset(Offset = "0x8")]
    public int SpawnBundlesWait;

    [Token(Token = "0x4000AC5")]
    [FieldOffset(Offset = "0xC")]
    public int Delayed;

    [Token(Token = "0x4000AC6")]
    [FieldOffset(Offset = "0x10")]
    public int SpawnProcess;

    [Token(Token = "0x4000AC7")]
    [FieldOffset(Offset = "0x14")]
    public int Hour;

    [Token(Token = "0x4000AC8")]
    [FieldOffset(Offset = "0x18")]
    public int DelayedGroups;

    [Token(Token = "0x4000AC9")]
    [FieldOffset(Offset = "0x20")]
    public SpawnDelayDebugModel[] DelayDebugModels;

    [Token(Token = "0x6000C11")]
    [Address(RVA = "0x1FEC820", Offset = "0x1FEB220", VA = "0x181FEC820")]
    public DebugBotSpawnStruct(
        int alive,
        int profileWait,
        int delayed,
        int spawnProcess,
        int bundlesProcess,
        int hour,
        List<ISpawnDelayModel> delayModels
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C11 token=0x6000C11 RVA=0x1FEC820");
    }

    [Token(Token = "0x6000C12")]
    [Address(RVA = "0x1FECD80", Offset = "0x1FEB780", VA = "0x181FECD80")]
    public static void Serialize(DebugBotSpawnStruct data, IBitWriterStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C12 token=0x6000C12 RVA=0x1FECD80");
    }

    [Token(Token = "0x6000C13")]
    [Address(RVA = "0x1FED110", Offset = "0x1FEBB10", VA = "0x181FED110")]
    public static DebugBotSpawnStruct Deserialize(IBitReaderStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C13 token=0x6000C13 RVA=0x1FED110");
    }
}
