// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023DB")]
public sealed class NotificationYouWasKickedFromDialogue : Notification
{
    [Token(Token = "0x400CC7E")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("groupId")]
    public string GroupId;

    [Token(Token = "0x400CC7F")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("groupName")]
    public string GroupName;

    [Token(Token = "0x17002074")]
    public override string Description
    {
        [Token(Token = "0x600E349")]
        [Address(RVA = "0xC9D1A0", Offset = "0xC9BBA0", VA = "0x180C9D1A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E349 token=0x600E349 RVA=0xC9D1A0"); }
    }

    [Token(Token = "0x600E34A")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationYouWasKickedFromDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E34A token=0x600E34A RVA=0xC9AB50");
    }
}
