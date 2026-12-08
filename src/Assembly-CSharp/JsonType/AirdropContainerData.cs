// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001427")]
public class AirdropContainerData
{
    [Token(Token = "0x4007AAA")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("icon")]
    public string Icon;

    [Token(Token = "0x4007AAB")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("container")]
    public FlatItem[] data;

    [Token(Token = "0x60082F1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AirdropContainerData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082F1 token=0x60082F1 RVA=0x6C2000");
    }
}
