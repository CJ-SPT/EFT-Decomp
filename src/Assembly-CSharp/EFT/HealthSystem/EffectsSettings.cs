// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Audio;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002C5F")]
public class EffectsSettings
{
    [Token(Token = "0x2002C60")]
    public class ExistenceSettings
    {
        [Token(Token = "0x400F1BA")]
        [FieldOffset(Offset = "0x10")]
        public float EnergyLoopTime;

        [Token(Token = "0x400F1BB")]
        [FieldOffset(Offset = "0x14")]
        public float HydrationLoopTime;

        [Token(Token = "0x400F1BC")]
        [FieldOffset(Offset = "0x18")]
        public float EnergyDamage;

        [Token(Token = "0x400F1BD")]
        [FieldOffset(Offset = "0x1C")]
        public float HydrationDamage;

        [Token(Token = "0x400F1BE")]
        [FieldOffset(Offset = "0x20")]
        public float DestroyedStomachEnergyTimeFactor;

        [Token(Token = "0x400F1BF")]
        [FieldOffset(Offset = "0x24")]
        public float DestroyedStomachHydrationTimeFactor;

        [Token(Token = "0x6011526")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ExistenceSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011526 token=0x6011526 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C61")]
    public class DehydrationSettings
    {
        [Token(Token = "0x400F1C0")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F1C1")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x400F1C2")]
        [FieldOffset(Offset = "0x18")]
        public float DamageOnStrongDehydration;

        [Token(Token = "0x400F1C3")]
        [FieldOffset(Offset = "0x1C")]
        public float StrongDehydrationLoopTime;

        [Token(Token = "0x6011527")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DehydrationSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011527 token=0x6011527 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C62")]
    public class BleedingSettings
    {
        [Token(Token = "0x400F1C4")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F1C5")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x400F1C6")]
        [FieldOffset(Offset = "0x18")]
        public float DamageEnergy;

        [Token(Token = "0x400F1C7")]
        [FieldOffset(Offset = "0x1C")]
        public float DamageHealth;

        [Token(Token = "0x400F1C8")]
        [FieldOffset(Offset = "0x20")]
        public float EnergyLoopTime;

        [Token(Token = "0x400F1C9")]
        [FieldOffset(Offset = "0x24")]
        public float HealthLoopTime;

        [Token(Token = "0x400F1CA")]
        [FieldOffset(Offset = "0x28")]
        public float DamageHealthDehydrated;

        [Token(Token = "0x400F1CB")]
        [FieldOffset(Offset = "0x2C")]
        public float HealthLoopTimeDehydrated;

        [Token(Token = "0x400F1CC")]
        [FieldOffset(Offset = "0x30")]
        public float LifeTimeDehydrated;

        [Token(Token = "0x400F1CD")]
        [FieldOffset(Offset = "0x34")]
        public int HealExperience;

        [Token(Token = "0x400F1CE")]
        [FieldOffset(Offset = "0x38")]
        public float RemovePrice;

        [Token(Token = "0x400F1CF")]
        [FieldOffset(Offset = "0x3C")]
        public float EliteVitalityDuration;

        [Token(Token = "0x400F1D0")]
        [FieldOffset(Offset = "0x40")]
        public ProbabilitySetting Probability;

        [Token(Token = "0x6011528")]
        [Address(RVA = "0x10321A0", Offset = "0x1030BA0", VA = "0x1810321A0")]
        public BleedingSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011528 token=0x6011528 RVA=0x10321A0");
        }
    }

    [Token(Token = "0x2002C63")]
    public class FractureSettings
    {
        [Token(Token = "0x400F1D1")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F1D2")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x400F1D3")]
        [FieldOffset(Offset = "0x18")]
        public int HealExperience;

        [Token(Token = "0x400F1D4")]
        [FieldOffset(Offset = "0x1C")]
        public float RemovePrice;

        [Token(Token = "0x400F1D5")]
        [FieldOffset(Offset = "0x20")]
        public ProbabilitySetting FallingProbability;

        [Token(Token = "0x400F1D6")]
        [FieldOffset(Offset = "0x28")]
        public ProbabilitySetting BulletHitProbability;

        [Token(Token = "0x6011529")]
        [Address(RVA = "0x1032230", Offset = "0x1030C30", VA = "0x181032230")]
        public FractureSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011529 token=0x6011529 RVA=0x1032230");
        }
    }

    [Token(Token = "0x2002C64")]
    public sealed class ContusionHearingSettings : HearingFadeSettings
    {
        [Token(Token = "0x400F1D7")]
        [FieldOffset(Offset = "0x28")]
        public float MinDuration;

        [Token(Token = "0x400F1D8")]
        [FieldOffset(Offset = "0x2C")]
        public float DurationMultiplier;

        [Token(Token = "0x400F1D9")]
        [FieldOffset(Offset = "0x30")]
        public float CurveSpeedMultiplier;

        [Token(Token = "0x601152A")]
        [Address(RVA = "0x1032340", Offset = "0x1030D40", VA = "0x181032340")]
        public ContusionHearingSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601152A token=0x601152A RVA=0x1032340");
        }
    }

    [Token(Token = "0x2002C65")]
    public class ContusionSettings
    {
        [Token(Token = "0x400F1DA")]
        [FieldOffset(Offset = "0x10")]
        public ContusionHearingSettings Hearing;

        [Token(Token = "0x601152B")]
        [Address(RVA = "0x1032380", Offset = "0x1030D80", VA = "0x181032380")]
        public ContusionSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601152B token=0x601152B RVA=0x1032380");
        }
    }

    [Token(Token = "0x2002C66")]
    public class DisorientationSettings
    {
        [Token(Token = "0x601152C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DisorientationSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601152C token=0x601152C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C67")]
    public class ExhaustionSettings
    {
        [Token(Token = "0x400F1DB")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F1DC")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x400F1DD")]
        [FieldOffset(Offset = "0x18")]
        public float Damage;

        [Token(Token = "0x400F1DE")]
        [FieldOffset(Offset = "0x1C")]
        public float DamageLoopTime;

        [Token(Token = "0x601152D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ExhaustionSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601152D token=0x601152D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C68")]
    public class LowEdgeHealthSettings
    {
        [Token(Token = "0x400F1DF")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F1E0")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x400F1E1")]
        [FieldOffset(Offset = "0x18")]
        public float StartCommonHealth;

        [Token(Token = "0x601152E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LowEdgeHealthSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601152E token=0x601152E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C69")]
    public class RadExposureSettings
    {
        [Token(Token = "0x400F1E2")]
        [FieldOffset(Offset = "0x10")]
        public float Damage;

        [Token(Token = "0x400F1E3")]
        [FieldOffset(Offset = "0x14")]
        public float DamageLoopTime;

        [Token(Token = "0x601152F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RadExposureSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601152F token=0x601152F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C6A")]
    public class StunSettings
    {
        [Token(Token = "0x6011530")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StunSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011530 token=0x6011530 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C6B")]
    public class IntoxicationSettings
    {
        [Token(Token = "0x400F1E4")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F1E5")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x400F1E6")]
        [FieldOffset(Offset = "0x18")]
        public float DamageHealth;

        [Token(Token = "0x400F1E7")]
        [FieldOffset(Offset = "0x1C")]
        public float HealthLoopTime;

        [Token(Token = "0x400F1E8")]
        [FieldOffset(Offset = "0x20")]
        public int HealExperience;

        [Token(Token = "0x400F1E9")]
        [FieldOffset(Offset = "0x24")]
        public float RemovePrice;

        [Token(Token = "0x6011531")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public IntoxicationSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011531 token=0x6011531 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C6C")]
    public class LethalIntoxicationSettings
    {
        [Token(Token = "0x400F1EA")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F1EB")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x400F1EC")]
        [FieldOffset(Offset = "0x18")]
        public int HealExperience;

        [Token(Token = "0x400F1ED")]
        [FieldOffset(Offset = "0x1C")]
        public float RemovePrice;

        [Token(Token = "0x6011532")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LethalIntoxicationSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011532 token=0x6011532 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C6D")]
    public class HealerSettings
    {
        [Token(Token = "0x6011533")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HealerSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011533 token=0x6011533 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C6E")]
    public class RegenerationSettings
    {
        [Token(Token = "0x2002C6F")]
        public class HealthSettings
        {
            [Token(Token = "0x400F1F4")]
            [FieldOffset(Offset = "0x10")]
            public float Value;

            [Token(Token = "0x6011535")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public HealthSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011535 token=0x6011535 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2002C70")]
        public class InfluenceSettings
        {
            [Token(Token = "0x400F1F5")]
            [FieldOffset(Offset = "0x10")]
            public float HealthSlowDownPercentage;

            [Token(Token = "0x400F1F6")]
            [FieldOffset(Offset = "0x14")]
            public float HydrationSlowDownPercentage;

            [Token(Token = "0x400F1F7")]
            [FieldOffset(Offset = "0x18")]
            public float EnergySlowDownPercentage;

            [Token(Token = "0x6011536")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public InfluenceSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011536 token=0x6011536 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x400F1EE")]
        [FieldOffset(Offset = "0x10")]
        public float LoopTime;

        [Token(Token = "0x400F1EF")]
        [FieldOffset(Offset = "0x14")]
        public float MinimumHealthPercentage;

        [Token(Token = "0x400F1F0")]
        [FieldOffset(Offset = "0x18")]
        public float Energy;

        [Token(Token = "0x400F1F1")]
        [FieldOffset(Offset = "0x1C")]
        public float Hydration;

        [Token(Token = "0x400F1F2")]
        [FieldOffset(Offset = "0x20")]
        public Dictionary<EBodyPart, HealthSettings> BodyHealth;

        [Token(Token = "0x400F1F3")]
        [FieldOffset(Offset = "0x28")]
        public Dictionary<string, InfluenceSettings> Influences;

        [Token(Token = "0x6011534")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RegenerationSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011534 token=0x6011534 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C71")]
    public class WoundSettings
    {
        [Token(Token = "0x400F1F8")]
        [FieldOffset(Offset = "0x10")]
        public float WorkingTime;

        [Token(Token = "0x400F1F9")]
        [FieldOffset(Offset = "0x14")]
        public float ThresholdMin;

        [Token(Token = "0x400F1FA")]
        [FieldOffset(Offset = "0x18")]
        public float ThresholdMax;

        [Token(Token = "0x6011537")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WoundSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011537 token=0x6011537 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C72")]
    public class ChronicStaminaFatigueSettings
    {
        [Token(Token = "0x400F1FB")]
        [FieldOffset(Offset = "0x10")]
        public float EnergyRate;

        [Token(Token = "0x400F1FC")]
        [FieldOffset(Offset = "0x14")]
        public float TicksEvery;

        [Token(Token = "0x400F1FD")]
        [FieldOffset(Offset = "0x18")]
        public float WorkingTime;

        [Token(Token = "0x400F1FE")]
        [FieldOffset(Offset = "0x1C")]
        public float EnergyRatePerStack;

        [Token(Token = "0x6011538")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChronicStaminaFatigueSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011538 token=0x6011538 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C73")]
    public class BerserkSettings
    {
        [Token(Token = "0x400F1FF")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F200")]
        [FieldOffset(Offset = "0x14")]
        public float WorkingTime;

        [Token(Token = "0x400F201")]
        [FieldOffset(Offset = "0x18")]
        public float DefaultResidueTime;

        [Token(Token = "0x6011539")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BerserkSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011539 token=0x6011539 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C74")]
    public class FlashSettings
    {
        [Token(Token = "0x601153A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FlashSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601153A token=0x601153A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C75")]
    public class MedEffectSettings
    {
        [Token(Token = "0x400F202")]
        [FieldOffset(Offset = "0x10")]
        public float LoopTime;

        [Token(Token = "0x400F203")]
        [FieldOffset(Offset = "0x14")]
        public float StartDelay;

        [Token(Token = "0x400F204")]
        [FieldOffset(Offset = "0x18")]
        public float DrinkStartDelay;

        [Token(Token = "0x400F205")]
        [FieldOffset(Offset = "0x1C")]
        public float FoodStartDelay;

        [Token(Token = "0x400F206")]
        [FieldOffset(Offset = "0x20")]
        public float DrugsStartDelay;

        [Token(Token = "0x400F207")]
        [FieldOffset(Offset = "0x24")]
        public float MedKitStartDelay;

        [Token(Token = "0x400F208")]
        [FieldOffset(Offset = "0x28")]
        public float MedicalStartDelay;

        [Token(Token = "0x400F209")]
        [FieldOffset(Offset = "0x2C")]
        public float StimulatorStartDelay;

        [Token(Token = "0x601153B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MedEffectSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601153B token=0x601153B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C76")]
    public class PainSettings
    {
        [Token(Token = "0x400F20A")]
        [FieldOffset(Offset = "0x10")]
        public float TremorDelay;

        [Token(Token = "0x400F20B")]
        [FieldOffset(Offset = "0x14")]
        public int HealExperience;

        [Token(Token = "0x601153C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PainSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601153C token=0x601153C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C77")]
    public class PainKillerSettings
    {
        [Token(Token = "0x601153D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PainKillerSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601153D token=0x601153D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C78")]
    public class SandingScreenSettings
    {
        [Token(Token = "0x601153E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SandingScreenSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601153E token=0x601153E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C79")]
    public class StimulatorSettings
    {
        [Token(Token = "0x2002C7A")]
        public class StimulatorBuffSettings : ICloneable
        {
            [Token(Token = "0x400F20E")]
            [FieldOffset(Offset = "0x10")]
            public EStimulatorBuffType BuffType;

            [Token(Token = "0x400F20F")]
            [FieldOffset(Offset = "0x14")]
            public float Chance;

            [Token(Token = "0x400F210")]
            [FieldOffset(Offset = "0x18")]
            public float Delay;

            [Token(Token = "0x400F211")]
            [FieldOffset(Offset = "0x1C")]
            public float Duration;

            [Token(Token = "0x400F212")]
            [FieldOffset(Offset = "0x20")]
            public float Value;

            [Token(Token = "0x400F213")]
            [FieldOffset(Offset = "0x24")]
            public bool AbsoluteValue;

            [Token(Token = "0x400F214")]
            [FieldOffset(Offset = "0x28")]
            public string SkillName;

            [Token(Token = "0x400F215")]
            [FieldOffset(Offset = "0x30")]
            public ProbabilitySetting Probability;

            [Token(Token = "0x400F216")]
            [FieldOffset(Offset = "0x38")]
            public EBodyPart[] AppliesTo;

            [Token(Token = "0x400F217")]
            [FieldOffset(Offset = "0x40")]
            public EPlayerSideMask ApplyToSide;

            [Token(Token = "0x400F218")]
            [FieldOffset(Offset = "0x48")]
            public WildSpawnType[] ApplyToRole;

            [Token(Token = "0x400F219")]
            [FieldOffset(Offset = "0x0")]
            private static readonly HashSet<string> _ignoreAppliesPrefix;

            [Token(Token = "0x17002A87")]
            public string BuffName
            {
                [Token(Token = "0x6011541")]
                [Address(RVA = "0x10325C0", Offset = "0x1030FC0", VA = "0x1810325C0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011541 token=0x6011541 RVA=0x10325C0"); }
            }

            [Token(Token = "0x17002A88")]
            public bool IsBuff
            {
                [Token(Token = "0x6011543")]
                [Address(RVA = "0x1032950", Offset = "0x1031350", VA = "0x181032950")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011543 token=0x6011543 RVA=0x1032950"); }
            }

            [Token(Token = "0x6011542")]
            [Address(RVA = "0x1032630", Offset = "0x1031030", VA = "0x181032630", Slot = "4")]
            public object Clone()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011542 token=0x6011542 RVA=0x1032630");
            }

            [Token(Token = "0x6011544")]
            [Address(RVA = "0x1032960", Offset = "0x1031360", VA = "0x181032960")]
            public string GetFullStringValue(string displayName)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011544 token=0x6011544 RVA=0x1032960");
            }

            [Token(Token = "0x6011545")]
            [Address(RVA = "0x1032FC0", Offset = "0x10319C0", VA = "0x181032FC0")]
            public string GetStringValue()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011545 token=0x6011545 RVA=0x1032FC0");
            }

            [Token(Token = "0x6011546")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public StimulatorBuffSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011546 token=0x6011546 RVA=0x6C2000");
            }

            [Token(Token = "0x6011547")]
            [Address(RVA = "0x1033470", Offset = "0x1031E70", VA = "0x181033470")]
            static StimulatorBuffSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011547 token=0x6011547 RVA=0x1033470");
            }
        }

        [Token(Token = "0x400F20C")]
        [FieldOffset(Offset = "0x10")]
        public float BuffLoopTime;

        [Token(Token = "0x400F20D")]
        [FieldOffset(Offset = "0x18")]
        public Dictionary<string, StimulatorBuffSettings[]> Buffs;

        [Token(Token = "0x601153F")]
        [Address(RVA = "0x1032440", Offset = "0x1030E40", VA = "0x181032440")]
        public StimulatorBuffSettings GetPersonalBuffSettings(string buffName, int index, SkillManager skills, float strength = 1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601153F token=0x601153F RVA=0x1032440");
        }

        [Token(Token = "0x6011540")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StimulatorSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011540 token=0x6011540 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C7B")]
    public class TremorSettings
    {
        [Token(Token = "0x400F21A")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultDelay;

        [Token(Token = "0x400F21B")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x6011548")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TremorSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011548 token=0x6011548 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C7C")]
    public class BodyTemperatureSettings
    {
        [Token(Token = "0x400F21C")]
        [FieldOffset(Offset = "0x10")]
        public float DefaultBuildUpTime;

        [Token(Token = "0x400F21D")]
        [FieldOffset(Offset = "0x14")]
        public float DefaultResidueTime;

        [Token(Token = "0x400F21E")]
        [FieldOffset(Offset = "0x18")]
        public float LoopTime;

        [Token(Token = "0x6011549")]
        [Address(RVA = "0x10336A0", Offset = "0x10320A0", VA = "0x1810336A0")]
        public BodyTemperatureSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011549 token=0x6011549 RVA=0x10336A0");
        }
    }

    [Token(Token = "0x2002C7D")]
    public sealed class HealthBoostSettings
    {
        [Token(Token = "0x400F21F")]
        [FieldOffset(Offset = "0x10")]
        public float LoopTime;

        [Token(Token = "0x601154A")]
        [Address(RVA = "0x10336C0", Offset = "0x10320C0", VA = "0x1810336C0")]
        public HealthBoostSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601154A token=0x601154A RVA=0x10336C0");
        }
    }

    [Token(Token = "0x2002C7E")]
    public sealed class ProbabilitySetting
    {
        [Token(Token = "0x400F220")]
        [FieldOffset(Offset = "0x10")]
        public EProbabilityFunctionType FunctionType;

        [Token(Token = "0x400F221")]
        [FieldOffset(Offset = "0x14")]
        public float K;

        [Token(Token = "0x400F222")]
        [FieldOffset(Offset = "0x18")]
        public float B;

        [Token(Token = "0x400F223")]
        [FieldOffset(Offset = "0x1C")]
        public float Threshold;

        [Token(Token = "0x601154B")]
        [Address(RVA = "0x10336D0", Offset = "0x10320D0", VA = "0x1810336D0")]
        public bool Try(float x, float cap, float bias = 0f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601154B token=0x601154B RVA=0x10336D0");
        }

        [Token(Token = "0x601154C")]
        [Address(RVA = "0x10337B0", Offset = "0x10321B0", VA = "0x1810337B0")]
        public float GetX(float x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601154C token=0x601154C RVA=0x10337B0");
        }

        [Token(Token = "0x601154D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ProbabilitySetting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601154D token=0x601154D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C7F")]
    public sealed class MusclePainSettings
    {
        [Token(Token = "0x400F224")]
        [FieldOffset(Offset = "0x10")]
        public float GymEffectivity;

        [Token(Token = "0x400F225")]
        [FieldOffset(Offset = "0x14")]
        public float TraumaChance;

        [Token(Token = "0x601154E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MusclePainSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601154E token=0x601154E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C80")]
    public class HearingFadeSettings
    {
        [Token(Token = "0x400F226")]
        [FieldOffset(Offset = "0x10")]
        public float Intensity;

        [Token(Token = "0x400F227")]
        [FieldOffset(Offset = "0x14")]
        public float FadeInTime;

        [Token(Token = "0x400F228")]
        [FieldOffset(Offset = "0x18")]
        public float FadeOutTime;

        [Token(Token = "0x400F229")]
        [FieldOffset(Offset = "0x1C")]
        public EAudioFadeType FadeInType;

        [Token(Token = "0x400F22A")]
        [FieldOffset(Offset = "0x20")]
        public EAudioFadeType FadeOutType;

        [Token(Token = "0x601154F")]
        [Address(RVA = "0x10337F0", Offset = "0x10321F0", VA = "0x1810337F0")]
        public HearingFadeSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601154F token=0x601154F RVA=0x10337F0");
        }
    }

    [Token(Token = "0x2002C81")]
    public sealed class ZombieInfectionHearingSettings : HearingFadeSettings
    {
        [Token(Token = "0x400F22B")]
        [FieldOffset(Offset = "0x28")]
        public float ApplyTimeMultiplier;

        [Token(Token = "0x6011550")]
        [Address(RVA = "0x1033820", Offset = "0x1032220", VA = "0x181033820")]
        public ZombieInfectionHearingSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011550 token=0x6011550 RVA=0x1033820");
        }
    }

    [Serializable]
    [Token(Token = "0x2002C82")]
    public sealed class ZombieInfectionSettings
    {
        [Token(Token = "0x400F22C")]
        [FieldOffset(Offset = "0x10")]
        public float Dehydration;

        [Token(Token = "0x400F22D")]
        [FieldOffset(Offset = "0x14")]
        public float СumulativeTime;

        [Token(Token = "0x400F22E")]
        [FieldOffset(Offset = "0x18")]
        public ZombieInfectionHearingSettings Hearing;

        [Token(Token = "0x6011551")]
        [Address(RVA = "0x1033850", Offset = "0x1032250", VA = "0x181033850")]
        public ZombieInfectionSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011551 token=0x6011551 RVA=0x1033850");
        }
    }

    [Token(Token = "0x2002C83")]
    public class TearGasSettings
    {
        [Token(Token = "0x2002C84")]
        public sealed class TearGasBlockingItem
        {
            [Token(Token = "0x400F238")]
            [FieldOffset(Offset = "0x10")]
            public string ItemId;

            [Token(Token = "0x6011553")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public TearGasBlockingItem()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011553 token=0x6011553 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x400F22F")]
        [FieldOffset(Offset = "0x10")]
        public HearingFadeSettings Hearing;

        [Token(Token = "0x400F230")]
        [FieldOffset(Offset = "0x18")]
        public float WorkTime;

        [Token(Token = "0x400F231")]
        [FieldOffset(Offset = "0x1C")]
        public float ErgonomicsPenalty;

        [Token(Token = "0x400F232")]
        [FieldOffset(Offset = "0x20")]
        public float StaminaRateDebuff;

        [Token(Token = "0x400F233")]
        [FieldOffset(Offset = "0x24")]
        public float ChestDamagePerTick;

        [Token(Token = "0x400F234")]
        [FieldOffset(Offset = "0x28")]
        public float TickTime;

        [Token(Token = "0x400F235")]
        [FieldOffset(Offset = "0x2C")]
        public float CoughCooldown;

        [Token(Token = "0x400F236")]
        [FieldOffset(Offset = "0x30")]
        public bool CancelHealingAndInteractions;

        [Token(Token = "0x400F237")]
        [FieldOffset(Offset = "0x38")]
        public TearGasBlockingItem[] BlockingItems;

        [Token(Token = "0x6011552")]
        [Address(RVA = "0x1033910", Offset = "0x1032310", VA = "0x181033910")]
        public TearGasSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011552 token=0x6011552 RVA=0x1033910");
        }
    }

    [Token(Token = "0x400F19B")]
    [FieldOffset(Offset = "0x10")]
    public ExistenceSettings Existence;

    [Token(Token = "0x400F19C")]
    [FieldOffset(Offset = "0x18")]
    public DehydrationSettings Dehydration;

    [Token(Token = "0x400F19D")]
    [FieldOffset(Offset = "0x20")]
    public BleedingSettings LightBleeding;

    [Token(Token = "0x400F19E")]
    [FieldOffset(Offset = "0x28")]
    public BleedingSettings HeavyBleeding;

    [Token(Token = "0x400F19F")]
    [FieldOffset(Offset = "0x30")]
    public FractureSettings Fracture;

    [Token(Token = "0x400F1A0")]
    [FieldOffset(Offset = "0x38")]
    public ContusionSettings Contusion;

    [Token(Token = "0x400F1A1")]
    [FieldOffset(Offset = "0x40")]
    public DisorientationSettings Disorientation;

    [Token(Token = "0x400F1A2")]
    [FieldOffset(Offset = "0x48")]
    public ExhaustionSettings Exhaustion;

    [Token(Token = "0x400F1A3")]
    [FieldOffset(Offset = "0x50")]
    public LowEdgeHealthSettings LowEdgeHealth;

    [Token(Token = "0x400F1A4")]
    [FieldOffset(Offset = "0x58")]
    public RadExposureSettings RadExposure;

    [Token(Token = "0x400F1A5")]
    [FieldOffset(Offset = "0x60")]
    public StunSettings Stun;

    [Token(Token = "0x400F1A6")]
    [FieldOffset(Offset = "0x68")]
    public IntoxicationSettings Intoxication;

    [Token(Token = "0x400F1A7")]
    [FieldOffset(Offset = "0x70")]
    public LethalIntoxicationSettings LethalIntoxication;

    [Token(Token = "0x400F1A8")]
    [FieldOffset(Offset = "0x78")]
    public RegenerationSettings Regeneration;

    [Token(Token = "0x400F1A9")]
    [FieldOffset(Offset = "0x80")]
    public WoundSettings Wound;

    [Token(Token = "0x400F1AA")]
    [FieldOffset(Offset = "0x88")]
    public BerserkSettings Berserk;

    [Token(Token = "0x400F1AB")]
    [FieldOffset(Offset = "0x90")]
    public MedEffectSettings MedEffect;

    [Token(Token = "0x400F1AC")]
    [FieldOffset(Offset = "0x98")]
    public FlashSettings Flash;

    [Token(Token = "0x400F1AD")]
    [FieldOffset(Offset = "0xA0")]
    public PainSettings Pain;

    [Token(Token = "0x400F1AE")]
    [FieldOffset(Offset = "0xA8")]
    public PainKillerSettings PainKiller;

    [Token(Token = "0x400F1AF")]
    [FieldOffset(Offset = "0xB0")]
    public SandingScreenSettings SandingScreen;

    [Token(Token = "0x400F1B0")]
    [FieldOffset(Offset = "0xB8")]
    public StimulatorSettings Stimulator;

    [Token(Token = "0x400F1B1")]
    [FieldOffset(Offset = "0xC0")]
    public TremorSettings Tremor;

    [Token(Token = "0x400F1B2")]
    [FieldOffset(Offset = "0xC8")]
    public ChronicStaminaFatigueSettings ChronicStaminaFatigue;

    [Token(Token = "0x400F1B3")]
    [FieldOffset(Offset = "0xD0")]
    public BodyTemperatureSettings BodyTemperature;

    [Token(Token = "0x400F1B4")]
    [FieldOffset(Offset = "0xD8")]
    public HealthBoostSettings HealthBoost;

    [Token(Token = "0x400F1B5")]
    [FieldOffset(Offset = "0xE0")]
    public MusclePainSettings MildMusclePain;

    [Token(Token = "0x400F1B6")]
    [FieldOffset(Offset = "0xE8")]
    public MusclePainSettings SevereMusclePain;

    [Token(Token = "0x400F1B7")]
    [FieldOffset(Offset = "0xF0")]
    public ZombieInfectionSettings ZombieInfection;

    [Token(Token = "0x400F1B8")]
    [FieldOffset(Offset = "0xF8")]
    public TearGasSettings TearGasWeak;

    [Token(Token = "0x400F1B9")]
    [FieldOffset(Offset = "0x100")]
    public TearGasSettings TearGasStrong;

    [Token(Token = "0x6011525")]
    [Address(RVA = "0x1032100", Offset = "0x1030B00", VA = "0x181032100")]
    public EffectsSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011525 token=0x6011525 RVA=0x1032100");
    }
}
