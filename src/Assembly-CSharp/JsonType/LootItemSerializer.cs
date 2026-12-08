// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

namespace JsonType;

[Token(Token = "0x200143B")]
public sealed class LootItemSerializer : ISerializer<JsonLootItem>, ISerializer<JsonCorpse>
{
    [Token(Token = "0x4007AF7")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x4007AF8")]
    [FieldOffset(Offset = "0x18")]
    public ClassVector3 Position;

    [Token(Token = "0x4007AF9")]
    [FieldOffset(Offset = "0x20")]
    public ClassVector3 Rotation;

    [Token(Token = "0x4007AFA")]
    [FieldOffset(Offset = "0x28")]
    public FlatItem[] Items;

    [Token(Token = "0x4007AFB")]
    [FieldOffset(Offset = "0x30")]
    public string Root;

    [Token(Token = "0x4007AFC")]
    [FieldOffset(Offset = "0x38")]
    public bool IsContainer;

    [Token(Token = "0x4007AFD")]
    [FieldOffset(Offset = "0x40")]
    public MongoID[] ValidProfiles;

    [Token(Token = "0x4007AFE")]
    [FieldOffset(Offset = "0x48")]
    public bool useGravity;

    [Token(Token = "0x4007AFF")]
    [FieldOffset(Offset = "0x49")]
    public bool randomRotation;

    [Token(Token = "0x4007B00")]
    [FieldOffset(Offset = "0x50")]
    public BodyCustomization Customization;

    [Token(Token = "0x4007B01")]
    [FieldOffset(Offset = "0x58")]
    public EPlayerSide Side;

    [Token(Token = "0x4007B02")]
    [FieldOffset(Offset = "0x60")]
    public ClassTransformSync[] Bones;

    [Token(Token = "0x4007B03")]
    [FieldOffset(Offset = "0x68")]
    public string CorpseProfileID;

    [Token(Token = "0x4007B04")]
    [FieldOffset(Offset = "0x70")]
    public bool IsZombieCorpse;

    [Token(Token = "0x4007B05")]
    [FieldOffset(Offset = "0x78")]
    public ClassVector3 Shift;

    [Token(Token = "0x6008305")]
    [Address(RVA = "0x2358350", Offset = "0x2356D50", VA = "0x182358350", Slot = "4")]
    private JsonLootItem EFT_002EISerializer_003CJsonType_002EJsonLootItem_003E_002EDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008305 token=0x6008305 RVA=0x2358350");
    }

    [Token(Token = "0x6008306")]
    [Address(RVA = "0x2358730", Offset = "0x2357130", VA = "0x182358730", Slot = "7")]
    private object EFT_002EISerializer_003CJsonType_002EJsonCorpse_003E_002ESerialize(JsonCorpse t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008306 token=0x6008306 RVA=0x2358730");
    }

    [Token(Token = "0x6008307")]
    [Address(RVA = "0x2358940", Offset = "0x2357340", VA = "0x182358940", Slot = "5")]
    private object EFT_002EISerializer_003CJsonType_002EJsonLootItem_003E_002ESerialize(JsonLootItem t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008307 token=0x6008307 RVA=0x2358940");
    }

    [Token(Token = "0x6008308")]
    [Address(RVA = "0x2358DF0", Offset = "0x23577F0", VA = "0x182358DF0", Slot = "6")]
    private JsonCorpse EFT_002EISerializer_003CJsonType_002EJsonCorpse_003E_002EDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008308 token=0x6008308 RVA=0x2358DF0");
    }

    [Token(Token = "0x6008309")]
    [Address(RVA = "0x2358EA0", Offset = "0x23578A0", VA = "0x182358EA0")]
    public LootItemSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008309 token=0x6008309 RVA=0x2358EA0");
    }
}
