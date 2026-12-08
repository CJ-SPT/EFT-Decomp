// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001868")]
public sealed class EnumConverter<T> : JsonConverter
    where T : struct, Enum
{
    [Token(Token = "0x4009169")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Type _type;

    [Token(Token = "0x400916A")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<string, T> _table;

    [Token(Token = "0x400916B")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<T, string> _backwardsTable;

    [Token(Token = "0x400916C")]
    [FieldOffset(Offset = "0x0")]
    private readonly bool _caseSensitive;

    [Token(Token = "0x6009B88")]
    public EnumConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B88 token=0x6009B88 RVA=unavailable");
    }

    [Token(Token = "0x6009B89")]
    public EnumConverter(bool caseSensitive = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B89 token=0x6009B89 RVA=unavailable");
    }

    [Token(Token = "0x6009B8A")]
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B8A token=0x6009B8A RVA=unavailable");
    }

    [Token(Token = "0x6009B8B")]
    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B8B token=0x6009B8B RVA=unavailable");
    }

    [Token(Token = "0x6009B8C")]
    public override bool CanConvert(Type objectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B8C token=0x6009B8C RVA=unavailable");
    }

    [Token(Token = "0x6009B8D")]
    static EnumConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B8D token=0x6009B8D RVA=unavailable");
    }
}
