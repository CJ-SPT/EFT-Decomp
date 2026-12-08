// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200295D")]
public sealed class ScheduledMailPerkEffectData : SeasonalPerkEffectData<ScheduledMailPerkEffect, ScheduledMailPerkEffectData>
{
    [Token(Token = "0x400E44D")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("periodUnixSeconds")]
    public readonly int PeriodUnixSeconds;

    [Token(Token = "0x400E44E")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("mailTemplateId")]
    public readonly string MailTemplateId;

    [Token(Token = "0x60101E2")]
    [Address(RVA = "0xED9400", Offset = "0xED7E00", VA = "0x180ED9400", Slot = "5")]
    public override ScheduledMailPerkEffect CreateEffect(ISeasonalPerk parent, SeasonalPerkEffectParametersData effectParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101E2 token=0x60101E2 RVA=0xED9400");
    }

    [Token(Token = "0x60101E3")]
    [Address(RVA = "0xED94A0", Offset = "0xED7EA0", VA = "0x180ED94A0")]
    public ScheduledMailPerkEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101E3 token=0x60101E3 RVA=0xED94A0");
    }
}
