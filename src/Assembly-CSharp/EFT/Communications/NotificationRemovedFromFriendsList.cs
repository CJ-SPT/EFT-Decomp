// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023D6")]
public sealed class NotificationRemovedFromFriendsList : Notification
{
    [Token(Token = "0x400CC77")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("profile")]
    public UpdatableChatMember ChatMember;

    [Token(Token = "0x1700206A")]
    public override string Description
    {
        [Token(Token = "0x600E337")]
        [Address(RVA = "0xC9CB00", Offset = "0xC9B500", VA = "0x180C9CB00", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E337 token=0x600E337 RVA=0xC9CB00"); }
    }

    [Token(Token = "0x600E338")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationRemovedFromFriendsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E338 token=0x600E338 RVA=0xC9AB50");
    }
}
