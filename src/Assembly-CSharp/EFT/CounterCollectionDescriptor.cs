// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using EFT.Counters;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C6C")]
[GenerateBinarySerialization]
public sealed class CounterCollectionDescriptor
{
    [Token(Token = "0x400A637")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Items", NullValueHandling = NullValueHandling.Ignore)]
    public List<CounterCollectionItemDescriptor> Items;

    [Token(Token = "0x600BC55")]
    [Address(RVA = "0x8F95A0", Offset = "0x8F7FA0", VA = "0x1808F95A0")]
    public CounterCollectionDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC55 token=0x600BC55 RVA=0x8F95A0");
    }

    [Token(Token = "0x600BC56")]
    [Address(RVA = "0x8F9660", Offset = "0x8F8060", VA = "0x1808F9660")]
    public CounterCollectionDescriptor(CountersCollection countersCollection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC56 token=0x600BC56 RVA=0x8F9660");
    }
}
