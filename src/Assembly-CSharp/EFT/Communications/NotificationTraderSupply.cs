// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023CD")]
public sealed class NotificationTraderSupply : Notification
{
    [Token(Token = "0x400CC63")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("tid")]
    public string TraderId;

    [Token(Token = "0x1700205F")]
    public override string Description
    {
        [Token(Token = "0x600E323")]
        [Address(RVA = "0xC9C570", Offset = "0xC9AF70", VA = "0x180C9C570", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E323 token=0x600E323 RVA=0xC9C570"); }
    }

    [Token(Token = "0x600E324")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationTraderSupply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E324 token=0x600E324 RVA=0xC9AB50");
    }
}
