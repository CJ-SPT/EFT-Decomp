// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EFT;

[Token(Token = "0x2001C7F")]
[JsonConverter(typeof(PdtProfileRelationsConverter))]
public sealed class PdtProfileRelationsDescriptor
{
    [Token(Token = "0x2001C80")]
    private sealed class PdtProfileRelationsConverter : JsonConverter<PdtProfileRelationsDescriptor>
    {
        [Token(Token = "0x600BC79")]
        [Address(RVA = "0x8FDB40", Offset = "0x8FC540", VA = "0x1808FDB40", Slot = "10")]
        public override PdtProfileRelationsDescriptor ReadJson(
            JsonReader reader,
            Type objectType,
            PdtProfileRelationsDescriptor existingValue,
            bool hasExistingValue,
            JsonSerializer serializer
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC79 token=0x600BC79 RVA=0x8FDB40");
        }

        [Token(Token = "0x600BC7A")]
        [Address(RVA = "0x8FE090", Offset = "0x8FCA90", VA = "0x1808FE090", Slot = "9")]
        public override void WriteJson(JsonWriter writer, PdtProfileRelationsDescriptor value, JsonSerializer serializer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC7A token=0x600BC7A RVA=0x8FE090");
        }

        [Token(Token = "0x600BC7B")]
        [Address(RVA = "0x8FE220", Offset = "0x8FCC20", VA = "0x1808FE220")]
        private static JToken GetProp(JObject props, string camelName, string pascalName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC7B token=0x600BC7B RVA=0x8FE220");
        }

        [Token(Token = "0x600BC7C")]
        [Address(RVA = "0x8FE390", Offset = "0x8FCD90", VA = "0x1808FE390")]
        private static string ReadAccountId(JToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC7C token=0x600BC7C RVA=0x8FE390");
        }

        [Token(Token = "0x600BC7D")]
        [Address(RVA = "0x8FE430", Offset = "0x8FCE30", VA = "0x1808FE430")]
        private static string[] ReadAccountIds(JToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC7D token=0x600BC7D RVA=0x8FE430");
        }

        [Token(Token = "0x600BC7E")]
        [Address(RVA = "0x8FE6F0", Offset = "0x8FD0F0", VA = "0x1808FE6F0")]
        public PdtProfileRelationsConverter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC7E token=0x600BC7E RVA=0x8FE6F0");
        }
    }

    [Token(Token = "0x400A691")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("operatorAccountId")]
    public string OperatorAccountId;

    [Token(Token = "0x400A692")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("candidateAccountIds")]
    public string[] CandidateAccountIds;

    [Token(Token = "0x600BC78")]
    [Address(RVA = "0x8FDA80", Offset = "0x8FC480", VA = "0x1808FDA80")]
    public PdtProfileRelationsDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC78 token=0x600BC78 RVA=0x8FDA80");
    }
}
