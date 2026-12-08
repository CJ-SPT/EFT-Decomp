// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023F6")]
public sealed class NotificationRagfairNewRating : NotificationRagFair
{
    [Token(Token = "0x400CC9C")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("rating")]
    public float Rating;

    [Token(Token = "0x400CC9D")]
    [FieldOffset(Offset = "0x34")]
    [JsonProperty("isRatingGrowing")]
    public bool IsRatingGrowing;

    [Token(Token = "0x17002098")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E399")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E399 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002099")]
    public override string Description
    {
        [Token(Token = "0x600E39A")]
        [Address(RVA = "0xC9EB80", Offset = "0xC9D580", VA = "0x180C9EB80", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E39A token=0x600E39A RVA=0xC9EB80"); }
    }

    [Token(Token = "0x600E39B")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationRagfairNewRating()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E39B token=0x600E39B RVA=0xC9AB50");
    }
}
