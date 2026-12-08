// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EFT;

[Token(Token = "0x2001869")]
public abstract class PolymorphicSerializer<T, TKeyType>
{
    [Token(Token = "0x400916D")]
    [FieldOffset(Offset = "0x0")]
    public TKeyType _parent;

    [Token(Token = "0x400916E")]
    [FieldOffset(Offset = "0x0")]
    public JToken _props;

    [Token(Token = "0x6009B8E")]
    protected abstract TKeyType TypeToKey(Type type);

    [Token(Token = "0x6009B8F")]
    protected abstract Type KeyToType(TKeyType type);

    [Token(Token = "0x6009B90")]
    public virtual T Deserialize(JsonReader reader, Type objectType, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B90 token=0x6009B90 RVA=unavailable");
    }

    [Token(Token = "0x6009B91")]
    public virtual void Serialize(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B91 token=0x6009B91 RVA=unavailable");
    }

    [Token(Token = "0x6009B92")]
    protected PolymorphicSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B92 token=0x6009B92 RVA=unavailable");
    }
}
