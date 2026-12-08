// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Customization;

[Token(Token = "0x2003473")]
public sealed class CustomizationItemSerializer : PolymorphicSerializer<BaseCustomizationItem, string>
{
    [Token(Token = "0x4010C44")]
    [FieldOffset(Offset = "0x20")]
    public MongoID _id;

    [Token(Token = "0x4010C45")]
    [FieldOffset(Offset = "0x38")]
    public string _name;

    [Token(Token = "0x4010C46")]
    [FieldOffset(Offset = "0x40")]
    public NodeType _type;

    [Token(Token = "0x6013DE7")]
    [Address(RVA = "0x12B69E0", Offset = "0x12B53E0", VA = "0x1812B69E0", Slot = "4")]
    protected override string TypeToKey(Type serializedType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DE7 token=0x6013DE7 RVA=0x12B69E0");
    }

    [Token(Token = "0x6013DE8")]
    [Address(RVA = "0x12B6A20", Offset = "0x12B5420", VA = "0x1812B6A20", Slot = "5")]
    protected override Type KeyToType(string serializedType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DE8 token=0x6013DE8 RVA=0x12B6A20");
    }

    [Token(Token = "0x6013DE9")]
    [Address(RVA = "0x12B6DC0", Offset = "0x12B57C0", VA = "0x1812B6DC0", Slot = "6")]
    public override BaseCustomizationItem Deserialize(JsonReader reader, Type objectType, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DE9 token=0x6013DE9 RVA=0x12B6DC0");
    }

    [Token(Token = "0x6013DEA")]
    [Address(RVA = "0x12B6F50", Offset = "0x12B5950", VA = "0x1812B6F50")]
    public CustomizationItemSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DEA token=0x6013DEA RVA=0x12B6F50");
    }
}
