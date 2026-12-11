// Test-only dependency shapes and recording boundaries for the SkillManager
// slice verifier. These fixtures do not implement the external or sibling
// game types; they only provide the members the recovered source touches so
// the actual selected source can compile and its recovered bodies can run.
using System;
using System.Collections.Generic;

namespace JetBrains.Annotations
{
    [AttributeUsage(AttributeTargets.All)]
    public sealed class CanBeNullAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class NotNullAttribute : Attribute { }
}

namespace UnityEngine
{
    public struct Vector2
    {
        public float x;
        public float y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    public static class Debug
    {
        public static readonly List<object> Logs = new();

        public static void Log(object message)
        {
            Logs.Add(message);
        }
    }

    public static class Random
    {
        public static float NextValue;
        public static int RangeCallCount;
        public static float LastMin;
        public static float LastMax;

        public static float Range(float minInclusive, float maxExclusive)
        {
            RangeCallCount++;
            LastMin = minInclusive;
            LastMax = maxExclusive;
            return NextValue;
        }
    }

    public static class Time
    {
        public static float time;
    }

    public static class Mathf
    {
        public static float Min(float a, float b) => a < b ? a : b;

        public static float Clamp01(float value)
        {
            if (value < 0f)
            {
                return 0f;
            }
            if (value > 1f)
            {
                return 1f;
            }
            return value;
        }
    }
}

namespace EFT.HealthSystem
{
    public interface IHealthEffect { }
}

namespace EFT.InventoryLogic
{
    public interface IInventoryProfileSkillInfo
    {
        bool IsSearchDouble { get; }
        float AttentionExamineValue { get; }
        float AttentionEliteLuckySearchValue { get; }
        float AttentionLootSpeedValue { get; }
        float SearchBuffSpeedValue { get; }
        bool IsTroubleFixingExamineMalfElite { get; }
        bool IsMagDrillsInstantCheck { get; }
        int MagDrillsLevel { get; }
    }

    public class ItemTemplate
    {
        public string StringId { get; set; }
    }

    public class Item
    {
        public virtual ItemTemplate Template { get; set; }
    }
}

namespace EFT
{
    using EFT.InventoryLogic;

    public enum ESkillId : byte
    {
        Endurance = 0,
        Strength = 1,
        Vitality = 2,
        Health = 3,
        StressResistance = 4,
        Metabolism = 5,
        Immunity = 6,
        Perception = 7,
        Intellect = 8,
        Attention = 9,
        Charisma = 10,
        Memory = 11,
        MagDrills = 12,
        Pistol = 13,
        Revolver = 14,
        SMG = 15,
        Assault = 16,
        Shotgun = 17,
        Sniper = 18,
        LMG = 19,
        HMG = 20,
        Launcher = 21,
        AttachedLauncher = 22,
        Throwing = 23,
        Misc = 24,
        Melee = 25,
        DMR = 26,
        DrawMaster = 27,
        AimMaster = 28,
        RecoilControl = 29,
        TroubleShooting = 30,
        Sniping = 31,
        CovertMovement = 32,
        ProneMovement = 33,
        FirstAid = 34,
        FieldMedicine = 35,
        Surgery = 36,
        LightVests = 37,
        HeavyVests = 38,
        WeaponModding = 39,
        AdvancedModding = 40,
        NightOps = 41,
        SilentOps = 42,
        Lockpicking = 43,
        Search = 44,
        WeaponTreatment = 45,
        Freetrading = 46,
        Auctions = 47,
        Cleanoperations = 48,
        Barter = 49,
        Shadowconnections = 50,
        Taskperformance = 51,
        BearAssaultoperations = 52,
        BearAuthority = 53,
        BearAksystems = 54,
        BearHeavycaliber = 55,
        BearRawpower = 56,
        UsecArsystems = 57,
        UsecDeepweaponmodding = 58,
        UsecLongrangeoptics = 59,
        UsecNegotiations = 60,
        UsecTactics = 61,
        BotReload = 62,
        BotSound = 63,
        AimDrills = 64,
        HideoutManagement = 65,
        Crafting = 66,
    }

    public enum EBuffId
    {
        None = 0,
    }

    public enum EAreaType
    {
        NotSet = -1,
        Vents = 0,
        Security = 1,
        WaterCloset = 2,
        Stash = 3,
        Generator = 4,
        Heating = 5,
        WaterCollector = 6,
        MedStation = 7,
        Kitchen = 8,
        RestSpace = 9,
        Workbench = 10,
        IntelligenceCenter = 11,
        ShootingRange = 12,
        Library = 13,
        ScavCase = 14,
        Illumination = 15,
        PlaceOfFame = 16,
        AirFilteringUnit = 17,
        SolarPower = 18,
    }

    public enum EBodyPart
    {
        Head = 0,
        Chest = 1,
        Stomach = 2,
        LeftArm = 3,
        RightArm = 4,
        LeftLeg = 5,
        RightLeg = 6,
        Common = 7,
    }

    public abstract class BaseSkill
    {
        public float Current { get; set; }

        // Recording boundary: the real ClampCurrent/GetLevelForValue bodies are
        // outside the recovered SkillManager slice (protected in the original
        // metadata; exposed here only so the recovered caller can be exercised).
        public float ClampCurrentResult;
        public float LastClampInput;
        public int ClampCallCount;

        public float ClampCurrent(float value)
        {
            ClampCallCount++;
            LastClampInput = value;
            return ClampCurrentResult;
        }

        public int GetLevelForValueResult;
        public float LastGetLevelInput;
        public int GetLevelCallCount;

        public virtual int GetLevelForValue(float value)
        {
            GetLevelCallCount++;
            LastGetLevelInput = value;
            return GetLevelForValueResult;
        }
    }

    public class Skill : BaseSkill
    {
        public ESkillId Id;
    }

    public class WeaponSkill : Skill { }

    public class Mastering : BaseSkill
    {
        public GlobalConfiguration.MasteringGroup MasteringGroup { get; set; }
    }

    public class SkillsDescriptor
    {
        public sealed class MasteringInfoDescriptor
        {
            public string Id;
            public float Progress;
            public int KillCount;
        }
    }

    public sealed class GlobalConfiguration
    {
        public sealed class MasteringGroup
        {
            public string[] Templates;
            public string Id;
        }

        public sealed class HideoutManagement
        {
            public sealed class PointsRate
            {
                public float ResourceSpent;
                public float PointsGained;
            }

            public Dictionary<EAreaType, PointsRate> SkillPointsRate = new();
        }

        public sealed class CraftingSettings
        {
            public float PointsPerCraftingCycle;
            public float CraftingCycleHours;
        }

        public sealed class CovertMovementSettings
        {
            public float MovementAction;
        }

        public sealed class EnduranceSettings
        {
            public float MovementAction;
            public float SprintAction;
            public float GainPerFatigueStack;
        }

        public sealed class StrengthSettings
        {
            public float SprintActionMin;
            public float SprintActionMax;
            public float MovementActionMin;
            public float MovementActionMax;
            public float PushUpMin;
            public float PushUpMax;
        }

        public sealed class GlobalSkillsSettings
        {
            public CraftingSettings Crafting = new();
            public CovertMovementSettings CovertMovement = new();
            public EnduranceSettings Endurance = new();
            public StrengthSettings Strength = new();
            public HideoutManagement HideoutManagement = new();
        }
    }

    public class BonusController { }

    public class PerkManager { }

    public class Profile
    {
        public class TraderInfo { }
    }

    public class Player
    {
        public class BetterValueBlender
        {
            public virtual float Value { get; set; }
            public virtual float Target { get; set; }
        }
    }
}
