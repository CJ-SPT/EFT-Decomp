// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023E2")]
public sealed class NotificationGroupMatchRaidNotReady : Notification
{
    [Token(Token = "0x400CC86")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("aid")]
    public string PlayerAid;

    [Token(Token = "0x1700207D")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E359")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E359 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700207E")]
    public override string Description
    {
        [Token(Token = "0x600E35A")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E35A token=0x600E35A RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x600E35B")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationGroupMatchRaidNotReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E35B token=0x600E35B RVA=0xC9AB50");
    }
}
