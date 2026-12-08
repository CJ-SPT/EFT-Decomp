// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C6B")]
[GenerateBinarySerialization]
public sealed class CounterCollectionItemDescriptor
{
    [Token(Token = "0x400A635")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Key")]
    public List<string> Key;

    [Token(Token = "0x400A636")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("Value")]
    public long Value;

    [Token(Token = "0x600BC54")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CounterCollectionItemDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC54 token=0x600BC54 RVA=0x6C2000");
    }
}
