// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace JsonType;

[Token(Token = "0x2001439")]
public class JsonLootItem
{
    [Token(Token = "0x4007AE8")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x4007AE9")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 Position;

    [Token(Token = "0x4007AEA")]
    [FieldOffset(Offset = "0x24")]
    public Vector3 Rotation;

    [Token(Token = "0x4007AEB")]
    [FieldOffset(Offset = "0x30")]
    public Item Item;

    [Token(Token = "0x4007AEC")]
    [FieldOffset(Offset = "0x38")]
    public MongoID[] ValidProfiles;

    [Token(Token = "0x4007AED")]
    [FieldOffset(Offset = "0x40")]
    public bool IsContainer;

    [Token(Token = "0x4007AEE")]
    [FieldOffset(Offset = "0x41")]
    public bool useGravity;

    [Token(Token = "0x4007AEF")]
    [FieldOffset(Offset = "0x42")]
    public bool randomRotation;

    [Token(Token = "0x4007AF0")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 Shift;

    [Token(Token = "0x4007AF1")]
    [FieldOffset(Offset = "0x50")]
    public short PlatformId;

    [Token(Token = "0x6008303")]
    [Address(RVA = "0x2358340", Offset = "0x2356D40", VA = "0x182358340")]
    public JsonLootItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008303 token=0x6008303 RVA=0x2358340");
    }
}
