// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.ComponentModel;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x200142D")]
public class QuestItem
{
    [Token(Token = "0x4007ABA")]
    [FieldOffset(Offset = "0x10")]
    public string _id;

    [Token(Token = "0x4007ABB")]
    [FieldOffset(Offset = "0x18")]
    public string _tpl;

    [Token(Token = "0x4007ABC")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    [DefaultValue(null)]
    public string parentId;

    [Token(Token = "0x60082F9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QuestItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082F9 token=0x60082F9 RVA=0x6C2000");
    }
}
