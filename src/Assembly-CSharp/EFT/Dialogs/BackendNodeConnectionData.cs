// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033CB")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class BackendNodeConnectionData
{
    [Token(Token = "0x40109BF")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly MongoID ID__BackingField;

    [Token(Token = "0x40109C0")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly MongoID TargetID__BackingField;

    [Token(Token = "0x1700330D")]
    [JsonProperty("id")]
    public MongoID ID
    {
        [Token(Token = "0x6013A44")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A44 token=0x6013A44 RVA=0x7FA000"); }
    }

    [Token(Token = "0x1700330E")]
    [JsonProperty("targetId")]
    public MongoID TargetID
    {
        [Token(Token = "0x6013A45")]
        [Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A45 token=0x6013A45 RVA=0x90B890"); }
    }

    [Token(Token = "0x6013A46")]
    [Address(RVA = "0x127F1A0", Offset = "0x127DBA0", VA = "0x18127F1A0")]
    [JsonConstructor]
    public BackendNodeConnectionData([JsonProperty("id")] MongoID id, [JsonProperty("targetId")] MongoID targetID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A46 token=0x6013A46 RVA=0x127F1A0");
    }
}
