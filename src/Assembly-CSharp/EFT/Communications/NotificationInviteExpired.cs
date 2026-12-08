// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023D0")]
public sealed class NotificationInviteExpired : Notification
{
    [Token(Token = "0x400CC69")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("aid")]
    public string PlayerAid;

    [Token(Token = "0x400CC6A")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("nickname")]
    public string Nickname;

    [Token(Token = "0x17002063")]
    public override string Description
    {
        [Token(Token = "0x600E32A")]
        [Address(RVA = "0xC9C720", Offset = "0xC9B120", VA = "0x180C9C720", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E32A token=0x600E32A RVA=0xC9C720"); }
    }

    [Token(Token = "0x600E32B")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationInviteExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E32B token=0x600E32B RVA=0xC9AB50");
    }
}
