// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023DC")]
public sealed class NotificationAddedToIgnoreList : Notification
{
    [Token(Token = "0x400CC80")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("profile")]
    public UpdatableChatMember Profile;

    [Token(Token = "0x17002075")]
    public override string Description
    {
        [Token(Token = "0x600E34B")]
        [Address(RVA = "0xC9D260", Offset = "0xC9BC60", VA = "0x180C9D260", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E34B token=0x600E34B RVA=0xC9D260"); }
    }

    [Token(Token = "0x600E34C")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationAddedToIgnoreList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E34C token=0x600E34C RVA=0xC9AB50");
    }
}
