// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023E4")]
public sealed class NotificationLeaderChanged : Notification
{
    [Token(Token = "0x400CC87")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("owner")]
    public string OwnerAid;

    [Token(Token = "0x17002080")]
    public override string Description
    {
        [Token(Token = "0x600E35E")]
        [Address(RVA = "0xC9D610", Offset = "0xC9C010", VA = "0x180C9D610", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E35E token=0x600E35E RVA=0xC9D610"); }
    }

    [Token(Token = "0x600E35F")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationLeaderChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E35F token=0x600E35F RVA=0xC9AB50");
    }
}
