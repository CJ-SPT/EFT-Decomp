// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x200185E")]
public sealed class DictionaryConverter : JsonConverter
{
    [Token(Token = "0x200185F")]
    private interface IEnumKeyAdapter
    {
        [Token(Token = "0x6009B6D")]
        object Parse(string propertyName);

        [Token(Token = "0x6009B6E")]
        string Serialize(object key);
    }

    [Token(Token = "0x2001860")]
    private sealed class EnumKeyAdapter<TEnum> : IEnumKeyAdapter
        where TEnum : struct, Enum
    {
        [Token(Token = "0x6009B6F")]
        public object Parse(string propertyName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B6F token=0x6009B6F RVA=unavailable");
        }

        [Token(Token = "0x6009B70")]
        public string Serialize(object key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B70 token=0x6009B70 RVA=unavailable");
        }

        [Token(Token = "0x6009B71")]
        public EnumKeyAdapter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B71 token=0x6009B71 RVA=unavailable");
        }
    }

    [Token(Token = "0x400915F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<Type, IEnumKeyAdapter> _enumKeyAdapters;

    [Token(Token = "0x4009160")]
    [FieldOffset(Offset = "0x8")]
    private static readonly object _enumHelpersLock;

    [Token(Token = "0x6009B63")]
    [Address(RVA = "0x254B370", Offset = "0x2549D70", VA = "0x18254B370", Slot = "6")]
    public override bool CanConvert(Type objectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B63 token=0x6009B63 RVA=0x254B370");
    }

    [Token(Token = "0x6009B64")]
    [Address(RVA = "0x254B420", Offset = "0x2549E20", VA = "0x18254B420", Slot = "4")]
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B64 token=0x6009B64 RVA=0x254B420");
    }

    [Token(Token = "0x6009B65")]
    [Address(RVA = "0x254B870", Offset = "0x254A270", VA = "0x18254B870", Slot = "5")]
    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B65 token=0x6009B65 RVA=0x254B870");
    }

    [Token(Token = "0x6009B66")]
    [Address(RVA = "0x254BAF0", Offset = "0x254A4F0", VA = "0x18254BAF0")]
    private static bool TryGetDictionaryArguments(Type objectType, out Type keyType, out Type valueType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B66 token=0x6009B66 RVA=0x254BAF0");
    }

    [Token(Token = "0x6009B67")]
    [Address(RVA = "0x254BEC0", Offset = "0x254A8C0", VA = "0x18254BEC0")]
    private static void PopulateEnumKeyDictionary(
        JsonReader reader,
        JsonSerializer serializer,
        IDictionary result,
        Type keyType,
        Type valueType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B67 token=0x6009B67 RVA=0x254BEC0");
    }

    [Token(Token = "0x6009B68")]
    [Address(RVA = "0x254C170", Offset = "0x254AB70", VA = "0x18254C170")]
    private static object GetEnumKeyValue(Type keyType, string propertyName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B68 token=0x6009B68 RVA=0x254C170");
    }

    [Token(Token = "0x6009B69")]
    [Address(RVA = "0x254C230", Offset = "0x254AC30", VA = "0x18254C230")]
    private static string GetEnumKeyName(Type keyType, object key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B69 token=0x6009B69 RVA=0x254C230");
    }

    [Token(Token = "0x6009B6A")]
    [Address(RVA = "0x254C300", Offset = "0x254AD00", VA = "0x18254C300")]
    private static void EnsureEnumHelperInitialized(Type enumType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B6A token=0x6009B6A RVA=0x254C300");
    }

    [Token(Token = "0x6009B6B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DictionaryConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B6B token=0x6009B6B RVA=0x6C2000");
    }

    [Token(Token = "0x6009B6C")]
    [Address(RVA = "0x254C770", Offset = "0x254B170", VA = "0x18254C770")]
    static DictionaryConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B6C token=0x6009B6C RVA=0x254C770");
    }
}
