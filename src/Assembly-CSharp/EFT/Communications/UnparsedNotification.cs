// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x2002395")]
public sealed class UnparsedNotification
{
    [Token(Token = "0x400CC02")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("type")]
    public ENotificationType Type;

    [Token(Token = "0x400CC03")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("eventId")]
    public string EventId;

    [Token(Token = "0x600E276")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UnparsedNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E276 token=0x600E276 RVA=0x6C2000");
    }
}
