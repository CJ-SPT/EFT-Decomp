// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Hideout;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F1D")]
public sealed class AreaTemplateSerializer : ISerializer<AreaTemplate>
{
    [Token(Token = "0x400B647")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x400B648")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("type")]
    public int Type;

    [Token(Token = "0x400B649")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("needsFuel")]
    public bool NeedsFuel;

    [Token(Token = "0x400B64A")]
    [FieldOffset(Offset = "0x1D")]
    [JsonProperty("craftGivesExp")]
    public bool CraftGivesExp;

    [Token(Token = "0x400B64B")]
    [FieldOffset(Offset = "0x1E")]
    [JsonProperty("takeFromSlotLocked")]
    public bool TakeFromSlotLocked;

    [Token(Token = "0x400B64C")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("requirements")]
    public Requirement[] Requirements;

    [Token(Token = "0x400B64D")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("stages")]
    public Dictionary<int, Stage> Stages;

    [Token(Token = "0x400B64E")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("enabled")]
    public bool Enabled;

    [Token(Token = "0x400B64F")]
    [FieldOffset(Offset = "0x31")]
    [JsonProperty("displayLevel")]
    public bool DisplayLevel;

    [Token(Token = "0x400B650")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("parentArea")]
    public string ParentAreaId;

    [Token(Token = "0x600C897")]
    [Address(RVA = "0xA89A10", Offset = "0xA88410", VA = "0x180A89A10", Slot = "4")]
    public AreaTemplate Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C897 token=0x600C897 RVA=0xA89A10");
    }

    [Token(Token = "0x600C898")]
    [Address(RVA = "0xA8A2D0", Offset = "0xA88CD0", VA = "0x180A8A2D0", Slot = "5")]
    public object Serialize(AreaTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C898 token=0x600C898 RVA=0xA8A2D0");
    }

    [Token(Token = "0x600C899")]
    [Address(RVA = "0xA8A4E0", Offset = "0xA88EE0", VA = "0x180A8A4E0")]
    public AreaTemplateSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C899 token=0x600C899 RVA=0xA8A4E0");
    }
}
