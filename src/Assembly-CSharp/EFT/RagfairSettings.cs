// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001756")]
public sealed class RagfairSettings
{
    [Token(Token = "0x2001757")]
    public sealed class OfferCount
    {
        [Token(Token = "0x4008B7B")]
        [FieldOffset(Offset = "0x10")]
        public float from;

        [Token(Token = "0x4008B7C")]
        [FieldOffset(Offset = "0x14")]
        public float to;

        [Token(Token = "0x4008B7D")]
        [FieldOffset(Offset = "0x18")]
        public int count;

        [Token(Token = "0x4008B7E")]
        [FieldOffset(Offset = "0x1C")]
        public int countForSpecialEditions;

        [Token(Token = "0x600981E")]
        [Address(RVA = "0x2524DC0", Offset = "0x25237C0", VA = "0x182524DC0")]
        public OfferCount(float from, float to, int count, int countForSpecialEditions)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600981E token=0x600981E RVA=0x2524DC0");
        }
    }

    [Token(Token = "0x4008B6C")]
    [FieldOffset(Offset = "0x10")]
    public bool enabled;

    [Token(Token = "0x4008B6D")]
    [FieldOffset(Offset = "0x14")]
    public int minUserLevel;

    [Token(Token = "0x4008B6E")]
    [FieldOffset(Offset = "0x18")]
    public float communityItemTax;

    [Token(Token = "0x4008B6F")]
    [FieldOffset(Offset = "0x1C")]
    public float communityRequirementTax;

    [Token(Token = "0x4008B70")]
    [FieldOffset(Offset = "0x20")]
    public float offerDurationTimeInHour;

    [Token(Token = "0x4008B71")]
    [FieldOffset(Offset = "0x24")]
    public float offerDurationTimeInHourAfterRemove;

    [Token(Token = "0x4008B72")]
    [FieldOffset(Offset = "0x28")]
    public int delaySinceOfferAdd;

    [Token(Token = "0x4008B73")]
    [FieldOffset(Offset = "0x30")]
    public double RagfairTurnOnTimestamp;

    [Token(Token = "0x4008B74")]
    [FieldOffset(Offset = "0x38")]
    public float renewCommunityTax;

    [Token(Token = "0x4008B75")]
    [FieldOffset(Offset = "0x3C")]
    public float renewPricePerHour;

    [Token(Token = "0x4008B76")]
    [FieldOffset(Offset = "0x40")]
    public bool isOnlyFoundInRaidAllowed;

    [Token(Token = "0x4008B77")]
    [FieldOffset(Offset = "0x48")]
    public OfferCount[] maxActiveOfferCount;

    [Token(Token = "0x4008B78")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("sellInOnePiece")]
    public int SellInOnePiece;

    [Token(Token = "0x4008B79")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("ItemRestrictions")]
    public RagfairItemRestrictions[] ItemRestrictions;

    [Token(Token = "0x4008B7A")]
    [FieldOffset(Offset = "0x60")]
    public bool RagfairMinUserLevelByCategory;

    [Token(Token = "0x170016FA")]
    public TimeSpan DefaultDuration
    {
        [Token(Token = "0x600981C")]
        [Address(RVA = "0x2524C60", Offset = "0x2523660", VA = "0x182524C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600981C token=0x600981C RVA=0x2524C60"); }
    }

    [Token(Token = "0x600981D")]
    [Address(RVA = "0x2524D00", Offset = "0x2523700", VA = "0x182524D00")]
    public RagfairSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600981D token=0x600981D RVA=0x2524D00");
    }
}
