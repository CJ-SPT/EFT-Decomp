// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace ChatShared;

[Token(Token = "0x2001077")]
public class FriendsInvitation
{
    [Token(Token = "0x40065DA")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string _id;

    [Token(Token = "0x40065DB")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("from")]
    public UpdatableChatMember From;

    [Token(Token = "0x40065DC")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("to")]
    public UpdatableChatMember To;

    [Token(Token = "0x40065DD")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("date")]
    public double Date;

    [Token(Token = "0x40065DE")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("profile")]
    public UpdatableChatMember Profile;

    [Token(Token = "0x6006DA2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FriendsInvitation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA2 token=0x6006DA2 RVA=0x6C2000");
    }
}
