// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace ChatShared;

[Token(Token = "0x2001075")]
public class ChatContacts
{
    [Token(Token = "0x40065D3")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("friends")]
    public UpdatableChatMember[] EftFriends;

    [Token(Token = "0x40065D4")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ignore")]
    public string[] Ignore;

    [Token(Token = "0x40065D5")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("inIgnoreList")]
    public string[] InIgnoreList;

    [Token(Token = "0x40065D6")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("incomingRequestList")]
    public FriendsInvitation[] IncomingRequestList;

    [Token(Token = "0x40065D7")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("sentRequestList")]
    public FriendsInvitation[] SentRequestList;

    [Token(Token = "0x40065D8")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("steamFriendList")]
    public UpdatableChatMember[] SteamFriendList;

    [Token(Token = "0x6006DA0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChatContacts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA0 token=0x6006DA0 RVA=0x6C2000");
    }
}
