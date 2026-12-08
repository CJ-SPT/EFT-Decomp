// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023F5")]
public sealed class NotificationInGameUnBan : Notification
{
    [Token(Token = "0x400CC9B")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("banType")]
    public EBanType BanType;

    [Token(Token = "0x17002097")]
    public override string Description
    {
        [Token(Token = "0x600E397")]
        [Address(RVA = "0xC9E9C0", Offset = "0xC9D3C0", VA = "0x180C9E9C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E397 token=0x600E397 RVA=0xC9E9C0"); }
    }

    [Token(Token = "0x600E398")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationInGameUnBan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E398 token=0x600E398 RVA=0xC9AB50");
    }
}
