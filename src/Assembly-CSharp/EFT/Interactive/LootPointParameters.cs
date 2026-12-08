// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x20035C1")]
public class LootPointParameters
{
    [Token(Token = "0x401138A")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x401138B")]
    [FieldOffset(Offset = "0x18")]
    public bool Enabled;

    [Token(Token = "0x401138C")]
    [FieldOffset(Offset = "0x19")]
    public bool useGravity;

    [Token(Token = "0x401138D")]
    [FieldOffset(Offset = "0x1A")]
    public bool randomRotation;

    [Token(Token = "0x401138E")]
    [FieldOffset(Offset = "0x1C")]
    public float ChanceModifier;

    [Token(Token = "0x401138F")]
    [FieldOffset(Offset = "0x20")]
    public bool IsAlwaysSpawn;

    [Token(Token = "0x4011390")]
    [FieldOffset(Offset = "0x21")]
    public bool isAlwaysTrySpawnLoot;

    [Token(Token = "0x4011391")]
    [FieldOffset(Offset = "0x24")]
    public ELootRarity Rarity;

    [Token(Token = "0x4011392")]
    [FieldOffset(Offset = "0x28")]
    public bool IgnoreRarity;

    [Token(Token = "0x4011393")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string[] LootSets;

    [Token(Token = "0x4011394")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string[] FilterInclusive;

    [Token(Token = "0x4011395")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string[] FilterExclusive;

    [Token(Token = "0x4011396")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public LootableContainerParameters[] FilterExtended;

    [Token(Token = "0x4011397")]
    [FieldOffset(Offset = "0x50")]
    public ClassVector3 Position;

    [Token(Token = "0x4011398")]
    [FieldOffset(Offset = "0x58")]
    public ClassVector3 Rotation;

    [Token(Token = "0x4011399")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public WeightedLootPointSpawnPosition[] GroupPositions;

    [Token(Token = "0x401139A")]
    [FieldOffset(Offset = "0x68")]
    public bool IsStatic;

    [Token(Token = "0x401139B")]
    [FieldOffset(Offset = "0x69")]
    public bool IsContainer;

    [Token(Token = "0x401139C")]
    [FieldOffset(Offset = "0x6A")]
    public byte SpawnChance;

    [Token(Token = "0x401139D")]
    [FieldOffset(Offset = "0x70")]
    public string LootableContainersGroupId;

    [Token(Token = "0x6014A47")]
    [Address(RVA = "0x13B6D10", Offset = "0x13B5710", VA = "0x1813B6D10")]
    public LootPointParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A47 token=0x6014A47 RVA=0x13B6D10");
    }
}
