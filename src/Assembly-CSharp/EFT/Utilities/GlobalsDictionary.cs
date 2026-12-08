// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EFT.Utilities;

[Token(Token = "0x20027B0")]
[JsonObject]
[JsonConverter(typeof(GlobalsDictionaryConverter))]
public sealed class GlobalsDictionary<T> : Dictionary<string, T>
    where T : IConvertible
{
    [Token(Token = "0x400DE0E")]
    [FieldOffset(Offset = "0x0")]
    [JsonExtensionData]
    private Dictionary<string, JToken> _props;

    [Token(Token = "0x600F81C")]
    [OnDeserialized]
    private void UpdateValues(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F81C token=0x600F81C RVA=unavailable");
    }

    [Token(Token = "0x600F81D")]
    [JsonConstructor]
    private GlobalsDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F81D token=0x600F81D RVA=unavailable");
    }

    [Token(Token = "0x600F81E")]
    public static implicit operator GlobalsDictionary<T>(Dictionary<MongoID, T> dict)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F81E token=0x600F81E RVA=unavailable");
    }

    [Token(Token = "0x600F81F")]
    public static implicit operator Dictionary<MongoID, T>(GlobalsDictionary<T> dict)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F81F token=0x600F81F RVA=unavailable");
    }
}
