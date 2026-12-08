// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023DA")]
public sealed class NotificationAcceptedFriendsRequest : Notification
{
    [Token(Token = "0x400CC7D")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("profile")]
    public UpdatableChatMember ChatMember;

    [Token(Token = "0x17002073")]
    public override string Description
    {
        [Token(Token = "0x600E347")]
        [Address(RVA = "0xC9D0D0", Offset = "0xC9BAD0", VA = "0x180C9D0D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E347 token=0x600E347 RVA=0xC9D0D0"); }
    }

    [Token(Token = "0x600E348")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationAcceptedFriendsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E348 token=0x600E348 RVA=0xC9AB50");
    }
}
