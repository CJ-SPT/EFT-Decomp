// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023E1")]
public sealed class NotificationGroupMatchRaidReady : Notification
{
    [Token(Token = "0x400CC85")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("extendedProfile")]
    public GroupPlayer GroupPlayer;

    [Token(Token = "0x1700207B")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E356")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E356 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700207C")]
    public override string Description
    {
        [Token(Token = "0x600E357")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E357 token=0x600E357 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x600E358")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationGroupMatchRaidReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E358 token=0x600E358 RVA=0xC9AB50");
    }
}
