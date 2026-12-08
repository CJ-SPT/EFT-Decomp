// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x200142B")]
public sealed class FlatItem
{
    [Token(Token = "0x4007AB2")]
    [FieldOffset(Offset = "0x10")]
    public MongoID _id;

    [Token(Token = "0x4007AB3")]
    [FieldOffset(Offset = "0x28")]
    public MongoID _tpl;

    [Token(Token = "0x4007AB4")]
    [FieldOffset(Offset = "0x40")]
    [JsonIgnore]
    public MongoID? parentId;

    [Token(Token = "0x4007AB5")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string slotId;

    [Token(Token = "0x4007AB6")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public UnparsedData location;

    [Token(Token = "0x4007AB7")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public UnparsedData upd;

    [Token(Token = "0x17001349")]
    [UsedImplicitly]
    [JsonProperty("parentId", NullValueHandling = NullValueHandling.Ignore)]
    private string StringParentId
    {
        [Token(Token = "0x60082F5")]
        [Address(RVA = "0x2357D10", Offset = "0x2356710", VA = "0x182357D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082F5 token=0x60082F5 RVA=0x2357D10"); }
        [Token(Token = "0x60082F6")]
        [Address(RVA = "0x2357DF0", Offset = "0x23567F0", VA = "0x182357DF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082F6 token=0x60082F6 RVA=0x2357DF0"); }
    }

    [Token(Token = "0x60082F7")]
    [Address(RVA = "0x2358030", Offset = "0x2356A30", VA = "0x182358030")]
    public FlatItem Clone(MongoID id, MongoID parent, string slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082F7 token=0x60082F7 RVA=0x2358030");
    }

    [Token(Token = "0x60082F8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FlatItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082F8 token=0x60082F8 RVA=0x6C2000");
    }
}
