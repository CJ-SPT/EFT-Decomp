// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023CE")]
public sealed class NotificationInviteReceived : Notification
{
    [Token(Token = "0x400CC64")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("requestId")]
    public string RequestId;

    [Token(Token = "0x400CC65")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("from")]
    public string Aid;

    [Token(Token = "0x400CC66")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("members")]
    public GroupPlayer[] Members;

    [Token(Token = "0x17002060")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E325")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E325 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002061")]
    public override string Description
    {
        [Token(Token = "0x600E326")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E326 token=0x600E326 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x600E327")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationInviteReceived()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E327 token=0x600E327 RVA=0xC9AB50");
    }
}
