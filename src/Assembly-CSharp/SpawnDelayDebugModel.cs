// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000245")]
public struct SpawnDelayDebugModel
{
    [Token(Token = "0x4000BDB")]
    [FieldOffset(Offset = "0x0")]
    public WildSpawnType Role;

    [Token(Token = "0x4000BDC")]
    [FieldOffset(Offset = "0x4")]
    public BotDifficulty Difficulty;

    [Token(Token = "0x4000BDD")]
    [FieldOffset(Offset = "0x8")]
    public int Count;

    [Token(Token = "0x4000BDE")]
    [FieldOffset(Offset = "0x10")]
    public string ZoneName;

    [Token(Token = "0x6000CD8")]
    [Address(RVA = "0x2148370", Offset = "0x2146D70", VA = "0x182148370")]
    public SpawnDelayDebugModel(WildSpawnType role, BotDifficulty difficulty, int count, string zoneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD8 token=0x6000CD8 RVA=0x2148370");
    }

    [Token(Token = "0x6000CD9")]
    [Address(RVA = "0x21483E0", Offset = "0x2146DE0", VA = "0x1821483E0")]
    public static void Serialize(SpawnDelayDebugModel data, IBitWriterStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD9 token=0x6000CD9 RVA=0x21483E0");
    }

    [Token(Token = "0x6000CDA")]
    [Address(RVA = "0x2148530", Offset = "0x2146F30", VA = "0x182148530")]
    public static SpawnDelayDebugModel Deserialize(IBitReaderStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDA token=0x6000CDA RVA=0x2148530");
    }

    [Token(Token = "0x6000CDB")]
    [Address(RVA = "0x2148680", Offset = "0x2147080", VA = "0x182148680", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDB token=0x6000CDB RVA=0x2148680");
    }
}
