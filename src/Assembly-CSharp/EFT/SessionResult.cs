// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C38")]
public sealed class SessionResult
{
    [Token(Token = "0x400A4F7")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("profile")]
    public UnparsedData profile;

    [Token(Token = "0x400A4F8")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("result")]
    public ExitStatus result;

    [Token(Token = "0x400A4F9")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("killerId")]
    public string killerId;

    [Token(Token = "0x400A4FA")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("killerAid")]
    public string killerAid;

    [Token(Token = "0x400A4FB")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("exitName")]
    public string exitName;

    [Token(Token = "0x400A4FC")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("inSession")]
    public bool inSession;

    [Token(Token = "0x400A4FD")]
    [FieldOffset(Offset = "0x39")]
    [JsonProperty("favorite")]
    public bool favorite;

    [Token(Token = "0x400A4FE")]
    [FieldOffset(Offset = "0x3C")]
    [JsonProperty("playTime")]
    public int playTime;

    [Token(Token = "0x400A4FF")]
    [FieldOffset(Offset = "0x40")]
    [JsonIgnore]
    public InsuredProfileItems[] InsuredItems;

    [Token(Token = "0x400A500")]
    [FieldOffset(Offset = "0x48")]
    [JsonIgnore]
    public string ProfileId;

    [Token(Token = "0x600BB36")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SessionResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB36 token=0x600BB36 RVA=0x6C2000");
    }
}
