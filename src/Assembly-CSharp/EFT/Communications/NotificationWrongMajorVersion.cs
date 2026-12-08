// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023C9")]
public sealed class NotificationWrongMajorVersion : Notification
{
    [Token(Token = "0x400CC5C")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("groupId")]
    public string GroupId;

    [Token(Token = "0x400CC5D")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("uid")]
    public string PlayerId;

    [Token(Token = "0x400CC5E")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("Nickname")]
    public string Name;

    [Token(Token = "0x17002055")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E315")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E315 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002056")]
    public override string Description
    {
        [Token(Token = "0x600E316")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E316 token=0x600E316 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x600E317")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationWrongMajorVersion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E317 token=0x600E317 RVA=0xC9AB50");
    }
}
