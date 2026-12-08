// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004167")]
public sealed class AchievementsGlobalProgressStorage
    : IReadOnlyDictionary<MongoID, float>,
        IEnumerable<KeyValuePair<MongoID, float>>,
        IEnumerable,
        IReadOnlyCollection<KeyValuePair<MongoID, float>>
{
    [Token(Token = "0x4015436")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Lazy<AchievementsGlobalProgressStorage> _instance;

    [Token(Token = "0x4015437")]
    [FieldOffset(Offset = "0x10")]
    public Dictionary<MongoID, float> Data;

    [Token(Token = "0x17003E28")]
    public static AchievementsGlobalProgressStorage Instance
    {
        [Token(Token = "0x6018EBC")]
        [Address(RVA = "0x19CD890", Offset = "0x19CC290", VA = "0x1819CD890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EBC token=0x6018EBC RVA=0x19CD890"); }
    }

    [Token(Token = "0x17003E29")]
    public int Count
    {
        [Token(Token = "0x6018EBD")]
        [Address(RVA = "0x19CD910", Offset = "0x19CC310", VA = "0x1819CD910", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EBD token=0x6018EBD RVA=0x19CD910"); }
    }

    [Token(Token = "0x17003E2A")]
    public IEnumerable<MongoID> Keys
    {
        [Token(Token = "0x6018EBE")]
        [Address(RVA = "0x19CD960", Offset = "0x19CC360", VA = "0x1819CD960", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EBE token=0x6018EBE RVA=0x19CD960"); }
    }

    [Token(Token = "0x17003E2B")]
    public IEnumerable<float> Values
    {
        [Token(Token = "0x6018EBF")]
        [Address(RVA = "0x19CD9B0", Offset = "0x19CC3B0", VA = "0x1819CD9B0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EBF token=0x6018EBF RVA=0x19CD9B0"); }
    }

    [Token(Token = "0x17003E2C")]
    public float this[MongoID key]
    {
        [Token(Token = "0x6018EC0")]
        [Address(RVA = "0x19CDA00", Offset = "0x19CC400", VA = "0x1819CDA00", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EC0 token=0x6018EC0 RVA=0x19CDA00"); }
    }

    [Token(Token = "0x6018EC1")]
    [Address(RVA = "0x19CDA70", Offset = "0x19CC470", VA = "0x1819CDA70", Slot = "10")]
    public IEnumerator<KeyValuePair<MongoID, float>> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EC1 token=0x6018EC1 RVA=0x19CDA70");
    }

    [Token(Token = "0x6018EC2")]
    [Address(RVA = "0x19CDA70", Offset = "0x19CC470", VA = "0x1819CDA70", Slot = "11")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EC2 token=0x6018EC2 RVA=0x19CDA70");
    }

    [Token(Token = "0x6018EC3")]
    [Address(RVA = "0x19CDB80", Offset = "0x19CC580", VA = "0x1819CDB80", Slot = "4")]
    public bool ContainsKey(MongoID key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EC3 token=0x6018EC3 RVA=0x19CDB80");
    }

    [Token(Token = "0x6018EC4")]
    [Address(RVA = "0x19CDC10", Offset = "0x19CC610", VA = "0x1819CDC10", Slot = "5")]
    public bool TryGetValue(MongoID key, out float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EC4 token=0x6018EC4 RVA=0x19CDC10");
    }

    [Token(Token = "0x6018EC5")]
    [Address(RVA = "0x19CDCE0", Offset = "0x19CC6E0", VA = "0x1819CDCE0")]
    public AchievementsGlobalProgressStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EC5 token=0x6018EC5 RVA=0x19CDCE0");
    }

    [Token(Token = "0x6018EC6")]
    [Address(RVA = "0x19CDDA0", Offset = "0x19CC7A0", VA = "0x1819CDDA0")]
    static AchievementsGlobalProgressStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EC6 token=0x6018EC6 RVA=0x19CDDA0");
    }
}
