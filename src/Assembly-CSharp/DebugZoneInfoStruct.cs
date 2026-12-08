// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200023D")]
public struct DebugZoneInfoStruct
{
    [Token(Token = "0x4000BB0")]
    public const int OFFSET = 1;

    [Token(Token = "0x4000BB1")]
    [FieldOffset(Offset = "0x0")]
    private static int BLOCK_LIMIT;

    [Token(Token = "0x4000BB2")]
    [FieldOffset(Offset = "0x0")]
    public int wildTypesCount;

    [Token(Token = "0x4000BB3")]
    [FieldOffset(Offset = "0x4")]
    public int ZonesCount;

    [Token(Token = "0x4000BB4")]
    [FieldOffset(Offset = "0x8")]
    public string[] Names;

    [Token(Token = "0x4000BB5")]
    [FieldOffset(Offset = "0x10")]
    public int[][] Blocks;

    [Token(Token = "0x4000BB6")]
    [FieldOffset(Offset = "0x4")]
    private static int WILD_COUNT;

    [Token(Token = "0x17000347")]
    public int Count
    {
        [Token(Token = "0x6000CBE")]
        [Address(RVA = "0x1FF9F20", Offset = "0x1FF8920", VA = "0x181FF9F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBE token=0x6000CBE RVA=0x1FF9F20"); }
    }

    [Token(Token = "0x6000CBD")]
    [Address(RVA = "0x1FF9820", Offset = "0x1FF8220", VA = "0x181FF9820")]
    public DebugZoneInfoStruct(Dictionary<IBotZone, HashSet<WildSpawnType>> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBD token=0x6000CBD RVA=0x1FF9820");
    }

    [Token(Token = "0x6000CBF")]
    [Address(RVA = "0x1FF9F40", Offset = "0x1FF8940", VA = "0x181FF9F40")]
    public static void Serialize(DebugZoneInfoStruct data, IBitWriterStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBF token=0x6000CBF RVA=0x1FF9F40");
    }

    [Token(Token = "0x6000CC0")]
    [Address(RVA = "0x1FFA1F0", Offset = "0x1FF8BF0", VA = "0x181FFA1F0")]
    public static DebugZoneInfoStruct Deserialize(IBitReaderStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC0 token=0x6000CC0 RVA=0x1FFA1F0");
    }

    [Token(Token = "0x6000CC1")]
    [Address(RVA = "0x1FFA560", Offset = "0x1FF8F60", VA = "0x181FFA560")]
    static DebugZoneInfoStruct()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC1 token=0x6000CC1 RVA=0x1FFA560");
    }
}
