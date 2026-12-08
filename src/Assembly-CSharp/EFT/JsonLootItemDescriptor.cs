// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200193F")]
[GenerateBinarySerialization]
public class JsonLootItemDescriptor
{
    [Token(Token = "0x40094BC")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x40094BD")]
    [FieldOffset(Offset = "0x18")]
    public ClassVector3 Position;

    [Token(Token = "0x40094BE")]
    [FieldOffset(Offset = "0x20")]
    public ClassVector3 Rotation;

    [Token(Token = "0x40094BF")]
    [FieldOffset(Offset = "0x28")]
    public ItemDescriptor Item;

    [Token(Token = "0x40094C0")]
    [FieldOffset(Offset = "0x30")]
    [Nullable]
    public MongoID[] ValidProfiles;

    [Token(Token = "0x40094C1")]
    [FieldOffset(Offset = "0x38")]
    public bool IsContainer;

    [Token(Token = "0x40094C2")]
    [FieldOffset(Offset = "0x39")]
    public bool UseGravity;

    [Token(Token = "0x40094C3")]
    [FieldOffset(Offset = "0x3A")]
    public bool RandomRotation;

    [Token(Token = "0x40094C4")]
    [FieldOffset(Offset = "0x40")]
    public ClassVector3 Shift;

    [Token(Token = "0x40094C5")]
    [FieldOffset(Offset = "0x48")]
    public short PlatformId;

    [Token(Token = "0x6009FA7")]
    [Address(RVA = "0x25A7620", Offset = "0x25A6020", VA = "0x1825A7620")]
    public JsonLootItemDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FA7 token=0x6009FA7 RVA=0x25A7620");
    }
}
