// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Expansions;

[Token(Token = "0x2002361")]
public sealed class ExpansionsOfferPayload
{
    [Token(Token = "0x400CAE8")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("offerId")]
    public string OfferId;

    [Token(Token = "0x400CAE9")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("bonusTypes")]
    public EBonusType[] BonusTypes;

    [Token(Token = "0x600E199")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExpansionsOfferPayload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E199 token=0x600E199 RVA=0x6C2000");
    }
}
