// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2002016")]
public sealed class RepairItem
{
    [Token(Token = "0x400BA9C")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x400BA9D")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("count")]
    public float Count;

    [Token(Token = "0x600CF8E")]
    [Address(RVA = "0xB073A0", Offset = "0xB05DA0", VA = "0x180B073A0")]
    public RepairItem(string id, float repairAmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF8E token=0x600CF8E RVA=0xB073A0");
    }
}
