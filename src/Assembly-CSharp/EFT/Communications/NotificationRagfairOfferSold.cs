// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023F7")]
public sealed class NotificationRagfairOfferSold : NotificationRagFair
{
    [Token(Token = "0x400CC9E")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("offerId")]
    public string OfferId;

    [Token(Token = "0x400CC9F")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("count")]
    public int Count;

    [Token(Token = "0x400CCA0")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("handbookId")]
    public string HandbookId;

    [Token(Token = "0x1700209A")]
    public override string Description
    {
        [Token(Token = "0x600E39C")]
        [Address(RVA = "0xC9EC20", Offset = "0xC9D620", VA = "0x180C9EC20", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E39C token=0x600E39C RVA=0xC9EC20"); }
    }

    [Token(Token = "0x600E39D")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationRagfairOfferSold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E39D token=0x600E39D RVA=0xC9AB50");
    }
}
