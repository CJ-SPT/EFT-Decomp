// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023DF")]
public sealed class NotificationStartGame : Notification
{
    [Token(Token = "0x400CC83")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("estimate")]
    public int MatchingEstimateTimeSeconds;

    [Token(Token = "0x17002078")]
    public override string Description
    {
        [Token(Token = "0x600E351")]
        [Address(RVA = "0xC9D4D0", Offset = "0xC9BED0", VA = "0x180C9D4D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E351 token=0x600E351 RVA=0xC9D4D0"); }
    }

    [Token(Token = "0x600E352")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationStartGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E352 token=0x600E352 RVA=0xC9AB50");
    }
}
