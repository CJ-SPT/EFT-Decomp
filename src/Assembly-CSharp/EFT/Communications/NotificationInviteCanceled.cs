// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023CF")]
public sealed class NotificationInviteCanceled : Notification
{
    [Token(Token = "0x400CC67")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("aid")]
    public string PlayerAid;

    [Token(Token = "0x400CC68")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("nickname")]
    public string Nickname;

    [Token(Token = "0x17002062")]
    public override string Description
    {
        [Token(Token = "0x600E328")]
        [Address(RVA = "0xC9C660", Offset = "0xC9B060", VA = "0x180C9C660", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E328 token=0x600E328 RVA=0xC9C660"); }
    }

    [Token(Token = "0x600E329")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationInviteCanceled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E329 token=0x600E329 RVA=0xC9AB50");
    }
}
