// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.ComponentModel;
using System.IO;
using BitPacking;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Mirror;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2001A8A")]
[JsonConverter(typeof(MongoIDConverter))]
[TypeConverter(typeof(MongoIdTypeConverter))]
[BinaryReaderCompatible("ReadMongoId", "WriteMongoId")]
public readonly struct MongoID : IComparable<MongoID>, IEquatable<MongoID>
{
    [Token(Token = "0x4009BBC")]
    public const string DEFAULT_MONGO_ID = "000000000000000000000000";

    [Token(Token = "0x4009BBD")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Random _random;

    [Token(Token = "0x4009BBE")]
    [FieldOffset(Offset = "0x8")]
    private static readonly ulong _processId;

    [Token(Token = "0x4009BBF")]
    [FieldOffset(Offset = "0x10")]
    private static uint _newIdCounter;

    [Token(Token = "0x4009BC0")]
    [FieldOffset(Offset = "0x0")]
    private readonly uint _timeStamp;

    [Token(Token = "0x4009BC1")]
    [FieldOffset(Offset = "0x8")]
    private readonly ulong _counter;

    [Token(Token = "0x4009BC2")]
    [FieldOffset(Offset = "0x10")]
    private readonly string _stringID;

    [Token(Token = "0x170019CF")]
    private static uint TimeStamp
    {
        [Token(Token = "0x600AE4E")]
        [Address(RVA = "0x7EEC30", Offset = "0x7ED630", VA = "0x1807EEC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE4E token=0x600AE4E RVA=0x7EEC30"); }
    }

    [Token(Token = "0x170019D0")]
    private static ulong NewProcessId
    {
        [Token(Token = "0x600AE4F")]
        [Address(RVA = "0x7EED20", Offset = "0x7ED720", VA = "0x1807EED20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE4F token=0x600AE4F RVA=0x7EED20"); }
    }

    [Token(Token = "0x600AE50")]
    [Address(RVA = "0x7EEDE0", Offset = "0x7ED7E0", VA = "0x1807EEDE0")]
    public static MongoID Generate(bool newProcessId = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE50 token=0x600AE50 RVA=0x7EEDE0");
    }

    [Token(Token = "0x600AE51")]
    [Address(RVA = "0x7EEE10", Offset = "0x7ED810", VA = "0x1807EEE10")]
    private static string ConvertToString(uint timeStamp, ulong counter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE51 token=0x600AE51 RVA=0x7EEE10");
    }

    [Token(Token = "0x600AE52")]
    [Address(RVA = "0x7EEFF0", Offset = "0x7ED9F0", VA = "0x1807EEFF0")]
    private static uint ConvertTimeStamp(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE52 token=0x600AE52 RVA=0x7EEFF0");
    }

    [Token(Token = "0x600AE53")]
    [Address(RVA = "0x7EF140", Offset = "0x7EDB40", VA = "0x1807EF140")]
    private static ulong ConvertCounter(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE53 token=0x600AE53 RVA=0x7EF140");
    }

    [Token(Token = "0x600AE54")]
    [Address(RVA = "0x7EF290", Offset = "0x7EDC90", VA = "0x1807EF290")]
    [JsonConstructor]
    public MongoID([JsonProperty("$value")] string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE54 token=0x600AE54 RVA=0x7EF290");
    }

    [Token(Token = "0x600AE55")]
    [Address(RVA = "0x7EF610", Offset = "0x7EE010", VA = "0x1807EF610")]
    private MongoID(uint timeStamp, ulong counter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE55 token=0x600AE55 RVA=0x7EF610");
    }

    [Token(Token = "0x600AE56")]
    [Address(RVA = "0x7EF790", Offset = "0x7EE190", VA = "0x1807EF790")]
    private MongoID(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE56 token=0x600AE56 RVA=0x7EF790");
    }

    [Token(Token = "0x600AE57")]
    [Address(RVA = "0x7EF980", Offset = "0x7EE380", VA = "0x1807EF980")]
    private MongoID(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE57 token=0x600AE57 RVA=0x7EF980");
    }

    [Token(Token = "0x600AE58")]
    [Address(RVA = "0x7EFB40", Offset = "0x7EE540", VA = "0x1807EFB40")]
    public MongoID(bool newProcessId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE58 token=0x600AE58 RVA=0x7EFB40");
    }

    [Token(Token = "0x600AE59")]
    [Address(RVA = "0x7EFD20", Offset = "0x7EE720", VA = "0x1807EFD20")]
    public MongoID(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE59 token=0x600AE59 RVA=0x7EFD20");
    }

    [Token(Token = "0x600AE5A")]
    [Address(RVA = "0x7EFFE0", Offset = "0x7EE9E0", VA = "0x1807EFFE0")]
    private MongoID(MongoID source, int increment, bool newTimestamp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE5A token=0x600AE5A RVA=0x7EFFE0");
    }

    [Token(Token = "0x600AE5B")]
    [Address(RVA = "0x7F0270", Offset = "0x7EEC70", VA = "0x1807F0270")]
    private MongoID(IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE5B token=0x600AE5B RVA=0x7F0270");
    }

    [Token(Token = "0x600AE5C")]
    [Address(RVA = "0x7F0430", Offset = "0x7EEE30", VA = "0x1807F0430")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE5C token=0x600AE5C RVA=0x7F0430");
    }

    [Token(Token = "0x600AE5D")]
    [Address(RVA = "0x7F0570", Offset = "0x7EEF70", VA = "0x1807F0570")]
    public MongoID Next()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE5D token=0x600AE5D RVA=0x7F0570");
    }

    [Token(Token = "0x600AE5E")]
    [Address(RVA = "0x7F05C0", Offset = "0x7EEFC0", VA = "0x1807F05C0")]
    public MongoID Add(int increment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE5E token=0x600AE5E RVA=0x7F05C0");
    }

    [Token(Token = "0x600AE5F")]
    [Address(RVA = "0x7F0610", Offset = "0x7EF010", VA = "0x1807F0610")]
    public bool IsSameSequence(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE5F token=0x600AE5F RVA=0x7F0610");
    }

    [Token(Token = "0x600AE60")]
    [Address(RVA = "0x7F0640", Offset = "0x7EF040", VA = "0x1807F0640")]
    public MongoID Combine(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE60 token=0x600AE60 RVA=0x7F0640");
    }

    [Token(Token = "0x600AE61")]
    [Address(RVA = "0x7F0680", Offset = "0x7EF080", VA = "0x1807F0680")]
    public static MongoID Read(IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE61 token=0x600AE61 RVA=0x7F0680");
    }

    [Token(Token = "0x600AE62")]
    [Address(RVA = "0x7F06B0", Offset = "0x7EF0B0", VA = "0x1807F06B0")]
    public static MongoID Read(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE62 token=0x600AE62 RVA=0x7F06B0");
    }

    [Token(Token = "0x600AE63")]
    [Address(RVA = "0x7F06E0", Offset = "0x7EF0E0", VA = "0x1807F06E0")]
    public static MongoID Read(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE63 token=0x600AE63 RVA=0x7F06E0");
    }

    [Token(Token = "0x600AE64")]
    [Address(RVA = "0x7F0710", Offset = "0x7EF110", VA = "0x1807F0710")]
    public void Write(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE64 token=0x600AE64 RVA=0x7F0710");
    }

    [Token(Token = "0x600AE65")]
    [Address(RVA = "0x7F0770", Offset = "0x7EF170", VA = "0x1807F0770")]
    public void Write(IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE65 token=0x600AE65 RVA=0x7F0770");
    }

    [Token(Token = "0x600AE66")]
    [Address(RVA = "0x7F0940", Offset = "0x7EF340", VA = "0x1807F0940")]
    public void Write(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE66 token=0x600AE66 RVA=0x7F0940");
    }

    [Token(Token = "0x600AE67")]
    [Address(RVA = "0x7F0A20", Offset = "0x7EF420", VA = "0x1807F0A20", Slot = "5")]
    public bool Equals(MongoID other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE67 token=0x600AE67 RVA=0x7F0A20");
    }

    [Token(Token = "0x600AE68")]
    [Address(RVA = "0x7F0A50", Offset = "0x7EF450", VA = "0x1807F0A50", Slot = "4")]
    public int CompareTo(MongoID other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE68 token=0x600AE68 RVA=0x7F0A50");
    }

    [Token(Token = "0x600AE69")]
    [Address(RVA = "0x7F0B80", Offset = "0x7EF580", VA = "0x1807F0B80")]
    private string ConvertToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE69 token=0x600AE69 RVA=0x7F0B80");
    }

    [Token(Token = "0x600AE6A")]
    [Address(RVA = "0x7F0BE0", Offset = "0x7EF5E0", VA = "0x1807F0BE0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE6A token=0x600AE6A RVA=0x7F0BE0");
    }

    [Token(Token = "0x600AE6B")]
    [Address(RVA = "0x7F0C00", Offset = "0x7EF600", VA = "0x1807F0C00")]
    public byte[] ToBytes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE6B token=0x600AE6B RVA=0x7F0C00");
    }

    [Token(Token = "0x600AE6C")]
    [Address(RVA = "0x7F0CC0", Offset = "0x7EF6C0", VA = "0x1807F0CC0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE6C token=0x600AE6C RVA=0x7F0CC0");
    }

    [Token(Token = "0x600AE6D")]
    [Address(RVA = "0x7F0E30", Offset = "0x7EF830", VA = "0x1807F0E30")]
    public bool EqualsToString(string str)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE6D token=0x600AE6D RVA=0x7F0E30");
    }

    [Token(Token = "0x600AE6E")]
    [Address(RVA = "0x7F0F50", Offset = "0x7EF950", VA = "0x1807F0F50", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE6E token=0x600AE6E RVA=0x7F0F50");
    }

    [Token(Token = "0x600AE6F")]
    [Address(RVA = "0x7F1010", Offset = "0x7EFA10", VA = "0x1807F1010")]
    public static bool TryParse(string id, out MongoID mongoId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE6F token=0x600AE6F RVA=0x7F1010");
    }

    [Token(Token = "0x600AE70")]
    [Address(RVA = "0x7F10B0", Offset = "0x7EFAB0", VA = "0x1807F10B0")]
    public static implicit operator string(MongoID mongoId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE70 token=0x600AE70 RVA=0x7F10B0");
    }

    [Token(Token = "0x600AE71")]
    [Address(RVA = "0x7F1110", Offset = "0x7EFB10", VA = "0x1807F1110")]
    public static implicit operator MongoID(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE71 token=0x600AE71 RVA=0x7F1110");
    }

    [Token(Token = "0x600AE72")]
    [Address(RVA = "0x7F1140", Offset = "0x7EFB40", VA = "0x1807F1140")]
    public static implicit operator MongoID?(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE72 token=0x600AE72 RVA=0x7F1140");
    }

    [Token(Token = "0x600AE73")]
    [Address(RVA = "0x7F12C0", Offset = "0x7EFCC0", VA = "0x1807F12C0")]
    public static MongoID operator ++(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE73 token=0x600AE73 RVA=0x7F12C0");
    }

    [Token(Token = "0x600AE74")]
    [Address(RVA = "0x7F1310", Offset = "0x7EFD10", VA = "0x1807F1310")]
    public static MongoID operator --(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE74 token=0x600AE74 RVA=0x7F1310");
    }

    [Token(Token = "0x600AE75")]
    [Address(RVA = "0x7F1360", Offset = "0x7EFD60", VA = "0x1807F1360")]
    public static bool operator ==(MongoID a, MongoID b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE75 token=0x600AE75 RVA=0x7F1360");
    }

    [Token(Token = "0x600AE76")]
    [Address(RVA = "0x7F13D0", Offset = "0x7EFDD0", VA = "0x1807F13D0")]
    public static bool operator !=(MongoID a, MongoID b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE76 token=0x600AE76 RVA=0x7F13D0");
    }

    [Token(Token = "0x600AE77")]
    [Address(RVA = "0x7F1450", Offset = "0x7EFE50", VA = "0x1807F1450")]
    public static bool operator >(MongoID a, MongoID b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE77 token=0x600AE77 RVA=0x7F1450");
    }

    [Token(Token = "0x600AE78")]
    [Address(RVA = "0x7F1480", Offset = "0x7EFE80", VA = "0x1807F1480")]
    public static bool operator <(MongoID a, MongoID b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE78 token=0x600AE78 RVA=0x7F1480");
    }

    [Token(Token = "0x600AE79")]
    [Address(RVA = "0x7F14B0", Offset = "0x7EFEB0", VA = "0x1807F14B0")]
    public static bool operator >=(MongoID a, MongoID b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE79 token=0x600AE79 RVA=0x7F14B0");
    }

    [Token(Token = "0x600AE7A")]
    [Address(RVA = "0x7F15A0", Offset = "0x7EFFA0", VA = "0x1807F15A0")]
    public static bool operator <=(MongoID a, MongoID b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE7A token=0x600AE7A RVA=0x7F15A0");
    }

    [Token(Token = "0x600AE7B")]
    [Address(RVA = "0x7F1690", Offset = "0x7F0090", VA = "0x1807F1690")]
    static MongoID()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE7B token=0x600AE7B RVA=0x7F1690");
    }
}
