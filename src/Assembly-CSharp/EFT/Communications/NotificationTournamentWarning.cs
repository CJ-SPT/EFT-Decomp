// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023CC")]
public sealed class NotificationTournamentWarning : Notification
{
    [Token(Token = "0x400CC62")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("message")]
    public string Message;

    [Token(Token = "0x1700205D")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E320")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E320 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700205E")]
    public override string Description
    {
        [Token(Token = "0x600E321")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600E321 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Message;
        }
    }

    [Token(Token = "0x600E322")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationTournamentWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E322 token=0x600E322 RVA=0xC9AB50");
    }
}
