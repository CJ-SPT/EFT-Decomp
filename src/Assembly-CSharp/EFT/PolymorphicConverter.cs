// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x200186A")]
public sealed class PolymorphicConverter<TSerializer, T, TKeyType> : JsonConverter
    where TSerializer : PolymorphicSerializer<T, TKeyType>, new()
{
    [Token(Token = "0x400916F")]
    [ThreadStatic]
    private static List<PolymorphicConverter<TSerializer, T, TKeyType>> _ignoredList;

    [Token(Token = "0x170017C9")]
    [JsonIgnore]
    public override bool CanWrite
    {
        [Token(Token = "0x6009B97")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B97 token=0x6009B97 RVA=unavailable"); }
    }

    [Token(Token = "0x170017CA")]
    [JsonIgnore]
    public override bool CanRead
    {
        [Token(Token = "0x6009B98")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B98 token=0x6009B98 RVA=unavailable"); }
    }

    [Token(Token = "0x6009B93")]
    private void IgnoreNextSerialization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B93 token=0x6009B93 RVA=unavailable");
    }

    [Token(Token = "0x6009B94")]
    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B94 token=0x6009B94 RVA=unavailable");
    }

    [Token(Token = "0x6009B95")]
    public override bool CanConvert(Type objectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B95 token=0x6009B95 RVA=unavailable");
    }

    [Token(Token = "0x6009B96")]
    private bool ShouldBeIgnored()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B96 token=0x6009B96 RVA=unavailable");
    }

    [Token(Token = "0x6009B99")]
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B99 token=0x6009B99 RVA=unavailable");
    }

    [Token(Token = "0x6009B9A")]
    public PolymorphicConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B9A token=0x6009B9A RVA=unavailable");
    }
}
