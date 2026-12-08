// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT.Hideout;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C47")]
public sealed class HideoutInfo
{
    [Token(Token = "0x400A53B")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Production")]
    public Dictionary<string, ProductionData> Production;

    [Token(Token = "0x400A53C")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("Improvements")]
    public Dictionary<string, ImprovementData> Improvements;

    [Token(Token = "0x400A53D")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("Areas")]
    public AreaInfo[] Areas;

    [Token(Token = "0x400A53E")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("Seed")]
    public string RawSeed;

    [Token(Token = "0x400A53F")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("Customization")]
    public Dictionary<EHideoutCustomizationType, MongoID?> GlobalCustomization;

    [Token(Token = "0x400A540")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("MannequinPoses")]
    public Dictionary<string, MongoID> MannequinPoses;

    [Token(Token = "0x400A541")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Seed Seed__BackingField;

    [Token(Token = "0x17001C19")]
    [JsonIgnore]
    public Seed Seed
    {
        [Token(Token = "0x600BB5B")]
        [Address(RVA = "0x8E9D10", Offset = "0x8E8710", VA = "0x1808E9D10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB5B token=0x600BB5B RVA=0x8E9D10"); }
        [Token(Token = "0x600BB5C")]
        [Address(RVA = "0x8E9D20", Offset = "0x8E8720", VA = "0x1808E9D20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB5C token=0x600BB5C RVA=0x8E9D20"); }
    }

    [Token(Token = "0x600BB5D")]
    [Address(RVA = "0x8E9D30", Offset = "0x8E8730", VA = "0x1808E9D30")]
    [OnDeserialized]
    private void OnDeserializing(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB5D token=0x600BB5D RVA=0x8E9D30");
    }

    [Token(Token = "0x600BB5E")]
    [Address(RVA = "0x8EA0B0", Offset = "0x8E8AB0", VA = "0x1808EA0B0")]
    public HideoutInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB5E token=0x600BB5E RVA=0x8EA0B0");
    }
}
