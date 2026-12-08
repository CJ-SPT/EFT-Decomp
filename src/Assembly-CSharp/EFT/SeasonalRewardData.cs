// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C7D")]
[GenerateBinarySerialization]
[JsonConverter(typeof(SeasonalRewardDataConverter))]
public sealed class SeasonalRewardData
{
    [Token(Token = "0x2001C7E")]
    private sealed class SeasonalRewardDataConverter : JsonConverter<SeasonalRewardData>
    {
        [Token(Token = "0x600BC75")]
        [Address(RVA = "0x8FD980", Offset = "0x8FC380", VA = "0x1808FD980", Slot = "9")]
        public override void WriteJson(JsonWriter writer, SeasonalRewardData value, JsonSerializer serializer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC75 token=0x600BC75 RVA=0x8FD980");
        }

        [Token(Token = "0x600BC76")]
        [Address(RVA = "0x8FD9C0", Offset = "0x8FC3C0", VA = "0x1808FD9C0", Slot = "10")]
        public override SeasonalRewardData ReadJson(
            JsonReader reader,
            Type objectType,
            SeasonalRewardData existingValue,
            bool hasExistingValue,
            JsonSerializer serializer
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC76 token=0x600BC76 RVA=0x8FD9C0");
        }

        [Token(Token = "0x600BC77")]
        [Address(RVA = "0x8FDA50", Offset = "0x8FC450", VA = "0x1808FDA50")]
        public SeasonalRewardDataConverter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC77 token=0x600BC77 RVA=0x8FDA50");
        }
    }

    [Token(Token = "0x400A690")]
    [FieldOffset(Offset = "0x10")]
    public HashSet<MongoID> Data;

    [Token(Token = "0x600BC73")]
    [Address(RVA = "0x8FD7C0", Offset = "0x8FC1C0", VA = "0x1808FD7C0")]
    public SeasonalRewardData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC73 token=0x600BC73 RVA=0x8FD7C0");
    }

    [Token(Token = "0x600BC74")]
    [Address(RVA = "0x8FD880", Offset = "0x8FC280", VA = "0x1808FD880")]
    public SeasonalRewardData(IEnumerable<MongoID> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC74 token=0x600BC74 RVA=0x8FD880");
    }
}
