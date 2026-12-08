// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023DE")]
public sealed class NotificationDeclinedFriendsRequest : Notification
{
    [Token(Token = "0x400CC82")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("profile")]
    public UpdatableChatMember Profile;

    [Token(Token = "0x17002077")]
    public override string Description
    {
        [Token(Token = "0x600E34F")]
        [Address(RVA = "0xC9D400", Offset = "0xC9BE00", VA = "0x180C9D400", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E34F token=0x600E34F RVA=0xC9D400"); }
    }

    [Token(Token = "0x600E350")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationDeclinedFriendsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E350 token=0x600E350 RVA=0xC9AB50");
    }
}
