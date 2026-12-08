// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002965")]
public sealed class SeasonalPerkEffectJsonConverter : JsonConverter<ISeasonalPerkEffectData>
{
    [Token(Token = "0x400E454")]
    private const string EFFECT_ID_KEY = "effectId";

    [Token(Token = "0x170026FE")]
    public override bool CanWrite
    {
        [Token(Token = "0x60101F2")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x060101F2 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60101F3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void WriteJson(JsonWriter writer, ISeasonalPerkEffectData value, JsonSerializer serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101F3 token=0x60101F3 RVA=0x6C2000");
    }

    [Token(Token = "0x60101F4")]
    [Address(RVA = "0xED9BC0", Offset = "0xED85C0", VA = "0x180ED9BC0", Slot = "10")]
    public override ISeasonalPerkEffectData ReadJson(
        JsonReader reader,
        Type objectType,
        ISeasonalPerkEffectData existingValue,
        bool hasExistingValue,
        JsonSerializer serializer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101F4 token=0x60101F4 RVA=0xED9BC0");
    }

    [Token(Token = "0x60101F5")]
    [Address(RVA = "0xEDB040", Offset = "0xED9A40", VA = "0x180EDB040")]
    public SeasonalPerkEffectJsonConverter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101F5 token=0x60101F5 RVA=0xEDB040");
    }
}
