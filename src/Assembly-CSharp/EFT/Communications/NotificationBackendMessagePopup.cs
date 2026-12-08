// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023CB")]
public sealed class NotificationBackendMessagePopup : Notification
{
    [Token(Token = "0x400CC60")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("message")]
    public string Message;

    [Token(Token = "0x400CC61")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("image")]
    public string ImageUrl;

    [Token(Token = "0x17002059")]
    [JsonIgnore]
    public string HeaderLocalized
    {
        [Token(Token = "0x600E31B")]
        [Address(RVA = "0xC9C410", Offset = "0xC9AE10", VA = "0x180C9C410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E31B token=0x600E31B RVA=0xC9C410"); }
    }

    [Token(Token = "0x1700205A")]
    [JsonIgnore]
    public string DescriptionLocalized
    {
        [Token(Token = "0x600E31C")]
        [Address(RVA = "0xC9C4C0", Offset = "0xC9AEC0", VA = "0x180C9C4C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E31C token=0x600E31C RVA=0xC9C4C0"); }
    }

    [Token(Token = "0x1700205B")]
    public override string Description
    {
        [Token(Token = "0x600E31D")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600E31D nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Message;
        }
    }

    [Token(Token = "0x1700205C")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E31E")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E31E nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600E31F")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationBackendMessagePopup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E31F token=0x600E31F RVA=0xC9AB50");
    }
}
