// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EFT.Quests;

[Token(Token = "0x20041D2")]
public sealed class ConditionSerializer : PolymorphicSerializer<Condition, string>
{
    [Token(Token = "0x401552E")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<Type> _types;

    [Token(Token = "0x401552F")]
    [FieldOffset(Offset = "0x28")]
    [JsonExtensionData]
    private Dictionary<string, JToken> _newProps;

    [Token(Token = "0x60190A4")]
    [Address(RVA = "0x19DDB40", Offset = "0x19DC540", VA = "0x1819DDB40", Slot = "4")]
    protected override string TypeToKey(Type serializedType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190A4 token=0x60190A4 RVA=0x19DDB40");
    }

    [Token(Token = "0x60190A5")]
    [Address(RVA = "0x19DDCA0", Offset = "0x19DC6A0", VA = "0x1819DDCA0", Slot = "5")]
    protected override Type KeyToType(string serializedType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190A5 token=0x60190A5 RVA=0x19DDCA0");
    }

    [Token(Token = "0x60190A6")]
    [Address(RVA = "0x19DDF20", Offset = "0x19DC920", VA = "0x1819DDF20", Slot = "6")]
    public override Condition Deserialize(JsonReader reader, Type objectType, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190A6 token=0x60190A6 RVA=0x19DDF20");
    }

    [Token(Token = "0x60190A7")]
    [Address(RVA = "0x19DE100", Offset = "0x19DCB00", VA = "0x1819DE100", Slot = "7")]
    public override void Serialize(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190A7 token=0x60190A7 RVA=0x19DE100");
    }

    [Token(Token = "0x60190A8")]
    [Address(RVA = "0x19DE2D0", Offset = "0x19DCCD0", VA = "0x1819DE2D0")]
    public ConditionSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190A8 token=0x60190A8 RVA=0x19DE2D0");
    }
}
