// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace ChatShared;

[Token(Token = "0x200107D")]
public class ChatRoomInformation
{
    [Token(Token = "0x40065F5")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x40065F6")]
    [FieldOffset(Offset = "0x18")]
    public float deleteTime;

    [Token(Token = "0x40065F7")]
    [FieldOffset(Offset = "0x1C")]
    public int type;

    [Token(Token = "0x40065F8")]
    [FieldOffset(Offset = "0x20")]
    public DialogueChatMessage message;

    [Token(Token = "0x40065F9")]
    [FieldOffset(Offset = "0x28")]
    public int @new;

    [Token(Token = "0x40065FA")]
    [FieldOffset(Offset = "0x2C")]
    public int attachmentsNew;

    [Token(Token = "0x40065FB")]
    [FieldOffset(Offset = "0x30")]
    public bool pinned;

    [Token(Token = "0x40065FC")]
    [FieldOffset(Offset = "0x38")]
    public string Owner;

    [Token(Token = "0x40065FD")]
    [FieldOffset(Offset = "0x40")]
    public string Name;

    [Token(Token = "0x40065FE")]
    [FieldOffset(Offset = "0x48")]
    public UpdatableChatMember[] Users;

    [Token(Token = "0x6006DAD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChatRoomInformation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DAD token=0x6006DAD RVA=0x6C2000");
    }
}
