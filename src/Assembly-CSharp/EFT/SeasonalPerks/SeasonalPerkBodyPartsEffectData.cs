// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200294A")]
public abstract class SeasonalPerkBodyPartsEffectData<TPerkEffect, TPerkEffectData> : SeasonalPerkEffectData<TPerkEffect, TPerkEffectData>
    where TPerkEffect : SeasonalPerkEffect<TPerkEffect, TPerkEffectData>
    where TPerkEffectData : SeasonalPerkBodyPartsEffectData<TPerkEffect, TPerkEffectData>
{
    [Token(Token = "0x400E447")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("bodyPartTypes", ItemConverterType = typeof(EnumConverter<EPerkBodyPartType>))]
    private EPerkBodyPartType[] _bodyPartTypes;

    [Token(Token = "0x170026FC")]
    public IEnumerable<EPerkBodyPartType> BodyPartTypes
    {
        [Token(Token = "0x60101BB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101BB token=0x60101BB RVA=unavailable"); }
    }

    [Token(Token = "0x60101BC")]
    protected SeasonalPerkBodyPartsEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101BC token=0x60101BC RVA=unavailable");
    }
}
