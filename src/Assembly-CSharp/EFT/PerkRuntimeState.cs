// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.SeasonalPerks;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BA4")]
public sealed class PerkRuntimeState
{
    [Token(Token = "0x400A0C4")]
    [FieldOffset(Offset = "0x10")]
    public readonly PerkRuntimeValue[] Values;

    [Token(Token = "0x400A0C5")]
    [FieldOffset(Offset = "0x18")]
    public readonly List<ISeasonalPerkEffect> ActiveEffects;

    [Token(Token = "0x400A0C6")]
    [FieldOffset(Offset = "0x20")]
    public readonly float[] SkillExperienceMultipliers;

    [Token(Token = "0x400A0C7")]
    [FieldOffset(Offset = "0x28")]
    public readonly int[] SkillMaxLevels;

    [Token(Token = "0x400A0C8")]
    [FieldOffset(Offset = "0x30")]
    public readonly List<SecureContainerItemFilterRestrictPerkEffect> SecureContainerRestrictions;

    [Token(Token = "0x400A0C9")]
    [FieldOffset(Offset = "0x38")]
    public readonly List<AllergyPerkEffect> ItemUseEffects;

    [Token(Token = "0x400A0CA")]
    [FieldOffset(Offset = "0x40")]
    public readonly List<AllergyRuntimeEntry> ResolvedItemUseEffects;

    [Token(Token = "0x400A0CB")]
    [FieldOffset(Offset = "0x48")]
    public readonly Dictionary<MongoID, List<AllergyPerkEffect>> ItemUseEffectsByTemplateId;

    [Token(Token = "0x400A0CC")]
    [FieldOffset(Offset = "0x50")]
    public readonly List<ItemResourceDrainMultiplierPerkEffect> ItemResourceUsageEffects;

    [Token(Token = "0x400A0CD")]
    [FieldOffset(Offset = "0x58")]
    public float GlobalSkillExperienceMultiplier;

    [Token(Token = "0x400A0CE")]
    [FieldOffset(Offset = "0x60")]
    private readonly float[] _traderBuyPriceMultipliers;

    [Token(Token = "0x400A0CF")]
    [FieldOffset(Offset = "0x68")]
    private readonly float[] _traderSellPriceMultipliers;

    [Token(Token = "0x400A0D0")]
    [FieldOffset(Offset = "0x70")]
    private readonly float[] _traderRepairPriceMultipliers;

    [Token(Token = "0x400A0D1")]
    [FieldOffset(Offset = "0x78")]
    private readonly float[] _traderInsurancePriceMultipliers;

    [Token(Token = "0x400A0D2")]
    [FieldOffset(Offset = "0x80")]
    private readonly float[] _traderTreatmentPriceMultipliers;

    [Token(Token = "0x600B51A")]
    [Address(RVA = "0x86EF80", Offset = "0x86D980", VA = "0x18086EF80")]
    public PerkRuntimeState(int skillCount, int traderTypesCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B51A token=0x600B51A RVA=0x86EF80");
    }

    [Token(Token = "0x600B51B")]
    [Address(RVA = "0x86FB40", Offset = "0x86E540", VA = "0x18086FB40")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B51B token=0x600B51B RVA=0x86FB40");
    }

    [Token(Token = "0x600B51C")]
    [Address(RVA = "0x86FEE0", Offset = "0x86E8E0", VA = "0x18086FEE0")]
    public void AddActiveEffect(ISeasonalPerkEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B51C token=0x600B51C RVA=0x86FEE0");
    }

    [Token(Token = "0x600B51D")]
    [Address(RVA = "0x86FF40", Offset = "0x86E940", VA = "0x18086FF40")]
    public NumericPerkRuntimeValue GetNumericValue(EPerkRuntimeStatId valueId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B51D token=0x600B51D RVA=0x86FF40");
    }

    [Token(Token = "0x600B51E")]
    [Address(RVA = "0x86FFC0", Offset = "0x86E9C0", VA = "0x18086FFC0")]
    public BoolPerkRuntimeValue GetBoolValue(EPerkRuntimeStatId valueId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B51E token=0x600B51E RVA=0x86FFC0");
    }

    [Token(Token = "0x600B51F")]
    [Address(RVA = "0x870040", Offset = "0x86EA40", VA = "0x180870040")]
    public bool TryGetTraderType(MongoID traderId, out Profile.ETraderType traderType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B51F token=0x600B51F RVA=0x870040");
    }

    [Token(Token = "0x600B520")]
    [Address(RVA = "0x8700F0", Offset = "0x86EAF0", VA = "0x1808700F0")]
    public float GetSkillExperienceMultiplier(ESkillId skillId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B520 token=0x600B520 RVA=0x8700F0");
    }

    [Token(Token = "0x600B521")]
    [Address(RVA = "0x870120", Offset = "0x86EB20", VA = "0x180870120")]
    public int GetSkillMaxLevel(ESkillId skillId, int fallbackLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B521 token=0x600B521 RVA=0x870120");
    }

    [Token(Token = "0x600B522")]
    [Address(RVA = "0x870190", Offset = "0x86EB90", VA = "0x180870190")]
    public float GetTraderPriceMultiplier(Profile.ETraderType traderType, EPerkTradeAction tradeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B522 token=0x600B522 RVA=0x870190");
    }

    [Token(Token = "0x600B523")]
    [Address(RVA = "0x8701F0", Offset = "0x86EBF0", VA = "0x1808701F0")]
    public void ApplyTraderPriceMultiplier(Profile.ETraderType traderType, EPerkTradeAction tradeAction, float multiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B523 token=0x600B523 RVA=0x8701F0");
    }

    [Token(Token = "0x600B524")]
    [Address(RVA = "0x870250", Offset = "0x86EC50", VA = "0x180870250")]
    private float[] GetTraderPriceMultipliers(EPerkTradeAction tradeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B524 token=0x600B524 RVA=0x870250");
    }

    [Token(Token = "0x600B525")]
    [Address(RVA = "0x870330", Offset = "0x86ED30", VA = "0x180870330")]
    private static void ResetTraderMultipliers(float[] multipliers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B525 token=0x600B525 RVA=0x870330");
    }
}
