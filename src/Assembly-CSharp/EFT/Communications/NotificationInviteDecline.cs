// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023D2")]
public sealed class NotificationInviteDecline : Notification
{
    [Token(Token = "0x400CC70")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("aid")]
    public string PlayerAid;

    [Token(Token = "0x400CC71")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("Nickname")]
    public string Name;

    [Token(Token = "0x17002065")]
    public override string Description
    {
        [Token(Token = "0x600E32E")]
        [Address(RVA = "0xC9C8A0", Offset = "0xC9B2A0", VA = "0x180C9C8A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E32E token=0x600E32E RVA=0xC9C8A0"); }
    }

    [Token(Token = "0x600E32F")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationInviteDecline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E32F token=0x600E32F RVA=0xC9AB50");
    }
}
