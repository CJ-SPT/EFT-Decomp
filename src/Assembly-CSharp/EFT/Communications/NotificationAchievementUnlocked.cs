// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023E9")]
public sealed class NotificationAchievementUnlocked : Notification
{
    [Token(Token = "0x400CC8B")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("achievementId")]
    public string AchievementId;

    [Token(Token = "0x17002085")]
    public override string Description
    {
        [Token(Token = "0x600E368")]
        [Address(RVA = "0xC9D890", Offset = "0xC9C290", VA = "0x180C9D890", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E368 token=0x600E368 RVA=0xC9D890"); }
    }

    [Token(Token = "0x600E369")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationAchievementUnlocked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E369 token=0x600E369 RVA=0xC9AB50");
    }
}
