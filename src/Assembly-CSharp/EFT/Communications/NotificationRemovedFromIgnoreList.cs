// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023DD")]
public sealed class NotificationRemovedFromIgnoreList : Notification
{
    [Token(Token = "0x400CC81")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("profile")]
    public UpdatableChatMember Profile;

    [Token(Token = "0x17002076")]
    public override string Description
    {
        [Token(Token = "0x600E34D")]
        [Address(RVA = "0xC9D330", Offset = "0xC9BD30", VA = "0x180C9D330", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E34D token=0x600E34D RVA=0xC9D330"); }
    }

    [Token(Token = "0x600E34E")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationRemovedFromIgnoreList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E34E token=0x600E34E RVA=0xC9AB50");
    }
}
