// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023F4")]
public sealed class NotificationInGameBan : Notification
{
    [Token(Token = "0x400CC99")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("banType")]
    public EBanType BanType;

    [Token(Token = "0x400CC9A")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("dateTime")]
    public long DateTime;

    [Token(Token = "0x17002095")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E394")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E394 token=0x600E394 RVA=0xB5B000"); }
    }

    [Token(Token = "0x17002096")]
    public override string Description
    {
        [Token(Token = "0x600E395")]
        [Address(RVA = "0xC9E800", Offset = "0xC9D200", VA = "0x180C9E800", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E395 token=0x600E395 RVA=0xC9E800"); }
    }

    [Token(Token = "0x600E396")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationInGameBan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E396 token=0x600E396 RVA=0xC9AB50");
    }
}
