// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using CommonAssets.Scripts.Audio;
using CommonAssets.Scripts.Cutscenes;
using EFT.GameTriggers;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.Passcodes;
using EFT.Quests;
using EFT.SeasonalPerks;
using EFT.SeasonBP;
using EFT.SynchronizableObjects;
using EFT.Utilities;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace EFT;

[Token(Token = "0x200177B")]
public sealed class GlobalConfiguration
{
    [Serializable]
    [Token(Token = "0x200177C")]
    public class SeasonEvents
    {
        [Serializable]
        [Token(Token = "0x200177D")]
        public class InfectionHalloween
        {
            [Token(Token = "0x4008CCD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public bool DisplayUIEnabled;

            [Token(Token = "0x4008CCE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x11")]
            public bool Enabled;

            [Token(Token = "0x4008CCF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public float ZombieBleedMul;

            [Token(Token = "0x4008CD0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public string[] Locations;

            [Token(Token = "0x4008CD1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            [JsonIgnore]
            public int RedThreatValue;

            [Token(Token = "0x4008CD2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            [CompilerGenerated]
            private IReadOnlyDictionary<string, int> LocationInfection__BackingField;

            [Token(Token = "0x17001736")]
            [JsonIgnore]
            public IReadOnlyDictionary<string, int> LocationInfection
            {
                [Token(Token = "0x600989C")]
                [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x0600989C nativeRVA=0x7246A0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.LocationInfection__BackingField;
                }
                [Token(Token = "0x600989D")]
                [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
                [CompilerGenerated]
                private set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600989D token=0x600989D RVA=0x7246B0");
                }
            }

            [Token(Token = "0x17001737")]
            [JsonIgnore]
            public bool IsInfectionUiActive
            {
                [Token(Token = "0x600989E")]
                [Address(RVA = "0x25287F0", Offset = "0x25271F0", VA = "0x1825287F0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600989E token=0x600989E RVA=0x25287F0"); }
            }

            [Token(Token = "0x600989F")]
            [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
            public void Init(Dictionary<string, int> locationInfection)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600989F token=0x600989F RVA=0x7246B0");
            }

            [Token(Token = "0x60098A0")]
            [Address(RVA = "0x2528850", Offset = "0x2527250", VA = "0x182528850")]
            public InfectionHalloween()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A0 token=0x60098A0 RVA=0x2528850");
            }
        }

        [Token(Token = "0x4008CCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("InfectionHalloween")]
        public InfectionHalloween InfectionHalloweenConfig;

        [Token(Token = "0x600989B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SeasonEvents()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600989B token=0x600989B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200177E")]
    public sealed class HideoutManagement
    {
        [Token(Token = "0x200177F")]
        public sealed class PointsRate
        {
            [Token(Token = "0x4008CD9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float ResourceSpent;

            [Token(Token = "0x4008CDA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public float PointsGained;

            [Token(Token = "0x17001738")]
            public float PointsPerResource
            {
                [Token(Token = "0x60098A2")]
                [Address(RVA = "0x2528950", Offset = "0x2527350", VA = "0x182528950")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A2 token=0x60098A2 RVA=0x2528950"); }
            }

            [Token(Token = "0x60098A3")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public PointsRate()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A3 token=0x60098A3 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001780")]
        public sealed class AdditionalEliteSlots
        {
            [Token(Token = "0x4008CDB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public int Slots;

            [Token(Token = "0x4008CDC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public int Container;

            [Token(Token = "0x60098A4")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public AdditionalEliteSlots()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A4 token=0x60098A4 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4008CD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float SkillPointsPerAreaUpgrade;

        [Token(Token = "0x4008CD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SkillPointsPerCraft;

        [Token(Token = "0x4008CD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public double SkillBoostPercent;

        [Token(Token = "0x4008CD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float ConsumptionReductionPerLevel;

        [Token(Token = "0x4008CD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Dictionary<EAreaType, PointsRate> SkillPointsRate;

        [Token(Token = "0x4008CD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Dictionary<EAreaType, AdditionalEliteSlots> EliteSlots;

        [Token(Token = "0x60098A1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HideoutManagement()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A1 token=0x60098A1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001781")]
    public sealed class Crafting
    {
        [Token(Token = "0x4008CDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float PointsPerCraftingCycle;

        [Token(Token = "0x4008CDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float CraftingCycleHours;

        [Token(Token = "0x4008CDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float PointsPerUniqueCraftCycle;

        [Token(Token = "0x4008CE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float UniqueCraftsPerCycle;

        [Token(Token = "0x4008CE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float CraftTimeReductionPerLevel;

        [Token(Token = "0x4008CE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float ProductionTimeReductionPerLevel;

        [Token(Token = "0x4008CE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float EliteExtraProductions;

        [Token(Token = "0x4008CE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        [JsonProperty("CraftingPointsToInteligence")]
        public float CraftingPointsToIntelligence;

        [Token(Token = "0x17001739")]
        public float PointsPerOriginalCraft
        {
            [Token(Token = "0x60098A5")]
            [Address(RVA = "0x2528960", Offset = "0x2527360", VA = "0x182528960")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A5 token=0x60098A5 RVA=0x2528960"); }
        }

        [Token(Token = "0x1700173A")]
        public float CraftingCycleSeconds
        {
            [Token(Token = "0x60098A6")]
            [Address(RVA = "0x2528970", Offset = "0x2527370", VA = "0x182528970")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A6 token=0x60098A6 RVA=0x2528970"); }
        }

        [Token(Token = "0x1700173B")]
        public float PointsPerSecond
        {
            [Token(Token = "0x60098A7")]
            [Address(RVA = "0x2528990", Offset = "0x2527390", VA = "0x182528990")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A7 token=0x60098A7 RVA=0x2528990"); }
        }

        [Token(Token = "0x60098A8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Crafting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A8 token=0x60098A8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001782")]
    public class Metabolism
    {
        [Token(Token = "0x4008CE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float HydrationRecoveryRate;

        [Token(Token = "0x4008CE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float EnergyRecoveryRate;

        [Token(Token = "0x4008CE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float IncreasePositiveEffectDurationRate;

        [Token(Token = "0x4008CE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float DecreaseNegativeEffectDurationRate;

        [Token(Token = "0x4008CE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float DecreasePoisonDurationRate;

        [Token(Token = "0x60098A9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Metabolism()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098A9 token=0x60098A9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001783")]
    public class Immunity
    {
        [Token(Token = "0x4008CEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float ImmunityMiscEffects;

        [Token(Token = "0x4008CEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float ImmunityPoisonBuff;

        [Token(Token = "0x4008CEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float ImmunityPainKiller;

        [Token(Token = "0x4008CED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float HealthNegativeEffect;

        [Token(Token = "0x4008CEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float StimulatorNegativeBuff;

        [Token(Token = "0x60098AA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Immunity()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098AA token=0x60098AA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001784")]
    public class Endurance
    {
        [Token(Token = "0x4008CEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float MovementAction;

        [Token(Token = "0x4008CF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SprintAction;

        [Token(Token = "0x4008CF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float GainPerFatigueStack;

        [Token(Token = "0x60098AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Endurance()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098AB token=0x60098AB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001785")]
    public class Strength
    {
        [Token(Token = "0x4008CF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float SprintActionMin;

        [Token(Token = "0x4008CF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SprintActionMax;

        [Token(Token = "0x4008CF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float MovementActionMin;

        [Token(Token = "0x4008CF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float MovementActionMax;

        [Token(Token = "0x4008CF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float PushUpMin;

        [Token(Token = "0x4008CF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float PushUpMax;

        [Token(Token = "0x4008CF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float FistfightAction;

        [Token(Token = "0x4008CF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float ThrowAction;

        [Token(Token = "0x60098AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Strength()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098AC token=0x60098AC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001786")]
    public class Vitality
    {
        [Token(Token = "0x4008CFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float DamageTakenAction;

        [Token(Token = "0x4008CFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float HealthNegativeEffect;

        [Token(Token = "0x60098AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Vitality()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098AD token=0x60098AD RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001787")]
    public class HealthSkill
    {
        [Token(Token = "0x4008CFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float SkillProgress;

        [Token(Token = "0x60098AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HealthSkill()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098AE token=0x60098AE RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001788")]
    public class StressResistance
    {
        [Token(Token = "0x4008CFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float HealthNegativeEffect;

        [Token(Token = "0x4008CFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float LowHPDuration;

        [Token(Token = "0x60098AF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StressResistance()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098AF token=0x60098AF RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001789")]
    public class Throwing
    {
        [Token(Token = "0x4008CFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float ThrowAction;

        [Token(Token = "0x4008D00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float AdditiveThrowSpeedPerLevel;

        [Token(Token = "0x4008D01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float MaxThrowSpeed;

        [Token(Token = "0x60098B0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Throwing()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B0 token=0x60098B0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200178A")]
    public class RecoilControl
    {
        [Token(Token = "0x4008D02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float RecoilAction;

        [Token(Token = "0x4008D03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float RecoilBonusPerLevel;

        [Token(Token = "0x60098B1")]
        [Address(RVA = "0x25289B0", Offset = "0x25273B0", VA = "0x1825289B0")]
        public RecoilControl()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B1 token=0x60098B1 RVA=0x25289B0");
        }
    }

    [Token(Token = "0x200178B")]
    public class Revolver
    {
        [Token(Token = "0x4008D04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WeaponReloadAction;

        [Token(Token = "0x4008D05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WeaponShotAction;

        [Token(Token = "0x4008D06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float WeaponFixAction;

        [Token(Token = "0x4008D07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float WeaponChamberAction;

        [Token(Token = "0x60098B2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Revolver()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B2 token=0x60098B2 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200178C")]
    public class Pistol
    {
        [Token(Token = "0x4008D08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WeaponReloadAction;

        [Token(Token = "0x4008D09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WeaponShotAction;

        [Token(Token = "0x4008D0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float WeaponFixAction;

        [Token(Token = "0x4008D0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float WeaponChamberAction;

        [Token(Token = "0x60098B3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Pistol()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B3 token=0x60098B3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200178D")]
    public class Assault
    {
        [Token(Token = "0x4008D0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WeaponReloadAction;

        [Token(Token = "0x4008D0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WeaponShotAction;

        [Token(Token = "0x4008D0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float WeaponFixAction;

        [Token(Token = "0x4008D0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float WeaponChamberAction;

        [Token(Token = "0x60098B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Assault()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B4 token=0x60098B4 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200178E")]
    public class Shotgun
    {
        [Token(Token = "0x4008D10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WeaponReloadAction;

        [Token(Token = "0x4008D11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WeaponShotAction;

        [Token(Token = "0x4008D12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float WeaponFixAction;

        [Token(Token = "0x4008D13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float WeaponChamberAction;

        [Token(Token = "0x60098B5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Shotgun()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B5 token=0x60098B5 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200178F")]
    public class Sniper
    {
        [Token(Token = "0x4008D14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WeaponReloadAction;

        [Token(Token = "0x4008D15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WeaponShotAction;

        [Token(Token = "0x4008D16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float WeaponFixAction;

        [Token(Token = "0x4008D17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float WeaponChamberAction;

        [Token(Token = "0x60098B6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Sniper()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B6 token=0x60098B6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001790")]
    public class DMR
    {
        [Token(Token = "0x4008D18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WeaponReloadAction;

        [Token(Token = "0x4008D19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WeaponShotAction;

        [Token(Token = "0x4008D1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float WeaponFixAction;

        [Token(Token = "0x4008D1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float WeaponChamberAction;

        [Token(Token = "0x60098B7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DMR()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B7 token=0x60098B7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001791")]
    public class CovertMovement
    {
        [Token(Token = "0x4008D1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float MovementAction;

        [Token(Token = "0x60098B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CovertMovement()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B8 token=0x60098B8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001792")]
    public class Search
    {
        [Token(Token = "0x4008D1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float SearchAction;

        [Token(Token = "0x4008D1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float FindAction;

        [Token(Token = "0x60098B9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Search()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098B9 token=0x60098B9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001793")]
    public class MagDrills
    {
        [Token(Token = "0x4008D1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float RaidLoadedAmmoAction;

        [Token(Token = "0x4008D20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float RaidUnloadedAmmoAction;

        [Token(Token = "0x4008D21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float MagazineCheckAction;

        [Token(Token = "0x60098BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MagDrills()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098BA token=0x60098BA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001794")]
    public class Perception
    {
        [Token(Token = "0x4008D22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float OnlineAction;

        [Token(Token = "0x4008D23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float UniqueLoot;

        [Token(Token = "0x60098BB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Perception()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098BB token=0x60098BB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001795")]
    public class Intellect
    {
        [Token(Token = "0x4008D24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float ExamineAction;

        [Token(Token = "0x4008D25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SkillProgress;

        [Token(Token = "0x4008D26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float RepairAction;

        [Token(Token = "0x4008D27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        [JsonProperty("WearAmountReducePerLevel")]
        public float WearAmountReducePerLevel;

        [Token(Token = "0x4008D28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("RepairPointsCostReduction")]
        public float RepairPointsCostReduction;

        [Token(Token = "0x60098BC")]
        [Address(RVA = "0x25289C0", Offset = "0x25273C0", VA = "0x1825289C0")]
        public Intellect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098BC token=0x60098BC RVA=0x25289C0");
        }
    }

    [Token(Token = "0x2001796")]
    public class Attention
    {
        [Token(Token = "0x4008D29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float ExamineWithInstruction;

        [Token(Token = "0x4008D2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float FindActionTrue;

        [Token(Token = "0x4008D2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float FindActionFalse;

        [Token(Token = "0x60098BD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Attention()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098BD token=0x60098BD RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001797")]
    public class Charisma
    {
        [Token(Token = "0x2001798")]
        public class CharismaBonusSettings
        {
            [Token(Token = "0x4008D30")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public LevelBonusSettings LevelBonusSettings;

            [Token(Token = "0x4008D31")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public EliteBonusSettings EliteBonusSettings;

            [Token(Token = "0x60098BF")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public CharismaBonusSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098BF token=0x60098BF RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001799")]
        public class LevelBonusSettings
        {
            [Token(Token = "0x4008D32")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float RepeatableQuestChangeDiscount;

            [Token(Token = "0x4008D33")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public float HealthRestoreDiscount;

            [Token(Token = "0x4008D34")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public float HealthRestoreTraderDiscount;

            [Token(Token = "0x4008D35")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            public float InsuranceDiscount;

            [Token(Token = "0x4008D36")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public float InsuranceTraderDiscount;

            [Token(Token = "0x4008D37")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
            public float PaidExitDiscount;

            [Token(Token = "0x60098C0")]
            [Address(RVA = "0x25289F0", Offset = "0x25273F0", VA = "0x1825289F0")]
            public LevelBonusSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C0 token=0x60098C0 RVA=0x25289F0");
            }
        }

        [Token(Token = "0x200179A")]
        public class EliteBonusSettings
        {
            [Token(Token = "0x4008D38")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float ScavCaseDiscount;

            [Token(Token = "0x4008D39")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public float FenceStandingLossDiscount;

            [Token(Token = "0x4008D3A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public int RepeatableQuestExtraCount;

            [Token(Token = "0x60098C1")]
            [Address(RVA = "0x2528A20", Offset = "0x2527420", VA = "0x182528A20")]
            public EliteBonusSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C1 token=0x60098C1 RVA=0x2528A20");
            }
        }

        [Token(Token = "0x4008D2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float SkillProgressInt;

        [Token(Token = "0x4008D2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SkillProgressAtn;

        [Token(Token = "0x4008D2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float SkillProgressPer;

        [Token(Token = "0x4008D2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CharismaBonusSettings BonusSettings;

        [Token(Token = "0x60098BE")]
        [Address(RVA = "0x25289D0", Offset = "0x25273D0", VA = "0x1825289D0")]
        public Charisma()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098BE token=0x60098BE RVA=0x25289D0");
        }
    }

    [Token(Token = "0x200179B")]
    public class Memory
    {
        [Token(Token = "0x4008D3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float AnySkillUp;

        [Token(Token = "0x4008D3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SkillProgress;

        [Token(Token = "0x60098C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Memory()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C2 token=0x60098C2 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200179C")]
    public class Surgery
    {
        [Token(Token = "0x4008D3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float SurgeryAction;

        [Token(Token = "0x4008D3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SkillProgress;

        [Token(Token = "0x60098C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Surgery()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C3 token=0x60098C3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200179D")]
    public class AimDrills
    {
        [Token(Token = "0x4008D3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WeaponShotAction;

        [Token(Token = "0x60098C4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AimDrills()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C4 token=0x60098C4 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200179E")]
    public class BuffSettings
    {
        [Token(Token = "0x4008D40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float CommonBuffMinChanceValue;

        [Token(Token = "0x4008D41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float CommonBuffChanceLevelBonus;

        [Token(Token = "0x4008D42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float RareBuffChanceCoff;

        [Token(Token = "0x4008D43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float ReceivedDurabilityMaxPercent;

        [Token(Token = "0x60098C5")]
        [Address(RVA = "0x2528A40", Offset = "0x2527440", VA = "0x182528A40")]
        public BuffSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C5 token=0x60098C5 RVA=0x2528A40");
        }
    }

    [Token(Token = "0x200179F")]
    public class WeaponTreatment
    {
        [Token(Token = "0x4008D44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float SkillPointsPerRepair;

        [Token(Token = "0x4008D45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [JsonProperty("WearAmountRepairGunsReducePerLevel")]
        public float WearAmountRepairGunsReducePerLevel;

        [Token(Token = "0x4008D46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("DurLossReducePerLevel")]
        public float DurabilityLossReducePerLevel;

        [Token(Token = "0x4008D47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BuffSettings BuffSettings;

        [Token(Token = "0x60098C6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WeaponTreatment()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C6 token=0x60098C6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017A0")]
    public class TroubleShooting
    {
        [Token(Token = "0x4008D48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float MalfRepairSpeedBonusPerLevel;

        [Token(Token = "0x4008D49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SkillPointsPerMalfFix;

        [Token(Token = "0x4008D4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float EliteDurabilityChanceReduceMult;

        [Token(Token = "0x4008D4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float EliteAmmoChanceReduceMult;

        [Token(Token = "0x4008D4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float EliteMagChanceReduceMult;

        [Token(Token = "0x60098C7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TroubleShooting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C7 token=0x60098C7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017A1")]
    public class LightVests
    {
        [Token(Token = "0x4008D4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WearAmountRepairLVestsReducePerLevel;

        [Token(Token = "0x4008D4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WearChanceRepairLVestsReduceEliteLevel;

        [Token(Token = "0x4008D4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float MoveSpeedPenaltyReductionLVestsReducePerLevel;

        [Token(Token = "0x4008D50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float MeleeDamageLVestsReducePerLevel;

        [Token(Token = "0x4008D51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BuffSettings BuffSettings;

        [Token(Token = "0x60098C8")]
        [Address(RVA = "0x2528A50", Offset = "0x2527450", VA = "0x182528A50")]
        public LightVests()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C8 token=0x60098C8 RVA=0x2528A50");
        }
    }

    [Token(Token = "0x20017A2")]
    public class HeavyVests
    {
        [Token(Token = "0x4008D52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float WearAmountRepairHVestsReducePerLevel;

        [Token(Token = "0x4008D53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WearChanceRepairHVestsReduceEliteLevel;

        [Token(Token = "0x4008D54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float MoveSpeedPenaltyReductionHVestsReducePerLevel;

        [Token(Token = "0x4008D55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float BluntThroughputDamageHVestsReducePerLevel;

        [Token(Token = "0x4008D56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float RicochetChanceHVestsEliteLevel;

        [Token(Token = "0x4008D57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float RicochetChanceHVestsMaxDurabilityThreshold;

        [Token(Token = "0x4008D58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float RicochetChanceHVestsCurrentDurabilityThreshold;

        [Token(Token = "0x4008D59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BuffSettings BuffSettings;

        [Token(Token = "0x60098C9")]
        [Address(RVA = "0x2528A70", Offset = "0x2527470", VA = "0x182528A70")]
        public HeavyVests()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098C9 token=0x60098C9 RVA=0x2528A70");
        }
    }

    [Token(Token = "0x20017A3")]
    public class GlobalSkillsSettings
    {
        [Token(Token = "0x4008D5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float SkillProgressRate;

        [Token(Token = "0x4008D5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WeaponSkillProgressRate;

        [Token(Token = "0x4008D5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float WeaponSkillRecoilBonusPerLevel;

        [Token(Token = "0x4008D5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float MountingErgonomicsBonusPerLevel;

        [Token(Token = "0x4008D5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float BipodErgonomicsBonusPerLevel;

        [Token(Token = "0x4008D5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutManagement HideoutManagement;

        [Token(Token = "0x4008D60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Crafting Crafting;

        [Token(Token = "0x4008D61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Metabolism Metabolism;

        [Token(Token = "0x4008D62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Immunity Immunity;

        [Token(Token = "0x4008D63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Endurance Endurance;

        [Token(Token = "0x4008D64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Strength Strength;

        [Token(Token = "0x4008D65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Vitality Vitality;

        [Token(Token = "0x4008D66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public HealthSkill Health;

        [Token(Token = "0x4008D67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public StressResistance StressResistance;

        [Token(Token = "0x4008D68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public Throwing Throwing;

        [Token(Token = "0x4008D69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public RecoilControl RecoilControl;

        [Token(Token = "0x4008D6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public Pistol Pistol;

        [Token(Token = "0x4008D6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public Assault Assault;

        [Token(Token = "0x4008D6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public Shotgun Shotgun;

        [Token(Token = "0x4008D6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public Sniper Sniper;

        [Token(Token = "0x4008D6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public DMR DMR;

        [Token(Token = "0x4008D6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public CovertMovement CovertMovement;

        [Token(Token = "0x4008D70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public Search Search;

        [Token(Token = "0x4008D71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public MagDrills MagDrills;

        [Token(Token = "0x4008D72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public Perception Perception;

        [Token(Token = "0x4008D73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public Intellect Intellect;

        [Token(Token = "0x4008D74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        public Attention Attention;

        [Token(Token = "0x4008D75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        public Charisma Charisma;

        [Token(Token = "0x4008D76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        public Memory Memory;

        [Token(Token = "0x4008D77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        public Surgery Surgery;

        [Token(Token = "0x4008D78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        public AimDrills AimDrills;

        [Token(Token = "0x4008D79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
        public WeaponTreatment WeaponTreatment;

        [Token(Token = "0x4008D7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
        public TroubleShooting TroubleShooting;

        [Token(Token = "0x4008D7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
        public Revolver Revolver;

        [Token(Token = "0x4008D7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
        public LightVests LightVests;

        [Token(Token = "0x4008D7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
        public HeavyVests HeavyVests;

        [Token(Token = "0x60098CA")]
        [Address(RVA = "0x2528AB0", Offset = "0x25274B0", VA = "0x182528AB0")]
        public GlobalSkillsSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098CA token=0x60098CA RVA=0x2528AB0");
        }
    }

    [Serializable]
    [Token(Token = "0x20017A4")]
    public class Tutorial
    {
        [Token(Token = "0x4008D7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("BrokenWeaponId")]
        public string BrokenWeaponId;

        [Token(Token = "0x4008D7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("TutorialWeather")]
        public WeatherFinalConfig WeatherConfig;

        [Token(Token = "0x60098CB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Tutorial()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098CB token=0x60098CB RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20017A5")]
    public class Customization
    {
        [Token(Token = "0x4008D80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string[] ProfileVersionsBothFactionsSuitsInterface;

        [Token(Token = "0x60098CC")]
        [Address(RVA = "0x2528AD0", Offset = "0x25274D0", VA = "0x182528AD0")]
        public bool IsAllSidesCustomizationAllowed(string profileVersion)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098CC token=0x60098CC RVA=0x2528AD0");
        }

        [Token(Token = "0x60098CD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Customization()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098CD token=0x60098CD RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20017A6")]
    public class ServiceData
    {
        [Serializable]
        [Token(Token = "0x20017A7")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4008D87")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4008D88")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<KeyValuePair<string, int>, SubService> _003C_003E9__0_0;

            [Token(Token = "0x60098DC")]
            [Address(RVA = "0x2529140", Offset = "0x2527B40", VA = "0x182529140")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098DC token=0x60098DC RVA=0x2529140");
            }

            [Token(Token = "0x60098DD")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098DD token=0x60098DD RVA=0x6C2000");
            }

            [Token(Token = "0x60098DE")]
            [Address(RVA = "0x25291E0", Offset = "0x2527BE0", VA = "0x1825291E0")]
            internal SubService _003C_002Ector_003Eb__0_0(KeyValuePair<string, int> subServiceData)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098DE token=0x60098DE RVA=0x25291E0");
            }
        }

        [Token(Token = "0x4008D81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private MongoID TraderId__BackingField;

        [Token(Token = "0x4008D82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private ETraderServiceType ServiceType__BackingField;

        [Token(Token = "0x4008D83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private SubService[] SubServices__BackingField;

        [Token(Token = "0x4008D84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private ServiceRequirements TraderServiceRequirements__BackingField;

        [Token(Token = "0x4008D85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private GlobalsDictionary<int> ServiceItemCost__BackingField;

        [Token(Token = "0x4008D86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private MongoID[] UniqueItems__BackingField;

        [Token(Token = "0x1700173C")]
        [JsonProperty("TraderId")]
        public MongoID TraderId
        {
            [Token(Token = "0x60098D0")]
            [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098D0 token=0x60098D0 RVA=0x7FA000"); }
            [Token(Token = "0x60098D1")]
            [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098D1 token=0x60098D1 RVA=0x7FA020"); }
        }

        [Token(Token = "0x1700173D")]
        [JsonProperty("TraderServiceType")]
        public ETraderServiceType ServiceType
        {
            [Token(Token = "0x60098D2")]
            [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098D2 nativeRVA=0x75EB90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ServiceType__BackingField;
            }
            [Token(Token = "0x60098D3")]
            [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060098D3 nativeRVA=0x75EBA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ServiceType__BackingField = value;
            }
        }

        [Token(Token = "0x1700173E")]
        [JsonProperty("SubServices")]
        public SubService[] SubServices
        {
            [Token(Token = "0x60098D4")]
            [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098D4 nativeRVA=0x78C440.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SubServices__BackingField;
            }
            [Token(Token = "0x60098D5")]
            [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098D5 token=0x60098D5 RVA=0x7D5EE0"); }
        }

        [Token(Token = "0x1700173F")]
        [JsonProperty("Requirements")]
        public ServiceRequirements TraderServiceRequirements
        {
            [Token(Token = "0x60098D6")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098D6 nativeRVA=0x72C150.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.TraderServiceRequirements__BackingField;
            }
            [Token(Token = "0x60098D7")]
            [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098D7 token=0x60098D7 RVA=0x72C160"); }
        }

        [Token(Token = "0x17001740")]
        [JsonProperty("ServiceItemCost")]
        public GlobalsDictionary<int> ServiceItemCost
        {
            [Token(Token = "0x60098D8")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098D8 nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ServiceItemCost__BackingField;
            }
            [Token(Token = "0x60098D9")]
            [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098D9 token=0x60098D9 RVA=0x7397B0"); }
        }

        [Token(Token = "0x17001741")]
        [JsonProperty("UniqueItems")]
        public MongoID[] UniqueItems
        {
            [Token(Token = "0x60098DA")]
            [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098DA nativeRVA=0x718780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.UniqueItems__BackingField;
            }
            [Token(Token = "0x60098DB")]
            [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098DB token=0x60098DB RVA=0x718790"); }
        }

        [Token(Token = "0x60098CE")]
        [Address(RVA = "0x2528BB0", Offset = "0x25275B0", VA = "0x182528BB0")]
        public ServiceData(TraderServiceAvailabilityData serviceData, [Optional] ServiceRequirements requirements)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098CE token=0x60098CE RVA=0x2528BB0");
        }

        [Token(Token = "0x60098CF")]
        [Address(RVA = "0x2529080", Offset = "0x2527A80", VA = "0x182529080")]
        [JsonConstructor]
        private ServiceData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098CF token=0x60098CF RVA=0x2529080");
        }
    }

    [Serializable]
    [Token(Token = "0x20017A8")]
    public sealed class FenceGlobalSettings
    {
        [Token(Token = "0x4008D89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("FenceId")]
        public MongoID FenceId;

        [Token(Token = "0x4008D8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("Levels")]
        public readonly SortedDictionary<double, FenceLoyaltyLevel> LoyaltyLevels;

        [Token(Token = "0x4008D8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("PmcBotKillStandingMultiplier")]
        public float PmcBotKillStandingMultiplier;

        [Token(Token = "0x60098DF")]
        [Address(RVA = "0x25292B0", Offset = "0x2527CB0", VA = "0x1825292B0")]
        [OnDeserialized]
        private void OnDeserializedMethod(StreamingContext context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098DF token=0x60098DF RVA=0x25292B0");
        }

        [Token(Token = "0x60098E0")]
        [Address(RVA = "0x25295F0", Offset = "0x2527FF0", VA = "0x1825295F0")]
        public FenceLoyaltyLevel GetSettings(double standing)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098E0 token=0x60098E0 RVA=0x25295F0");
        }

        [Token(Token = "0x60098E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FenceGlobalSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098E1 token=0x60098E1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017A9")]
    public interface ITraderInfo
    {
        [Token(Token = "0x17001742")]
        int ProfileLevel
        {
            [Token(Token = "0x60098E2")]
            get;
        }

        [Token(Token = "0x17001743")]
        long SalesSum
        {
            [Token(Token = "0x60098E3")]
            get;
        }

        [Token(Token = "0x17001744")]
        double Standing
        {
            [Token(Token = "0x60098E4")]
            get;
        }
    }

    [Serializable]
    [Token(Token = "0x20017AA")]
    public struct TraderLoyaltyLevel
    {
        [Token(Token = "0x4008D8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [JsonProperty("minLevel")]
        public readonly int MinProfileLevel;

        [Token(Token = "0x4008D8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [JsonProperty("minSalesSum")]
        public readonly long MinSalesSum;

        [Token(Token = "0x4008D8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("minStanding")]
        public readonly double MinStanding;

        [Token(Token = "0x4008D8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("buy_price_coef")]
        public readonly double SellToTraderPriceCoef;

        [Token(Token = "0x4008D90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("repair_price_coef")]
        public readonly double RepairPriceCoef;

        [Token(Token = "0x4008D91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("insurance_price_coef")]
        public readonly double InsurancePriceCoef;

        [Token(Token = "0x4008D92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("exchange_price_coef")]
        public readonly double ExchangePriceCoef;

        [Token(Token = "0x4008D93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [JsonProperty("heal_price_coef")]
        public readonly float HealPriceCoef;

        [Token(Token = "0x60098E5")]
        [Address(RVA = "0x2529920", Offset = "0x2528320", VA = "0x182529920")]
        public bool MeetsRequirements(ITraderInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098E5 token=0x60098E5 RVA=0x2529920");
        }
    }

    [Serializable]
    [Token(Token = "0x20017AB")]
    public class TraderSettings
    {
        [Serializable]
        [Token(Token = "0x20017AC")]
        public class HandbookEntities
        {
            [Token(Token = "0x4008DB1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public readonly IEnumerable<MongoID> Items;

            [Token(Token = "0x4008DB2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public readonly IEnumerable<MongoID> Categories;

            [Token(Token = "0x60098FC")]
            [Address(RVA = "0x252A140", Offset = "0x2528B40", VA = "0x18252A140")]
            public HandbookEntities()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098FC token=0x60098FC RVA=0x252A140");
            }

            [Token(Token = "0x60098FD")]
            [Address(RVA = "0x74AD30", Offset = "0x749730", VA = "0x18074AD30")]
            [JsonConstructor]
            private HandbookEntities([JsonProperty("id_list")] MongoID[] items, [JsonProperty("category")] MongoID[] categories)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098FD token=0x60098FD RVA=0x74AD30");
            }

            [Token(Token = "0x60098FE")]
            [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
            protected HandbookEntities(IReadOnlyCollection<MongoID> entities)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098FE token=0x60098FE RVA=0xC70F40");
            }

            [Token(Token = "0x60098FF")]
            [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
            protected HandbookEntities(IEnumerable<MongoID> items, IEnumerable<MongoID> categories)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098FF token=0x60098FF RVA=0x6FF8D0");
            }

            [Token(Token = "0x6009900")]
            [Address(RVA = "0x252A210", Offset = "0x2528C10", VA = "0x18252A210", Slot = "4")]
            public virtual bool Contains(ItemTemplate itemTemplate)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009900 token=0x6009900 RVA=0x252A210");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20017AD")]
        [CompilerGenerated]
        private struct _003CAvatarGetter_003Ed__60 : IAsyncStateMachine
        {
            [Token(Token = "0x4008DB3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4008DB4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4008DB5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public TraderSettings _003C_003E4__this;

            [Token(Token = "0x4008DB6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken cancellationToken;

            [Token(Token = "0x4008DB7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public Image image;

            [Token(Token = "0x4008DB8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public bool setDefaultColor;

            [Token(Token = "0x4008DB9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter<Sprite> _003C_003Eu__1;

            [Token(Token = "0x6009901")]
            [Address(RVA = "0x252A5B0", Offset = "0x2528FB0", VA = "0x18252A5B0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009901 token=0x6009901 RVA=0x252A5B0");
            }

            [Token(Token = "0x6009902")]
            [Address(RVA = "0x252ABB0", Offset = "0x25295B0", VA = "0x18252ABB0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009902 token=0x6009902 RVA=0x252ABB0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20017AE")]
        [CompilerGenerated]
        private struct _003CGetAvatar_003Ed__58 : IAsyncStateMachine
        {
            [Token(Token = "0x4008DBA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4008DBB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Sprite> _003C_003Et__builder;

            [Token(Token = "0x4008DBC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public TraderSettings _003C_003E4__this;

            [Token(Token = "0x4008DBD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<Texture2D> _003C_003Eu__1;

            [Token(Token = "0x6009903")]
            [Address(RVA = "0x252AC20", Offset = "0x2529620", VA = "0x18252AC20", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009903 token=0x6009903 RVA=0x252AC20");
            }

            [Token(Token = "0x6009904")]
            [Address(RVA = "0x252B0F0", Offset = "0x2529AF0", VA = "0x18252B0F0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009904 token=0x6009904 RVA=0x252B0F0");
            }
        }

        [Token(Token = "0x4008D94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("_id")]
        public string Id;

        [Token(Token = "0x4008D95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("avatar")]
        public string AvatarURL;

        [Token(Token = "0x4008D96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("balance_rub")]
        public long BalanceRUB;

        [Token(Token = "0x4008D97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("balance_dol")]
        public long BalanceUSD;

        [Token(Token = "0x4008D98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("balance_eur")]
        public long BalanceEUR;

        [Token(Token = "0x4008D99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [JsonProperty("discount")]
        public float Discount;

        [Token(Token = "0x4008D9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [JsonProperty("discount_end")]
        public long DiscountEnd;

        [Token(Token = "0x4008D9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [JsonProperty("buyer_up")]
        public bool BuyerUp;

        [Token(Token = "0x4008D9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        [JsonProperty("sell_modifier_for_prohibited_items")]
        public int ProhibitedItemsSellModifier;

        [Token(Token = "0x4008D9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [JsonProperty("currency")]
        public ECurrencyType Currency;

        [Token(Token = "0x4008D9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [JsonProperty("repair")]
        public TraderRepair Repair;

        [Token(Token = "0x4008D9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [JsonProperty("insurance")]
        public TraderInsurance Insurance;

        [Token(Token = "0x4008DA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [JsonProperty("customization_seller")]
        public bool CustomizationSeller;

        [Token(Token = "0x4008DA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x69")]
        [JsonProperty("medic")]
        public bool Medic;

        [Token(Token = "0x4008DA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6A")]
        [JsonProperty("availableInRaid")]
        public bool AvailableInRaid;

        [Token(Token = "0x4008DA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6B")]
        [JsonProperty("unlockedByDefault")]
        public bool UnlockedByDefault;

        [Token(Token = "0x4008DA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        [JsonProperty("nextResupply")]
        public int NextResupply;

        [Token(Token = "0x4008DA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        [JsonProperty("mainDialogue")]
        public MongoID? MainDialog;

        [Token(Token = "0x4008DA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        [CompilerGenerated]
        private HandbookEntities BuysItems__BackingField;

        [Token(Token = "0x4008DA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        [CompilerGenerated]
        private Dictionary<int, HandbookEntities> SellItems__BackingField;

        [Token(Token = "0x4008DA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private HandbookEntities DoesNotBuyItems__BackingField;

        [Token(Token = "0x4008DA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        [JsonProperty("isCanTransferItems")]
        public bool CanTransferItems;

        [Token(Token = "0x4008DAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
        [JsonProperty("isCanTransferItemsFromPve")]
        public bool CanTransferItemsFromPve;

        [Token(Token = "0x4008DAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        [CompilerGenerated]
        private HandbookEntities TransferableItems__BackingField;

        [Token(Token = "0x4008DAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        [CompilerGenerated]
        private HandbookEntities ProhibitedTransferableItems__BackingField;

        [Token(Token = "0x4008DAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        [JsonProperty("loyaltyLevels")]
        public TraderLoyaltyLevel[] LoyaltyLevels;

        [Token(Token = "0x4008DAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        private Sprite _avatar;

        [Token(Token = "0x4008DAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        private Func<Task<Texture2D>> _avatarGetter;

        [Token(Token = "0x4008DB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        private Task<Texture2D> _avatarTask;

        [Token(Token = "0x17001745")]
        [JsonProperty("items_buy")]
        public HandbookEntities BuysItems
        {
            [Token(Token = "0x60098E6")]
            [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098E6 nativeRVA=0x702D30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BuysItems__BackingField;
            }
            [Token(Token = "0x60098E7")]
            [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098E7 token=0x60098E7 RVA=0x722A40");
            }
        }

        [Token(Token = "0x17001746")]
        [JsonProperty("items_sell")]
        public Dictionary<int, HandbookEntities> SellItems
        {
            [Token(Token = "0x60098E8")]
            [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098E8 nativeRVA=0x702D40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SellItems__BackingField;
            }
            [Token(Token = "0x60098E9")]
            [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098E9 token=0x60098E9 RVA=0x722AA0");
            }
        }

        [Token(Token = "0x17001747")]
        [JsonProperty("items_buy_prohibited")]
        public HandbookEntities DoesNotBuyItems
        {
            [Token(Token = "0x60098EA")]
            [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098EA nativeRVA=0x702D50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.DoesNotBuyItems__BackingField;
            }
            [Token(Token = "0x60098EB")]
            [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098EB token=0x60098EB RVA=0x722B00");
            }
        }

        [Token(Token = "0x17001748")]
        [JsonProperty("transferableItems")]
        public HandbookEntities TransferableItems
        {
            [Token(Token = "0x60098EC")]
            [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098EC nativeRVA=0x722BC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.TransferableItems__BackingField;
            }
            [Token(Token = "0x60098ED")]
            [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098ED token=0x60098ED RVA=0x722BD0");
            }
        }

        [Token(Token = "0x17001749")]
        [JsonProperty("prohibitedTransferableItems")]
        public HandbookEntities ProhibitedTransferableItems
        {
            [Token(Token = "0x60098EE")]
            [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060098EE nativeRVA=0x722C30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ProhibitedTransferableItems__BackingField;
            }
            [Token(Token = "0x60098EF")]
            [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098EF token=0x60098EF RVA=0x722C40");
            }
        }

        [Token(Token = "0x1700174A")]
        public string FirstName
        {
            [Token(Token = "0x60098F0")]
            [Address(RVA = "0x25299F0", Offset = "0x25283F0", VA = "0x1825299F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F0 token=0x60098F0 RVA=0x25299F0"); }
        }

        [Token(Token = "0x1700174B")]
        public string FullName
        {
            [Token(Token = "0x60098F1")]
            [Address(RVA = "0x2529A40", Offset = "0x2528440", VA = "0x182529A40")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F1 token=0x60098F1 RVA=0x2529A40"); }
        }

        [Token(Token = "0x1700174C")]
        public string Nickname
        {
            [Token(Token = "0x60098F2")]
            [Address(RVA = "0x2529A90", Offset = "0x2528490", VA = "0x182529A90")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F2 token=0x60098F2 RVA=0x2529A90"); }
        }

        [Token(Token = "0x1700174D")]
        public string Description
        {
            [Token(Token = "0x60098F3")]
            [Address(RVA = "0x2529AE0", Offset = "0x25284E0", VA = "0x182529AE0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F3 token=0x60098F3 RVA=0x2529AE0"); }
        }

        [Token(Token = "0x1700174E")]
        public string Location
        {
            [Token(Token = "0x60098F4")]
            [Address(RVA = "0x2529B30", Offset = "0x2528530", VA = "0x182529B30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F4 token=0x60098F4 RVA=0x2529B30"); }
        }

        [Token(Token = "0x60098F5")]
        [Address(RVA = "0x2529B80", Offset = "0x2528580", VA = "0x182529B80")]
        public int GetLoyaltyLevel(ITraderInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F5 token=0x60098F5 RVA=0x2529B80");
        }

        [Token(Token = "0x60098F6")]
        [Address(RVA = "0x2529C20", Offset = "0x2528620", VA = "0x182529C20")]
        public TraderLoyaltyLevel? GetLoyaltyLevelSettings(int loyaltyLevel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F6 token=0x60098F6 RVA=0x2529C20");
        }

        [Token(Token = "0x60098F7")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        public void InitSession(Func<Task<Texture2D>> avatarGetter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F7 token=0x60098F7 RVA=0x722D80");
        }

        [Token(Token = "0x60098F8")]
        [Address(RVA = "0x2529D50", Offset = "0x2528750", VA = "0x182529D50")]
        [AsyncStateMachine(typeof(_003CGetAvatar_003Ed__58))]
        public Task<Sprite> GetAvatar()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F8 token=0x60098F8 RVA=0x2529D50");
        }

        [Token(Token = "0x60098F9")]
        [Address(RVA = "0x2529ED0", Offset = "0x25288D0", VA = "0x182529ED0")]
        public Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken, bool setDefaultColor = true)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098F9 token=0x60098F9 RVA=0x2529ED0");
        }

        [Token(Token = "0x60098FA")]
        [Address(RVA = "0x2529EE0", Offset = "0x25288E0", VA = "0x182529EE0")]
        [AsyncStateMachine(typeof(_003CAvatarGetter_003Ed__60))]
        private Task<bool> AvatarGetter(Image image, CancellationToken cancellationToken, bool setDefaultColor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098FA token=0x60098FA RVA=0x2529EE0");
        }

        [Token(Token = "0x60098FB")]
        [Address(RVA = "0x2334380", Offset = "0x2332D80", VA = "0x182334380")]
        public TraderSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060098FB token=0x60098FB RVA=0x2334380");
        }
    }

    [Serializable]
    [Token(Token = "0x20017AF")]
    public sealed class TraderRepair
    {
        [Token(Token = "0x4008DBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("quality")]
        public float Quality;

        [Token(Token = "0x4008DBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("excluded_category")]
        public MongoID[] ExcludedCategories;

        [Token(Token = "0x4008DC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("currency")]
        public string Currency;

        [Token(Token = "0x4008DC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("currency_coefficient")]
        public float CurrencyCoefficient;

        [Token(Token = "0x4008DC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        [JsonProperty("availability")]
        public bool Availability;

        [Token(Token = "0x6009905")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TraderRepair()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009905 token=0x6009905 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20017B0")]
    public sealed class TraderInsurance
    {
        [Token(Token = "0x4008DC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("availability")]
        public bool Availability;

        [Token(Token = "0x4008DC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [JsonProperty("min_payment")]
        public int MinPayment;

        [Token(Token = "0x4008DC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("min_return_hour")]
        public int MinReturnHours;

        [Token(Token = "0x4008DC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        [JsonProperty("max_return_hour")]
        public int MaxReturnHours;

        [Token(Token = "0x4008DC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("excluded_category")]
        public string[] ExcludedCategories;

        [Token(Token = "0x6009906")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TraderInsurance()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009906 token=0x6009906 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017B1")]
    public sealed class RepairKitSettings
    {
        [Token(Token = "0x20017B2")]
        public sealed class RepairKitStrategy
        {
            [Token(Token = "0x4008DD0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public MongoID[] Filter;

            [Token(Token = "0x4008DD1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public ERepairBuffType[] BuffTypes;

            [Token(Token = "0x6009908")]
            [Address(RVA = "0x252B190", Offset = "0x2529B90", VA = "0x18252B190")]
            public RepairKitStrategy()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009908 token=0x6009908 RVA=0x252B190");
            }
        }

        [Token(Token = "0x20017B3")]
        public sealed class ItemEnhancementValues
        {
            [Token(Token = "0x4008DD2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float PriceModifier;

            [Token(Token = "0x6009909")]
            [Address(RVA = "0x9252D0", Offset = "0x923CD0", VA = "0x1809252D0")]
            public ItemEnhancementValues()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009909 token=0x6009909 RVA=0x9252D0");
            }
        }

        [Token(Token = "0x4008DC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int armorClassDivisor;

        [Token(Token = "0x4008DC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float durabilityPointCostArmor;

        [Token(Token = "0x4008DCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float durabilityPointCostGuns;

        [Token(Token = "0x4008DCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Dictionary<ERepairStrategyType, RepairKitStrategy> RepairStrategies;

        [Token(Token = "0x4008DCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float currentDurabilityLossToRemoveBuff;

        [Token(Token = "0x4008DCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float maxDurabilityLossToRemoveBuff;

        [Token(Token = "0x4008DCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int minimumLevelToApplyBuff;

        [Token(Token = "0x4008DCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Dictionary<ERepairBuffType, ItemEnhancementValues> ItemEnhancementSettings;

        [Token(Token = "0x6009907")]
        [Address(RVA = "0x252B160", Offset = "0x2529B60", VA = "0x18252B160")]
        public RepairKitSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009907 token=0x6009907 RVA=0x252B160");
        }
    }

    [Token(Token = "0x20017B4")]
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class MainQuestSettings
    {
        [Serializable]
        [Token(Token = "0x20017B5")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4008DD4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4008DD5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<MongoID, string> _003C_003E9__0_0;

            [Token(Token = "0x600990C")]
            [Address(RVA = "0x252B580", Offset = "0x2529F80", VA = "0x18252B580")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600990C token=0x600990C RVA=0x252B580");
            }

            [Token(Token = "0x600990D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600990D token=0x600990D RVA=0x6C2000");
            }

            [Token(Token = "0x600990E")]
            [Address(RVA = "0x252B620", Offset = "0x252A020", VA = "0x18252B620")]
            internal string _003C_002Ector_003Eb__0_0(MongoID chapterId)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600990E token=0x600990E RVA=0x252B620");
            }
        }

        [Token(Token = "0x4008DD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly IEnumerable<string> Chapters;

        [Token(Token = "0x600990A")]
        [Address(RVA = "0x252B2E0", Offset = "0x2529CE0", VA = "0x18252B2E0")]
        [JsonConstructor]
        private MainQuestSettings([JsonProperty("chapters")] GlobalsArray<MongoID> chapters)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600990A token=0x600990A RVA=0x252B2E0");
        }

        [Token(Token = "0x600990B")]
        [Address(RVA = "0x252B4C0", Offset = "0x2529EC0", VA = "0x18252B4C0")]
        public MainQuestSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600990B token=0x600990B RVA=0x252B4C0");
        }
    }

    [Token(Token = "0x20017B6")]
    public sealed class ExperienceSettings
    {
        [Token(Token = "0x20017B7")]
        public sealed class LootAttemptSettings
        {
            [Token(Token = "0x4008DDF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("k_exp")]
            public float Mult;

            [Token(Token = "0x6009911")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public LootAttemptSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009911 token=0x6009911 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20017B8")]
        public sealed class KillSettings
        {
            [Token(Token = "0x20017B9")]
            public sealed class ComboSettings
            {
                [Token(Token = "0x4008DE9")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
                [JsonProperty("percent")]
                public int Percent;

                [Token(Token = "0x6009914")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
                public ComboSettings()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009914 token=0x6009914 RVA=0x6C2000");
                }
            }

            [Token(Token = "0x4008DE0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("victimLevelExp")]
            public int VictimLevelExp;

            [Token(Token = "0x4008DE1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            [JsonProperty("victimBotLevelExp")]
            public int VictimBotLevelExp;

            [Token(Token = "0x4008DE2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [JsonProperty("pmcHeadShotMult")]
            public float PmcHeadShotMult;

            [Token(Token = "0x4008DE3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            [JsonProperty("botHeadShotMult")]
            public float BotHeadShotMult;

            [Token(Token = "0x4008DE4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            [JsonProperty("pmcExpOnDamageAllHealth")]
            public float PmcExpOnDamageAllHealth;

            [Token(Token = "0x4008DE5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
            [JsonProperty("botExpOnDamageAllHealth")]
            public float BotExpOnDamageAllHealth;

            [Token(Token = "0x4008DE6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            [JsonProperty("longShotDistance")]
            public float LongShotDistance;

            [Token(Token = "0x4008DE7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
            [JsonProperty("bloodLossToLitre")]
            public float BloodLossToLitre;

            [Token(Token = "0x4008DE8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            [JsonProperty("combo")]
            public ComboSettings[] Combo;

            [Token(Token = "0x6009912")]
            [Address(RVA = "0x252B6E0", Offset = "0x252A0E0", VA = "0x18252B6E0")]
            public int GetKillingBonusPercent(int killed)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009912 token=0x6009912 RVA=0x252B6E0");
            }

            [Token(Token = "0x6009913")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public KillSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009913 token=0x6009913 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20017BA")]
        public sealed class LevelSettings
        {
            [Token(Token = "0x4008DEA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("exp_table")]
            public GlobalsArray<int> Table;

            [Token(Token = "0x4008DEB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [JsonProperty("mastering1")]
            public int Mastering1;

            [Token(Token = "0x4008DEC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            [JsonProperty("mastering2")]
            public int Mastering2;

            [Token(Token = "0x6009915")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public LevelSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009915 token=0x6009915 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20017BB")]
        public sealed class HealSettings
        {
            [Token(Token = "0x4008DED")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("expForHeal")]
            public float ExpForHeal;

            [Token(Token = "0x4008DEE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            [JsonProperty("expForEnergy")]
            public float ExpForEnergy;

            [Token(Token = "0x4008DEF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [JsonProperty("expForHydration")]
            public float ExpForHydration;

            [Token(Token = "0x6009916")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public HealSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009916 token=0x6009916 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20017BC")]
        public sealed class MatchEndSettings
        {
            [Token(Token = "0x20017BD")]
            public sealed class TransitMult
            {
                [Token(Token = "0x4008DFC")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
                [JsonProperty("mlp")]
                public float mlp;

                [Token(Token = "0x600991D")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
                public TransitMult()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600991D token=0x600991D RVA=0x6C2000");
                }
            }

            [Token(Token = "0x4008DF0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("survived_exp_requirement")]
            public int SurvivedExpRequirement;

            [Token(Token = "0x4008DF1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            [JsonProperty("survived_seconds_requirement")]
            public int SurvivedTimeRequirement;

            [Token(Token = "0x4008DF2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [JsonProperty("survived_exp_reward")]
            public int SurvivedReward;

            [Token(Token = "0x4008DF3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            [JsonProperty("transit_exp_reward")]
            public int TransitReward;

            [Token(Token = "0x4008DF4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            [JsonProperty("mia_exp_reward")]
            public int MiaReward;

            [Token(Token = "0x4008DF5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
            [JsonProperty("runner_exp_reward")]
            public int RunnerReward;

            [Token(Token = "0x4008DF6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            [JsonProperty("leftMult")]
            public float LeftMult;

            [Token(Token = "0x4008DF7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
            [JsonProperty("killedMult")]
            public float KilledMult;

            [Token(Token = "0x4008DF8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            [JsonProperty("miaMult")]
            public float MiaMult;

            [Token(Token = "0x4008DF9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
            [JsonProperty("survivedMult")]
            public float SurvivedMult;

            [Token(Token = "0x4008DFA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            [JsonProperty("runnerMult")]
            public float RunnerMult;

            [Token(Token = "0x4008DFB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            [JsonProperty("transit_mult")]
            public TransitMult[] transit_mult;

            [Token(Token = "0x6009917")]
            [Address(RVA = "0x252B730", Offset = "0x252A130", VA = "0x18252B730")]
            public int GetReward(ExitStatus status)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009917 token=0x6009917 RVA=0x252B730");
            }

            [Token(Token = "0x6009918")]
            [Address(RVA = "0x252B780", Offset = "0x252A180", VA = "0x18252B780")]
            public float GetMultiplier(ExitStatus exitStatus, int transitCount)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009918 token=0x6009918 RVA=0x252B780");
            }

            [Token(Token = "0x6009919")]
            [Address(RVA = "0x252B830", Offset = "0x252A230", VA = "0x18252B830")]
            private float GetMultiplierByTransitCount(int count)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009919 token=0x6009919 RVA=0x252B830");
            }

            [Token(Token = "0x600991A")]
            [Address(RVA = "0x252B880", Offset = "0x252A280", VA = "0x18252B880")]
            public bool IsSurvivedExit(int sessionExp, float pastTime)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600991A token=0x600991A RVA=0x252B880");
            }

            [Token(Token = "0x600991B")]
            [Address(RVA = "0x252B8A0", Offset = "0x252A2A0", VA = "0x18252B8A0")]
            public bool IsRunnerExitPrediction(int sessionExp, float pastTime, float remainingCountdown)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600991B token=0x600991B RVA=0x252B8A0");
            }

            [Token(Token = "0x600991C")]
            [Address(RVA = "0x252B8D0", Offset = "0x252A2D0", VA = "0x18252B8D0")]
            public MatchEndSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600991C token=0x600991C RVA=0x252B8D0");
            }
        }

        [Token(Token = "0x4008DD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("loot_attempts")]
        public LootAttemptSettings[] LootAttempts;

        [Token(Token = "0x4008DD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("expForLockedDoorOpen")]
        public int ExpForLockedDoorOpen;

        [Token(Token = "0x4008DD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        [JsonProperty("expForLockedDoorBreach")]
        public int ExpForLockedDoorBreach;

        [Token(Token = "0x4008DD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("kill")]
        public KillSettings Kill;

        [Token(Token = "0x4008DDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("level")]
        public LevelSettings Level;

        [Token(Token = "0x4008DDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("heal")]
        public HealSettings Heal;

        [Token(Token = "0x4008DDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [JsonProperty("match_end")]
        public MatchEndSettings MatchEnd;

        [Token(Token = "0x4008DDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [JsonProperty("triggerMult")]
        public float TriggerMult;

        [Token(Token = "0x4008DDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        [JsonProperty("expForLevelOneDogtag")]
        public float ExpForLevelOneDogtag;

        [Token(Token = "0x600990F")]
        [Address(RVA = "0x252B680", Offset = "0x252A080", VA = "0x18252B680")]
        public float GetMultForLootingAttempts(int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600990F token=0x600990F RVA=0x252B680");
        }

        [Token(Token = "0x6009910")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ExperienceSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009910 token=0x6009910 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017BE")]
    public class AimingConfiguration
    {
        [Token(Token = "0x4008DFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Vector3 ProceduralIntensityByPose;

        [Token(Token = "0x4008DFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float AimProceduralIntensity;

        [Token(Token = "0x4008DFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float MinTimeHeavy;

        [Token(Token = "0x4008E00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float MaxTimeHeavy;

        [Token(Token = "0x4008E01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float MinTimeLight;

        [Token(Token = "0x4008E02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float MaxTimeLight;

        [Token(Token = "0x4008E03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float HeavyWeight;

        [Token(Token = "0x4008E04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float LightWeight;

        [Token(Token = "0x4008E05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float RecoilScaling;

        [Token(Token = "0x4008E06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public float RecoilDamping;

        [Token(Token = "0x4008E07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float CameraSnapGlobalMult;

        [Token(Token = "0x4008E08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public Vector3 RecoilXIntensityByPose;

        [Token(Token = "0x4008E09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Vector3 RecoilYIntensityByPose;

        [Token(Token = "0x4008E0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public Vector3 RecoilZIntensityByPose;

        [Token(Token = "0x4008E0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public bool RecoilCrank;

        [Token(Token = "0x4008E0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        public float RecoilHandDamping;

        [Token(Token = "0x4008E0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public float RecoilConvergenceMult;

        [Token(Token = "0x4008E0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public float RecoilVertBonus;

        [Token(Token = "0x4008E0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public float RecoilBackBonus;

        [Token(Token = "0x600991E")]
        [Address(RVA = "0x252B8E0", Offset = "0x252A2E0", VA = "0x18252B8E0")]
        public AimingConfiguration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600991E token=0x600991E RVA=0x252B8E0");
        }
    }

    [Serializable]
    [Token(Token = "0x20017BF")]
    public sealed class PDTSettingsData
    {
        [Token(Token = "0x4008E10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("PDTExpBonus")]
        public float PDTExpBonus;

        [Token(Token = "0x600991F")]
        [Address(RVA = "0x1BAC320", Offset = "0x1BAAD20", VA = "0x181BAC320")]
        public PDTSettingsData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600991F token=0x600991F RVA=0x1BAC320");
        }
    }

    [Token(Token = "0x20017C0")]
    public sealed class HealthSettings
    {
        [Token(Token = "0x20017C1")]
        public sealed class HealthFactorData
        {
            [Token(Token = "0x4008E1A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float Minimum;

            [Token(Token = "0x4008E1B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public float Maximum;

            [Token(Token = "0x4008E1C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public float Default;

            [Token(Token = "0x4008E1D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            public float OverDamageReceivedMultiplier;

            [Token(Token = "0x4008E1E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public float EnvironmentDamageMultiplier;

            [Token(Token = "0x17001750")]
            public ValueStruct ValueStruct
            {
                [Token(Token = "0x6009925")]
                [Address(RVA = "0x252BBA0", Offset = "0x252A5A0", VA = "0x18252BBA0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009925 token=0x6009925 RVA=0x252BBA0"); }
            }

            [Token(Token = "0x17001751")]
            public Profile.HealthInfo.ValueInfo ValueInfo
            {
                [Token(Token = "0x6009926")]
                [Address(RVA = "0x252BBD0", Offset = "0x252A5D0", VA = "0x18252BBD0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009926 token=0x6009926 RVA=0x252BBD0"); }
            }

            [Token(Token = "0x17001752")]
            public HealthValue HealthValue
            {
                [Token(Token = "0x6009927")]
                [Address(RVA = "0x252BC40", Offset = "0x252A640", VA = "0x18252BC40")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009927 token=0x6009927 RVA=0x252BC40"); }
            }

            [Token(Token = "0x6009928")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public HealthFactorData()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009928 token=0x6009928 RVA=0x6C2000");
            }
        }

        [Serializable]
        [Token(Token = "0x20017C2")]
        public sealed class PlayerHealthFactorsSettings
        {
            [Token(Token = "0x4008E1F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [CompilerGenerated]
            private Dictionary<EBodyPart, HealthFactorData> BodyPartsSettings__BackingField;

            [Token(Token = "0x4008E20")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [CompilerGenerated]
            private Dictionary<EHealthFactorType, HealthFactorData> HealthFactorsSettings__BackingField;

            [Token(Token = "0x4008E21")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            [CompilerGenerated]
            private string DefaultStimulatorBuff__BackingField;

            [Token(Token = "0x17001753")]
            [JsonProperty]
            public Dictionary<EBodyPart, HealthFactorData> BodyPartsSettings
            {
                [Token(Token = "0x6009929")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06009929 nativeRVA=0x747140.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.BodyPartsSettings__BackingField;
                }
                [Token(Token = "0x600992A")]
                [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
                [CompilerGenerated]
                private set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600992A token=0x600992A RVA=0x700780");
                }
            }

            [Token(Token = "0x17001754")]
            [JsonProperty]
            public Dictionary<EHealthFactorType, HealthFactorData> HealthFactorsSettings
            {
                [Token(Token = "0x600992B")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x0600992B nativeRVA=0x765DD0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.HealthFactorsSettings__BackingField;
                }
                [Token(Token = "0x600992C")]
                [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
                [CompilerGenerated]
                private set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600992C token=0x600992C RVA=0x759C30");
                }
            }

            [Token(Token = "0x17001755")]
            [JsonProperty]
            public string DefaultStimulatorBuff
            {
                [Token(Token = "0x600992D")]
                [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x0600992D nativeRVA=0x710A10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.DefaultStimulatorBuff__BackingField;
                }
                [Token(Token = "0x600992E")]
                [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
                [CompilerGenerated]
                private set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600992E token=0x600992E RVA=0x710A20");
                }
            }

            [Token(Token = "0x600992F")]
            [Address(RVA = "0x252BD00", Offset = "0x252A700", VA = "0x18252BD00")]
            public PlayerHealthFactorsSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600992F token=0x600992F RVA=0x252BD00");
            }
        }

        [Token(Token = "0x20017C3")]
        public sealed class FallingSettings
        {
            [Token(Token = "0x4008E22")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float DamagePerMeter;

            [Token(Token = "0x4008E23")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public float SafeHeight;

            [Token(Token = "0x6009930")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public FallingSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009930 token=0x6009930 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20017C4")]
        public sealed class HealPriceSettings
        {
            [Token(Token = "0x4008E24")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float HealthPointPrice;

            [Token(Token = "0x4008E25")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public float HydrationPointPrice;

            [Token(Token = "0x4008E26")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public float EnergyPointPrice;

            [Token(Token = "0x4008E27")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            public int TrialLevels;

            [Token(Token = "0x4008E28")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public int TrialRaids;

            [Token(Token = "0x6009931")]
            [Address(RVA = "0x252BD70", Offset = "0x252A770", VA = "0x18252BD70")]
            public bool IsFastHealFree(Profile profile)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009931 token=0x6009931 RVA=0x252BD70");
            }

            [Token(Token = "0x6009932")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public HealPriceSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009932 token=0x6009932 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4008E11")]
        private const float TEMPERATURE_DEFAULT_CURRENT = 36.6f;

        [Token(Token = "0x4008E12")]
        private const float TEMPERATURE_MINIMUM_CURRENT = 28f;

        [Token(Token = "0x4008E13")]
        private const float TEMPERATURE_MAXIMUM_CURRENT = 40f;

        [Token(Token = "0x4008E14")]
        private const float DEFAULT_MINIMUM_VALUE = 0f;

        [Token(Token = "0x4008E15")]
        private const float DEFAULT_MAXIMUM_VALUE = 100f;

        [Token(Token = "0x4008E16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private PlayerHealthFactorsSettings ProfileHealthSettings__BackingField;

        [Token(Token = "0x4008E17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EffectsSettings Effects;

        [Token(Token = "0x4008E18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FallingSettings Falling;

        [Token(Token = "0x4008E19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HealPriceSettings HealPrice;

        [Token(Token = "0x1700174F")]
        [JsonProperty]
        public PlayerHealthFactorsSettings ProfileHealthSettings
        {
            [Token(Token = "0x6009920")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06009920 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ProfileHealthSettings__BackingField;
            }
            [Token(Token = "0x6009921")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009921 token=0x6009921 RVA=0x700780"); }
        }

        [Token(Token = "0x6009922")]
        [Address(RVA = "0x252B9A0", Offset = "0x252A3A0", VA = "0x18252B9A0")]
        public static Profile.HealthInfo.ValueInfo GetProfileHealthFactorDefaultValueInfo(EHealthFactorType factorType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009922 token=0x6009922 RVA=0x252B9A0");
        }

        [Token(Token = "0x6009923")]
        [Address(RVA = "0x252BB20", Offset = "0x252A520", VA = "0x18252BB20")]
        private static Profile.HealthInfo.ValueInfo CreateFallbackHealthFactorValueInfo(EHealthFactorType factorType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009923 token=0x6009923 RVA=0x252BB20");
        }

        [Token(Token = "0x6009924")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HealthSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009924 token=0x6009924 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017C5")]
    public sealed class ArmorMaterialValues
    {
        [Token(Token = "0x4008E29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float Destructibility;

        [Token(Token = "0x4008E2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float MinRepairDegradation;

        [Token(Token = "0x4008E2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float MaxRepairDegradation;

        [Token(Token = "0x4008E2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float ExplosionDestructibility;

        [Token(Token = "0x4008E2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float MinRepairKitDegradation;

        [Token(Token = "0x4008E2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float MaxRepairKitDegradation;

        [Token(Token = "0x6009933")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ArmorMaterialValues()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009933 token=0x6009933 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017C6")]
    public sealed class ArmorSettings
    {
        [Token(Token = "0x20017C7")]
        public sealed class ArmorClassSettings
        {
            [Token(Token = "0x4008E30")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("resistance")]
            public int Resistance;

            [Token(Token = "0x6009936")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public ArmorClassSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009936 token=0x6009936 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4008E2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("class")]
        public ArmorClassSettings[] ArmorClass;

        [Token(Token = "0x6009934")]
        [Address(RVA = "0x252BF20", Offset = "0x252A920", VA = "0x18252BF20")]
        public ArmorClassSettings GetArmorClass(int classIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009934 token=0x6009934 RVA=0x252BF20");
        }

        [Token(Token = "0x6009935")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ArmorSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009935 token=0x6009935 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017C8")]
    public sealed class MasteringGroup
    {
        [Token(Token = "0x4008E31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string[] Templates;

        [Token(Token = "0x4008E32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("Name")]
        public string Id;

        [Token(Token = "0x4008E33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int Level2;

        [Token(Token = "0x4008E34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public int Level3;

        [Token(Token = "0x6009937")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MasteringGroup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009937 token=0x6009937 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017C9")]
    public sealed class StaminaPolygonalGraph
    {
        [Token(Token = "0x4008E35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float LowerLeftPoint;

        [Token(Token = "0x4008E36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float LowerRightPoint;

        [Token(Token = "0x4008E37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float LeftPlatoPoint;

        [Token(Token = "0x4008E38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float RightPlatoPoint;

        [Token(Token = "0x4008E39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float RightLimit;

        [Token(Token = "0x4008E3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float ZeroValue;

        [Token(Token = "0x6009938")]
        [Address(RVA = "0x252BF70", Offset = "0x252A970", VA = "0x18252BF70")]
        public float GetAt(float normalEnergy)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009938 token=0x6009938 RVA=0x252BF70");
        }

        [Token(Token = "0x6009939")]
        [Address(RVA = "0x252C000", Offset = "0x252AA00", VA = "0x18252C000")]
        public StaminaPolygonalGraph()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009939 token=0x6009939 RVA=0x252C000");
        }
    }

    [Token(Token = "0x20017CA")]
    public sealed class StaminaParameters
    {
        [Serializable]
        [Token(Token = "0x20017CB")]
        public class CrouchLevelStaminaConsumptionMultipliers
        {
            [Token(Token = "0x4008E70")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float PoseLevel;

            [Token(Token = "0x4008E71")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public float StaminaMultiplier;

            [Token(Token = "0x600993D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public CrouchLevelStaminaConsumptionMultipliers()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600993D token=0x600993D RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4008E3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float Capacity;

        [Token(Token = "0x4008E3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float SprintDrainRate;

        [Token(Token = "0x4008E3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float BaseRestorationRate;

        [Token(Token = "0x4008E3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float JumpConsumption;

        [Token(Token = "0x4008E3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float WeaponFastSwitchConsumption;

        [Token(Token = "0x4008E40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float GrenadeHighThrow;

        [Token(Token = "0x4008E41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float GrenadeLowThrow;

        [Token(Token = "0x4008E42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float AimDrainRate;

        [Token(Token = "0x4008E43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float AimRangeFinderDrainRate;

        [Token(Token = "0x4008E44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float OxygenCapacity;

        [Token(Token = "0x4008E45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float OxygenRestoration;

        [Token(Token = "0x4008E46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public float HandsCapacity;

        [Token(Token = "0x4008E47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float HandsRestoration;

        [Token(Token = "0x4008E48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public Vector2 WalkOverweightLimits;

        [Token(Token = "0x4008E49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public Vector2 BaseOverweightLimits;

        [Token(Token = "0x4008E4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public Vector2 SprintOverweightLimits;

        [Token(Token = "0x4008E4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public Vector2 WalkSpeedOverweightLimits;

        [Token(Token = "0x4008E4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        public Vector2 CrouchConsumption;

        [Token(Token = "0x4008E4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public CrouchLevelStaminaConsumptionMultipliers[] CrouchLevelConsumptionMultipliers;

        [Token(Token = "0x4008E4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public Vector2 WalkConsumption;

        [Token(Token = "0x4008E4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public Vector2 TransitionSpeed;

        [Token(Token = "0x4008E50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public Vector2 VaultLegsConsumption;

        [Token(Token = "0x4008E51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public Vector2 VaultOneHandConsumption;

        [Token(Token = "0x4008E52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public Vector3 ClimbLegsConsumption;

        [Token(Token = "0x4008E53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
        public Vector3 ClimbOneHandConsumption;

        [Token(Token = "0x4008E54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public Vector3 ClimbTwoHandsConsumption;

        [Token(Token = "0x4008E55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
        public Vector2 PoseLevelIncreaseSpeed;

        [Token(Token = "0x4008E56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
        public Vector2 PoseLevelDecreaseSpeed;

        [Token(Token = "0x4008E57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
        public Vector2 StandupConsumption;

        [Token(Token = "0x4008E58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
        public Vector2 PoseLevelConsumptionPerNotch;

        [Token(Token = "0x4008E59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
        public Vector2 SoundRadius;

        [Token(Token = "0x4008E5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
        public float SprintSpeedLowerLimit;

        [Token(Token = "0x4008E5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        public float SprintSensitivityLowerLimit;

        [Token(Token = "0x4008E5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
        public float AimingSpeedMultiplier;

        [Token(Token = "0x4008E5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        public float WalkVisualEffectMultiplier;

        [Token(Token = "0x4008E5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
        public Vector3 AimConsumptionByPose;

        [Token(Token = "0x4008E5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
        public Vector3 RestorationMultiplierByPose;

        [Token(Token = "0x4008E60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
        public Vector3 OverweightConsumptionByPose;

        [Token(Token = "0x4008E61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
        public float ProneConsumption;

        [Token(Token = "0x4008E62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
        public float BaseHoldBreathConsumption;

        [Token(Token = "0x4008E63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
        public float ExhaustedMeleeSpeed;

        [Token(Token = "0x4008E64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
        public float FatigueRestorationRate;

        [Token(Token = "0x4008E65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
        public float FatigueAmountToCreateEffect;

        [Token(Token = "0x4008E66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x12C")]
        public float ExhaustedMeleeDamageMultiplier;

        [Token(Token = "0x4008E67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
        public float FallDamageMultiplier;

        [Token(Token = "0x4008E68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
        public float SafeHeightOverweight;

        [Token(Token = "0x4008E69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
        public Vector2 HoldBreathStaminaMultiplier;

        [Token(Token = "0x4008E6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
        public bool StaminaExhaustionCausesJiggle;

        [Token(Token = "0x4008E6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x141")]
        public bool StaminaExhaustionStartsBreathSound;

        [Token(Token = "0x4008E6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x142")]
        public bool StaminaExhaustionRocksCamera;

        [Token(Token = "0x4008E6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
        public float MountingVerticalAimDrainRateMultiplier;

        [Token(Token = "0x4008E6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
        public float MountingHorizontalAimDrainRateMultiplier;

        [Token(Token = "0x4008E6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
        public float BipodAimDrainRateMultiplier;

        [Token(Token = "0x17001756")]
        public float LowerOverweightLimit
        {
            [Token(Token = "0x600993A")]
            [Address(RVA = "0x252C030", Offset = "0x252AA30", VA = "0x18252C030")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600993A token=0x600993A RVA=0x252C030"); }
        }

        [Token(Token = "0x17001757")]
        public float UpperOverweightLimit
        {
            [Token(Token = "0x600993B")]
            [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600993B token=0x600993B RVA=0x8613C0"); }
        }

        [Token(Token = "0x600993C")]
        [Address(RVA = "0x252C120", Offset = "0x252AB20", VA = "0x18252C120")]
        public StaminaParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600993C token=0x600993C RVA=0x252C120");
        }
    }

    [Token(Token = "0x20017CC")]
    public sealed class RestrictionInRaid
    {
        [Token(Token = "0x4008E72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string TemplateId;

        [Token(Token = "0x4008E73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int MaxInLobby;

        [Token(Token = "0x4008E74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public int MaxInRaid;

        [Token(Token = "0x600993E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RestrictionInRaid()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600993E token=0x600993E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20017CD")]
    public sealed class MalfunctionSettings
    {
        [Token(Token = "0x4008E75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float AmmoMalfChanceMult;

        [Token(Token = "0x4008E76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float MagazineMalfChanceMult;

        [Token(Token = "0x4008E77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float MalfRepairHardSlideMult;

        [Token(Token = "0x4008E78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float MalfRepairOneHandBrokenMult;

        [Token(Token = "0x4008E79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float MalfRepairTwoHandsBrokenMult;

        [Token(Token = "0x4008E7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public bool AllowMalfForBots;

        [Token(Token = "0x4008E7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int ShowGlowAttemptsCount;

        [Token(Token = "0x4008E7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float OutToIdleSpeedMultForPistol;

        [Token(Token = "0x4008E7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float IdleToOutSpeedMultOnMalf;

        [Token(Token = "0x4008E7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float TimeToQuickdrawPistol;

        [Token(Token = "0x4008E7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Vector3 DurRangeToIgnoreMalfs;

        [Token(Token = "0x4008E80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public float DurFeedWt;

        [Token(Token = "0x4008E81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public float DurMisfireWt;

        [Token(Token = "0x4008E82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public float DurJamWt;

        [Token(Token = "0x4008E83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float DurSoftSlideWt;

        [Token(Token = "0x4008E84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public float DurHardSlideMinWt;

        [Token(Token = "0x4008E85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public float DurHardSlideMaxWt;

        [Token(Token = "0x4008E86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public float AmmoMisfireWt;

        [Token(Token = "0x4008E87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public float AmmoFeedWt;

        [Token(Token = "0x4008E88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        public float AmmoJamWt;

        [Token(Token = "0x4008E89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public float OverheatFeedWt;

        [Token(Token = "0x4008E8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        public float OverheatJamWt;

        [Token(Token = "0x4008E8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public float OverheatSoftSlideWt;

        [Token(Token = "0x4008E8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public float OverheatHardSlideMinWt;

        [Token(Token = "0x4008E8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public float OverheatHardSlideMaxWt;

        [Token(Token = "0x600993F")]
        [Address(RVA = "0x252C440", Offset = "0x252AE40", VA = "0x18252C440")]
        public MalfunctionSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600993F token=0x600993F RVA=0x252C440");
        }
    }

    [Token(Token = "0x20017CE")]
    public sealed class OverheatSettings
    {
        [Token(Token = "0x4008E8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float MinOverheat;

        [Token(Token = "0x4008E8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float MaxOverheat;

        [Token(Token = "0x4008E90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float OverheatProblemsStart;

        [Token(Token = "0x4008E91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float ModHeatFactor;

        [Token(Token = "0x4008E92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float ModCoolFactor;

        [Token(Token = "0x4008E93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float MinWearOnOverheat;

        [Token(Token = "0x4008E94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float MaxWearOnOverheat;

        [Token(Token = "0x4008E95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float MinWearOnMaxOverheat;

        [Token(Token = "0x4008E96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float MaxWearOnMaxOverheat;

        [Token(Token = "0x4008E97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float OverheatWearLimit;

        [Token(Token = "0x4008E98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float MaxCOIIncreaseMult;

        [Token(Token = "0x4008E99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public float MinMalfChance;

        [Token(Token = "0x4008E9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float MaxMalfChance;

        [Token(Token = "0x4008E9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public float DurReduceMinMult;

        [Token(Token = "0x4008E9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public float DurReduceMaxMult;

        [Token(Token = "0x4008E9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public float BarrelMoveRndDuration;

        [Token(Token = "0x4008E9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float BarrelMoveMaxMult;

        [Token(Token = "0x4008E9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public float FireratePitchMult;

        [Token(Token = "0x4008EA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public float FirerateReduceMinMult;

        [Token(Token = "0x4008EA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public float FirerateReduceMaxMult;

        [Token(Token = "0x4008EA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public float FirerateOverheatBorder;

        [Token(Token = "0x4008EA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        public bool EnableSlideOnMaxOverheat;

        [Token(Token = "0x4008EA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public float StartSlideOverheat;

        [Token(Token = "0x4008EA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        public float FixSlideOverheat;

        [Token(Token = "0x4008EA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public float AutoshotMinOverheat;

        [Token(Token = "0x4008EA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public float AutoshotChance;

        [Token(Token = "0x4008EA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public float AutoshotPossibilityDuration;

        [Token(Token = "0x4008EA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        public float HeatVisibleFactor;

        [Token(Token = "0x4008EAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public float HeatThermalFactor;

        [Token(Token = "0x4008EAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
        public float MaxOverheatCoolCoef;

        [Token(Token = "0x6009940")]
        [Address(RVA = "0x252C460", Offset = "0x252AE60", VA = "0x18252C460")]
        public OverheatSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009940 token=0x6009940 RVA=0x252C460");
        }
    }

    [Token(Token = "0x20017CF")]
    public sealed class InertiaSettings
    {
        [Token(Token = "0x4008EAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Vector2 ExitMovementStateSpeedThreshold;

        [Token(Token = "0x4008EAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Vector2 WalkInertia;

        [Token(Token = "0x4008EAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float FallThreshold;

        [Token(Token = "0x4008EAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public Vector2 SpeedLimitAfterFallMin;

        [Token(Token = "0x4008EB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public Vector2 SpeedLimitAfterFallMax;

        [Token(Token = "0x4008EB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public Vector2 SpeedLimitDurationMin;

        [Token(Token = "0x4008EB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public Vector2 SpeedLimitDurationMax;

        [Token(Token = "0x4008EB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public Vector2 SpeedInertiaAfterJump;

        [Token(Token = "0x4008EB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public float BaseJumpPenaltyDuration;

        [Token(Token = "0x4008EB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float DurationPower;

        [Token(Token = "0x4008EB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public float BaseJumpPenalty;

        [Token(Token = "0x4008EB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public float PenaltyPower;

        [Token(Token = "0x4008EB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public Vector2 InertiaTiltCurveMin;

        [Token(Token = "0x4008EB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        public Vector2 InertiaTiltCurveMax;

        [Token(Token = "0x4008EBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        public Vector2 InertiaBackwardCoef;

        [Token(Token = "0x4008EBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public Vector2 TiltInertiaMaxSpeed;

        [Token(Token = "0x4008EBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        public Vector2 TiltStartSideBackSpeed;

        [Token(Token = "0x4008EBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
        public Vector2 TiltMaxSideBackSpeed;

        [Token(Token = "0x4008EBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        public Vector2 TiltAcceleration;

        [Token(Token = "0x4008EBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        public int AverageRotationFrameSpan;

        [Token(Token = "0x4008EC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public Vector2 SprintSpeedInertiaCurveMin;

        [Token(Token = "0x4008EC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public Vector2 SprintSpeedInertiaCurveMax;

        [Token(Token = "0x4008EC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public Vector2 SprintBrakeInertia;

        [Token(Token = "0x4008EC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public Vector2 SprintTransitionMotionPreservation;

        [Token(Token = "0x4008EC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public Vector3 InertiaLimits;

        [Token(Token = "0x4008EC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
        public Vector2 WeaponFlipSpeed;

        [Token(Token = "0x4008EC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
        public float InertiaLimitsStep;

        [Token(Token = "0x4008EC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        public Vector2 SprintAccelerationLimits;

        [Token(Token = "0x4008EC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        public Vector2 PreSprintAccelerationLimits;

        [Token(Token = "0x4008EC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        public Vector2 SideTime;

        [Token(Token = "0x4008ECA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        public Vector2 DiagonalTime;

        [Token(Token = "0x4008ECB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        public float MinDirectionBlendTime;

        [Token(Token = "0x4008ECC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
        public Vector2 MoveTimeRange;

        [Token(Token = "0x4008ECD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
        public Vector2 MinMovementAccelerationRangeRight;

        [Token(Token = "0x4008ECE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
        public Vector2 MaxMovementAccelerationRangeRight;

        [Token(Token = "0x4008ECF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
        public float SuddenChangesSmoothness;

        [Token(Token = "0x4008ED0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
        public Vector2 MaxTimeWithoutInput;

        [Token(Token = "0x4008ED1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
        public Vector2 ProneDirectionAccelerationRange;

        [Token(Token = "0x4008ED2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
        public Vector2 ProneSpeedAccelerationRange;

        [Token(Token = "0x4008ED3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
        public Vector2 DiagonalStayTimeRange;

        [Token(Token = "0x4008ED4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
        public Vector2 CrouchSpeedAccelerationRange;

        [Token(Token = "0x6009941")]
        [Address(RVA = "0x252C480", Offset = "0x252AE80", VA = "0x18252C480")]
        public InertiaSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009941 token=0x6009941 RVA=0x252C480");
        }
    }

    [Token(Token = "0x20017D0")]
    public sealed class BallisticSettings
    {
        [Token(Token = "0x4008ED5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float GlobalDamageDegradationCoefficient;

        [Token(Token = "0x6009942")]
        [Address(RVA = "0x252C6F0", Offset = "0x252B0F0", VA = "0x18252C6F0")]
        public BallisticSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009942 token=0x6009942 RVA=0x252C6F0");
        }
    }

    [Token(Token = "0x20017D1")]
    public sealed class AirdropSettings
    {
        [Token(Token = "0x4008ED6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int PlaneMinFlightHeight;

        [Token(Token = "0x4008ED7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public int PlaneMaxFlightHeight;

        [Token(Token = "0x4008ED8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int PlaneSpeed;

        [Token(Token = "0x4008ED9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public int PlaneAdditionalDistance;

        [Token(Token = "0x4008EDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int ParachuteStartOpenHeight;

        [Token(Token = "0x4008EDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public int ParachuteEndOpenHeight;

        [Token(Token = "0x4008EDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int PlaneAirdropDuration;

        [Token(Token = "0x4008EDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public int SmokeActivateHeight;

        [Token(Token = "0x4008EDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int PlaneAirdropSmoke;

        [Token(Token = "0x4008EDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public int PlaneAirdropFlareWait;

        [Token(Token = "0x4008EE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public AirdropSynchronizableObject.EAirdropViewType AirdropViewType;

        [Token(Token = "0x6009943")]
        [Address(RVA = "0x252C700", Offset = "0x252B100", VA = "0x18252C700")]
        public AirdropSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009943 token=0x6009943 RVA=0x252C700");
        }
    }

    [Token(Token = "0x20017D2")]
    public sealed class TriggersSettings
    {
        [Serializable]
        [Token(Token = "0x20017D3")]
        public class HandlerChanceConfig
        {
            [Token(Token = "0x4008EE4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [CompilerGenerated]
            private string Name__BackingField;

            [Token(Token = "0x4008EE5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [CompilerGenerated]
            private float Chance__BackingField;

            [Token(Token = "0x17001758")]
            public string Name
            {
                [Token(Token = "0x6009946")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06009946 nativeRVA=0x747140.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Name__BackingField;
                }
                [Token(Token = "0x6009947")]
                [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
                [CompilerGenerated]
                set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009947 token=0x6009947 RVA=0x700780"); }
            }

            [Token(Token = "0x17001759")]
            public float Chance
            {
                [Token(Token = "0x6009948")]
                [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x06009948 nativeRVA=0x8B9A90.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Chance__BackingField;
                }
                [Token(Token = "0x6009949")]
                [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x06009949 nativeRVA=0x8B9AA0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.Chance__BackingField = value;
                }
            }

            [Token(Token = "0x600994A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public HandlerChanceConfig()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600994A token=0x600994A RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4008EE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Dictionary<string, DamageData[]> HandlerDamage;

        [Token(Token = "0x4008EE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("HandlerChance")]
        public List<HandlerChanceConfig> HandlerChance;

        [Token(Token = "0x4008EE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Dictionary<string, float> HandlerChancesConfigs;

        [Token(Token = "0x6009944")]
        [Address(RVA = "0x252C750", Offset = "0x252B150", VA = "0x18252C750")]
        [OnDeserialized]
        private void OnDeserializedMethod(StreamingContext context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009944 token=0x6009944 RVA=0x252C750");
        }

        [Token(Token = "0x6009945")]
        [Address(RVA = "0x252C930", Offset = "0x252B330", VA = "0x18252C930")]
        public TriggersSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009945 token=0x6009945 RVA=0x252C930");
        }
    }

    [Token(Token = "0x20017D4")]
    public sealed class BufferZoneSettings
    {
        [Token(Token = "0x4008EE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float CustomerCriticalTimeStart;

        [Token(Token = "0x4008EE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float CustomerKickNotifTime;

        [Token(Token = "0x4008EE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float CustomerAccessTime;

        [Token(Token = "0x600994B")]
        [Address(RVA = "0x252CB20", Offset = "0x252B520", VA = "0x18252CB20")]
        public BufferZoneSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600994B token=0x600994B RVA=0x252CB20");
        }
    }

    [Token(Token = "0x20017D5")]
    public sealed class CoopGlobalSettings
    {
        [Token(Token = "0x4008EE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string[] AvailableVersions;

        [Token(Token = "0x600994C")]
        [Address(RVA = "0x252CB40", Offset = "0x252B540", VA = "0x18252CB40")]
        public CoopGlobalSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600994C token=0x600994C RVA=0x252CB40");
        }
    }

    [Token(Token = "0x20017D6")]
    public sealed class BattlePassConfig
    {
        [Token(Token = "0x4008EEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("battlePasses")]
        public readonly IReadOnlyList<BattlePassData> BattlePasses;

        [Token(Token = "0x4008EEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private BattlePassUniversalDocumentData UniversalDocumentData__BackingField;

        [Token(Token = "0x1700175A")]
        [JsonIgnore]
        public BattlePassUniversalDocumentData UniversalDocumentData
        {
            [Token(Token = "0x600994D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600994D nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.UniversalDocumentData__BackingField;
            }
            [Token(Token = "0x600994E")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600994E token=0x600994E RVA=0x759C30"); }
        }

        [Token(Token = "0x600994F")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        public void Init(BattlePassUniversalDocumentData universalDocumentData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600994F token=0x600994F RVA=0x759C30");
        }

        [Token(Token = "0x6009950")]
        [Address(RVA = "0x252CC10", Offset = "0x252B610", VA = "0x18252CC10")]
        public BattlePassConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009950 token=0x6009950 RVA=0x252CC10");
        }
    }

    [Token(Token = "0x4008C60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [JsonProperty("SeasonActivity")]
    public SeasonEvents SeasonEventsConfig;

    [Token(Token = "0x4008C61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public GlobalSkillsSettings SkillsSettings;

    [Token(Token = "0x4008C62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [JsonProperty("Tutorial")]
    public Tutorial TutorialConfig;

    [Token(Token = "0x4008C63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Dictionary<ETraderServiceType, ServiceData> ServicesData;

    [Token(Token = "0x4008C64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [JsonIgnore]
    public BTRServerSettings BTRLocalSettings;

    [Token(Token = "0x4008C65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [JsonProperty("FenceSettings")]
    public readonly FenceGlobalSettings FenceSettings;

    [Token(Token = "0x4008C66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [JsonProperty("TradingSettings")]
    public readonly TradingGlobalSettings TradingSettings;

    [Token(Token = "0x4008C67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public readonly RepairKitSettings RepairSettings;

    [Token(Token = "0x4008C68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public readonly Dictionary<MongoID, TraderSettings> TradersSettings;

    [Token(Token = "0x4008C69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private PrestigeSettings PrestigeSettings__BackingField;

    [Token(Token = "0x4008C6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private MainQuestSettings MainQuest__BackingField;

    [Token(Token = "0x4008C6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private IEnumerable<QuestNoteTemplate> QuestNotes__BackingField;

    [Token(Token = "0x4008C6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private IEnumerable<GroupProfileVariable> GroupProfileVariables__BackingField;

    [Token(Token = "0x4008C6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private SeasonalPerksData PerksSettings__BackingField;

    [Token(Token = "0x4008C6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private ActiveSeasonResponse SeasonalRewards__BackingField;

    [Token(Token = "0x4008C6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [JsonProperty("exp")]
    public ExperienceSettings Experience;

    [Token(Token = "0x4008C70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [JsonProperty("PDTSettings")]
    public PDTSettingsData PDTSettings;

    [Token(Token = "0x4008C71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public AimingConfiguration Aiming;

    [Token(Token = "0x4008C72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public HealthSettings Health;

    [Token(Token = "0x4008C73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public Dictionary<EArmorMaterial, ArmorMaterialValues> ArmorMaterials;

    [Token(Token = "0x4008C74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public Dictionary<string, ExfiltrationRequirement[]> RequirementReferences;

    [Token(Token = "0x4008C75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [JsonProperty("armor")]
    public ArmorSettings Armor;

    [Token(Token = "0x4008C76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public RagfairSettings RagFair;

    [Token(Token = "0x4008C77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [JsonProperty("handbook")]
    public HandbookSettings Handbook;

    [Token(Token = "0x4008C78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [JsonProperty("MaxBotsAliveOnMap")]
    public int MaxBotsAliveOnMap;

    [Token(Token = "0x4008C79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    public float MarksmanAccuracy;

    [Token(Token = "0x4008C7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public int SavagePlayCooldown;

    [Token(Token = "0x4008C7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    public int TimeBeforeDeploy;

    [Token(Token = "0x4008C7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public int TimeBeforeDeployLocal;

    [Token(Token = "0x4008C7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    public float LoadTimeSpeedProgress;

    [Token(Token = "0x4008C7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    public float BaseLoadTime;

    [Token(Token = "0x4008C7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    public float BaseUnloadTime;

    [Token(Token = "0x4008C80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    public float BaseCheckTime;

    [Token(Token = "0x4008C81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    public float WAVE_COEF_LOW;

    [Token(Token = "0x4008C82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public float WAVE_COEF_MID;

    [Token(Token = "0x4008C83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
    public float WAVE_COEF_HIGH;

    [Token(Token = "0x4008C84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public float WAVE_COEF_HORDE;

    [Token(Token = "0x4008C85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [JsonProperty("Customization")]
    public Customization CustomizationInfo;

    [Token(Token = "0x4008C86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public bool UncheckOnShot;

    [Token(Token = "0x4008C87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x114")]
    public int SessionsToShowHotKeys;

    [Token(Token = "0x4008C88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public string TODSkyDate;

    [Token(Token = "0x4008C89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public float SkillMinEffectiveness;

    [Token(Token = "0x4008C8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    public float SkillFatiguePerPoint;

    [Token(Token = "0x4008C8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public float SkillFreshEffectiveness;

    [Token(Token = "0x4008C8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x12C")]
    public int SkillFreshPoints;

    [Token(Token = "0x4008C8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public int SkillPointsBeforeFatigue;

    [Token(Token = "0x4008C8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
    public int SkillFatigueReset;

    [Token(Token = "0x4008C8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    public float SkillEnduranceWeightThreshold;

    [Token(Token = "0x4008C90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    public float AimPunchMagnitude;

    [Token(Token = "0x4008C91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    public bool SkillAtrophy;

    [Token(Token = "0x4008C92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x141")]
    public bool AllowSelectEntryPoint;

    [Token(Token = "0x4008C93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
    public float LegsOverdamage;

    [Token(Token = "0x4008C94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    public float HandsOverdamage;

    [Token(Token = "0x4008C95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    public float StomachOverdamage;

    [Token(Token = "0x4008C96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    public float BluntDamageReduceFromSoftArmorMod;

    [Token(Token = "0x4008C97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
    public bool DiscardLimitsEnabled;

    [Token(Token = "0x4008C98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    public float MailItemsExpirationTimeLimitWarning;

    [Token(Token = "0x4008C99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    public MasteringGroup[] Mastering;

    [Token(Token = "0x4008C9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    public StaminaParameters Stamina;

    [Token(Token = "0x4008C9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    public StaminaPolygonalGraph StaminaRestoration;

    [Token(Token = "0x4008C9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    public StaminaPolygonalGraph StaminaDrain;

    [Token(Token = "0x4008C9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private Dictionary<EBodyPart, float> _overDamageFactor;

    [Token(Token = "0x4008C9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private Dictionary<string, MasteringGroup> _associations;

    [Token(Token = "0x4008C9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    public bool AzimuthPanelShowsPlayerOrientation;

    [Token(Token = "0x4008CA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x194")]
    public Vector3 WallContusionAbsorption;

    [Token(Token = "0x4008CA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    public Vector2 WalkSpeed;

    [Token(Token = "0x4008CA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    public Vector2 SprintSpeed;

    [Token(Token = "0x4008CA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private RestrictionInRaid[] _restrictionInRaid;

    [Token(Token = "0x4008CA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    public EEventType[] EventType;

    [Token(Token = "0x4008CA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    public int TeamSearchingTimeout;

    [Token(Token = "0x4008CA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C4")]
    public int GameSearchingTimeout;

    [Token(Token = "0x4008CA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    public int MaxMatchingTimeInSeconds;

    [Token(Token = "0x4008CA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    public MalfunctionSettings Malfunction;

    [Token(Token = "0x4008CA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    public OverheatSettings Overheat;

    [Token(Token = "0x4008CAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    public InertiaSettings Inertia;

    [Token(Token = "0x4008CAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    public BallisticSettings Ballistic;

    [Token(Token = "0x4008CAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    public AirdropSettings Airdrop;

    [Token(Token = "0x4008CAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    public TriggersSettings Triggers;

    [Token(Token = "0x4008CAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    public BufferZoneSettings BufferZone;

    [Token(Token = "0x4008CAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    [JsonProperty("CoopSettings")]
    public readonly CoopGlobalSettings CoopSettings;

    [Token(Token = "0x4008CB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    [JsonProperty("PveSettings")]
    public readonly PveGlobalSettings PveSettings;

    [Token(Token = "0x4008CB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    [JsonProperty("EventSettings")]
    public readonly EventGlobalSettings EventSettings;

    [Token(Token = "0x4008CB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    [JsonProperty("BTRSettings")]
    public readonly BTRGlobalSettings BTRSettings;

    [Token(Token = "0x4008CB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    [JsonProperty("TripwiresSettings")]
    public readonly TripwiresGlobalSettings TripwiresSettings;

    [Token(Token = "0x4008CB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    [JsonProperty("TransitSettings")]
    public readonly TransitGlobalSettings transitSettings;

    [Token(Token = "0x4008CB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    [JsonProperty("ArtilleryShelling")]
    public readonly ArtilleryShellingGlobalSettings ArtilleryShelling;

    [Token(Token = "0x4008CB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    [JsonProperty("RunddansSettings")]
    public readonly RunddansGlobalSettings runddansSettings;

    [Token(Token = "0x4008CB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    [JsonProperty("KolotunSettings")]
    public readonly KolotunGlobalSettings kolotunSettings;

    [Token(Token = "0x4008CB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    [JsonProperty("FinalMissionSettings")]
    public readonly CutscenesGlobalConfig FinalMissionSettings;

    [Token(Token = "0x4008CB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    [JsonProperty("ItemsCommonSettings")]
    public readonly ItemsCommonSettings ItemsSettings;

    [Token(Token = "0x4008CBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    [JsonProperty("VaultingSettings")]
    public readonly VaultingGlobalSettings VaultingSettings;

    [Token(Token = "0x4008CBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    [JsonProperty("ObstacleSettings")]
    public readonly Dictionary<string, ObstacleConditions> ObstacleSettings;

    [Token(Token = "0x4008CBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    [JsonProperty("WeaponFastDrawSettings")]
    public readonly WeaponFastDrawSettings WeaponFastDrawGlobalSettings;

    [Token(Token = "0x4008CBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    [JsonProperty("AudioSettings")]
    public readonly GlobalAudioSettings AudioSettings;

    [Token(Token = "0x4008CBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    [JsonProperty("FavoriteItemsSettings")]
    public readonly FavoriteItemsGlobalSettings FavoriteItemsSettings;

    [Token(Token = "0x4008CBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    [JsonProperty("WishlistSettings")]
    public readonly WishlistSettings WishlistSettings;

    [Token(Token = "0x4008CC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    [JsonProperty("BodyPartColliderSettings")]
    public readonly Dictionary<EBodyPartColliderType, ColliderSettings> BodyPartColliderSettings;

    [Token(Token = "0x4008CC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    [JsonProperty("ArenaEftTransferSettings")]
    public readonly ArenaEftTransferGlobalSettings ArenaEftTransferSettings;

    [Token(Token = "0x4008CC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    [JsonProperty("MountingSettings")]
    public readonly MountingGlobalSettings MountingSettings;

    [Token(Token = "0x4008CC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    [JsonProperty("DialogSettings")]
    public readonly DialogSettings DialogSettings;

    [Token(Token = "0x4008CC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    [JsonProperty("ExtensionsSettings")]
    public readonly ExtensionsSettings ExtensionsSettings;

    [Token(Token = "0x4008CC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    [JsonProperty("SteamStatusSettings")]
    public readonly SteamStatusSettings SteamStatusSettings;

    [Token(Token = "0x4008CC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    [JsonProperty("PasscodeSettings")]
    public readonly PasscodeGlobalSettings PasscodeSettings;

    [Token(Token = "0x4008CC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    [JsonProperty("SpectatingSettings")]
    public readonly SpectatingGlobalSettings SpectatingSettings;

    [Token(Token = "0x4008CC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    [JsonProperty("BattlePassUniversalDocument")]
    private readonly BattlePassUniversalDocumentData _battlePassUniversalDocumentSettings;

    [Token(Token = "0x4008CC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    [JsonProperty("SeasonsLeagues")]
    public readonly SeasonsLeaguesData SeasonsLeaguesData;

    [Token(Token = "0x4008CCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    [JsonProperty("GroupQuestSetting")]
    public readonly GroupQuestSetting GroupQuestSetting;

    [Token(Token = "0x4008CCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    [CompilerGenerated]
    private BattlePassConfig BattlePassSettings__BackingField;

    [Token(Token = "0x1700172C")]
    public PrestigeSettings PrestigeSettings
    {
        [Token(Token = "0x6009886")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009886 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrestigeSettings__BackingField;
        }
        [Token(Token = "0x6009887")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009887 token=0x6009887 RVA=0x722760"); }
    }

    [Token(Token = "0x1700172D")]
    public MainQuestSettings MainQuest
    {
        [Token(Token = "0x6009888")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009888 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MainQuest__BackingField;
        }
        [Token(Token = "0x6009889")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009889 token=0x6009889 RVA=0x7227D0"); }
    }

    [Token(Token = "0x1700172E")]
    public IEnumerable<QuestNoteTemplate> QuestNotes
    {
        [Token(Token = "0x600988A")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600988A nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestNotes__BackingField;
        }
        [Token(Token = "0x600988B")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600988B token=0x600988B RVA=0x722840"); }
    }

    [Token(Token = "0x1700172F")]
    public IEnumerable<GroupProfileVariable> GroupProfileVariables
    {
        [Token(Token = "0x600988C")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600988C nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupProfileVariables__BackingField;
        }
        [Token(Token = "0x600988D")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600988D token=0x600988D RVA=0x7228A0"); }
    }

    [Token(Token = "0x17001730")]
    [JsonProperty("PerksSettings")]
    public SeasonalPerksData PerksSettings
    {
        [Token(Token = "0x600988E")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600988E nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PerksSettings__BackingField;
        }
        [Token(Token = "0x600988F")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600988F token=0x600988F RVA=0x722910"); }
    }

    [Token(Token = "0x17001731")]
    public ActiveSeasonResponse SeasonalRewards
    {
        [Token(Token = "0x6009890")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009890 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SeasonalRewards__BackingField;
        }
        [Token(Token = "0x6009891")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009891 token=0x6009891 RVA=0x722970"); }
    }

    [Token(Token = "0x17001732")]
    public Dictionary<EBodyPart, float> OverDamageFactor
    {
        [Token(Token = "0x6009893")]
        [Address(RVA = "0x2526160", Offset = "0x2524B60", VA = "0x182526160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009893 token=0x6009893 RVA=0x2526160"); }
    }

    [Token(Token = "0x17001733")]
    public Dictionary<string, MasteringGroup> Associations
    {
        [Token(Token = "0x6009894")]
        [Address(RVA = "0x2526450", Offset = "0x2524E50", VA = "0x182526450")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009894 token=0x6009894 RVA=0x2526450"); }
    }

    [Token(Token = "0x17001734")]
    [UsedImplicitly]
    public RestrictionInRaid[] RestrictionsInRaid
    {
        [Token(Token = "0x6009895")]
        [Address(RVA = "0x7E2DB0", Offset = "0x7E17B0", VA = "0x1807E2DB0")]
        get
        {
            // Reimplemented token=0x06009895 nativeRVA=0x7E2DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._restrictionInRaid;
        }
        [Token(Token = "0x6009896")]
        [Address(RVA = "0x2526810", Offset = "0x2525210", VA = "0x182526810")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009896 token=0x6009896 RVA=0x2526810"); }
    }

    [Token(Token = "0x17001735")]
    [JsonProperty("battlePasses")]
    public BattlePassConfig BattlePassSettings
    {
        [Token(Token = "0x6009897")]
        [Address(RVA = "0x80AB60", Offset = "0x809560", VA = "0x18080AB60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009897 nativeRVA=0x80AB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BattlePassSettings__BackingField;
        }
        [Token(Token = "0x6009898")]
        [Address(RVA = "0x80AB70", Offset = "0x809570", VA = "0x18080AB70")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009898 token=0x6009898 RVA=0x80AB70"); }
    }

    [Token(Token = "0x6009892")]
    [Address(RVA = "0x2525C30", Offset = "0x2524630", VA = "0x182525C30")]
    public void UpdateSettings(
        IEnumerable<TraderSettings> tradersSettings,
        PrestigeSettings prestigeSettings,
        MainQuestSettings mainQuestSettings,
        IEnumerable<QuestNoteTemplate> questNotes,
        IEnumerable<GroupProfileVariable> groupProfileVariables,
        SeasonalPerksData seasonalPerks,
        ActiveSeasonResponse seasonalRewards
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009892 token=0x6009892 RVA=0x2525C30");
    }

    [Token(Token = "0x6009899")]
    [Address(RVA = "0x25268D0", Offset = "0x25252D0", VA = "0x1825268D0")]
    public void UpdateBattlePassSettings(BattlePassConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009899 token=0x6009899 RVA=0x25268D0");
    }

    [Token(Token = "0x600989A")]
    [Address(RVA = "0x25269F0", Offset = "0x25253F0", VA = "0x1825269F0")]
    public GlobalConfiguration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600989A token=0x600989A RVA=0x25269F0");
    }
}
