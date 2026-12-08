// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x2002415")]
public sealed class NotificationExpansionsLabelsUpdated : Notification
{
    [Token(Token = "0x400CCCA")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("newOffers")]
    public int NewOffersCount;

    [Token(Token = "0x400CCCB")]
    [FieldOffset(Offset = "0x34")]
    [JsonProperty("freeOffers")]
    public int FreeOffersCount;

    [Token(Token = "0x400CCCC")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("saleOffers")]
    public int SaleOffersCount;

    [Token(Token = "0x170020CD")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E3FF")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E3FF nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170020CE")]
    public override string Description
    {
        [Token(Token = "0x600E400")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E400 token=0x600E400 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x600E401")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationExpansionsLabelsUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E401 token=0x600E401 RVA=0xC9AB50");
    }
}
