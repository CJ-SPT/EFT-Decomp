// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001A8B")]
public sealed class MongoIDConverter : JsonConverter<MongoID>
{
    [Token(Token = "0x170019D1")]
    public override bool CanRead
    {
        [Token(Token = "0x600AE7C")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600AE7C nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600AE7D")]
    [Address(RVA = "0x7F17A0", Offset = "0x7F01A0", VA = "0x1807F17A0", Slot = "9")]
    public override void WriteJson(JsonWriter writer, MongoID mongoId, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE7D token=0x600AE7D RVA=0x7F17A0");
    }

    [Token(Token = "0x600AE7E")]
    [Address(RVA = "0x7F1830", Offset = "0x7F0230", VA = "0x1807F1830", Slot = "10")]
    public override MongoID ReadJson(
        JsonReader reader,
        Type objectType,
        MongoID existingValue,
        bool hasExistingValue,
        JsonSerializer serializer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE7E token=0x600AE7E RVA=0x7F1830");
    }

    [Token(Token = "0x600AE7F")]
    [Address(RVA = "0x7F1870", Offset = "0x7F0270", VA = "0x1807F1870")]
    public MongoIDConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE7F token=0x600AE7F RVA=0x7F1870");
    }
}
