// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace ChatShared;

[Token(Token = "0x200106C")]
public sealed class ChatServerState
{
    [Token(Token = "0x40065C6")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string ServerId;

    [Token(Token = "0x40065C7")]
    [FieldOffset(Offset = "0x18")]
    public int RegistrationId;

    [Token(Token = "0x40065C8")]
    [FieldOffset(Offset = "0x20")]
    public string VersionId;

    [Token(Token = "0x40065C9")]
    [FieldOffset(Offset = "0x28")]
    public string Ip;

    [Token(Token = "0x40065CA")]
    [FieldOffset(Offset = "0x30")]
    public int Port;

    [Token(Token = "0x40065CB")]
    [FieldOffset(Offset = "0x38")]
    public DateTime DateTime;

    [Token(Token = "0x40065CC")]
    [FieldOffset(Offset = "0x40")]
    public ChatRoomState[] Chats;

    [Token(Token = "0x40065CD")]
    [FieldOffset(Offset = "0x48")]
    public string[] Regions;

    [Token(Token = "0x6006D76")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChatServerState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D76 token=0x6006D76 RVA=0x6C2000");
    }
}
