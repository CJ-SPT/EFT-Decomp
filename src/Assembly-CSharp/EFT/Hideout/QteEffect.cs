// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002597")]
public sealed class QteEffect
{
    [Token(Token = "0x2002598")]
    public enum EQteRewardType
    {
        [Token(Token = "0x400D3AA")]
        Skill,

        [Token(Token = "0x400D3AB")]
        HealthEffect,

        [Token(Token = "0x400D3AC")]
        MusclePain,

        [Token(Token = "0x400D3AD")]
        GymArmTrauma,
    }

    [Token(Token = "0x2002599")]
    public enum EQteResultType
    {
        [Token(Token = "0x400D3AF")]
        None,

        [Token(Token = "0x400D3B0")]
        Exit,
    }

    [Token(Token = "0x200259A")]
    public struct SkillExperienceMultiplierData
    {
        [Token(Token = "0x400D3B1")]
        [FieldOffset(Offset = "0x0")]
        [JsonProperty("level")]
        public int level;

        [Token(Token = "0x400D3B2")]
        [FieldOffset(Offset = "0x4")]
        [JsonProperty("multiplier")]
        public float value;
    }

    [Token(Token = "0x400D3A3")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private EQteRewardType Type__BackingField;

    [Token(Token = "0x400D3A4")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private ESkillId Skill__BackingField;

    [Token(Token = "0x400D3A5")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private SkillExperienceMultiplierData[] SkillExpMultiplierData__BackingField;

    [Token(Token = "0x400D3A6")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Duration__BackingField;

    [Token(Token = "0x400D3A7")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float Weight__BackingField;

    [Token(Token = "0x400D3A8")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private EQteResultType Result__BackingField;

    [Token(Token = "0x17002236")]
    [JsonProperty("Type")]
    public EQteRewardType Type
    {
        [Token(Token = "0x600EC95")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC95 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
        [Token(Token = "0x600EC96")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC96 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Type__BackingField = value;
        }
    }

    [Token(Token = "0x17002237")]
    [JsonProperty("SkillId")]
    public ESkillId Skill
    {
        [Token(Token = "0x600EC97")]
        [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC97 nativeRVA=0xBFB2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Skill__BackingField;
        }
        [Token(Token = "0x600EC98")]
        [Address(RVA = "0xBFB2F0", Offset = "0xBF9CF0", VA = "0x180BFB2F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC98 nativeRVA=0xBFB2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Skill__BackingField = value;
        }
    }

    [Token(Token = "0x17002238")]
    [JsonProperty("levelMultipliers")]
    public SkillExperienceMultiplierData[] SkillExpMultiplierData
    {
        [Token(Token = "0x600EC99")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC99 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SkillExpMultiplierData__BackingField;
        }
        [Token(Token = "0x600EC9A")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC9A token=0x600EC9A RVA=0x759C30"); }
    }

    [Token(Token = "0x17002239")]
    [JsonProperty("Time")]
    public float Duration
    {
        [Token(Token = "0x600EC9B")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC9B nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Duration__BackingField;
        }
        [Token(Token = "0x600EC9C")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC9C nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Duration__BackingField = value;
        }
    }

    [Token(Token = "0x1700223A")]
    [JsonProperty("Weight")]
    public float Weight
    {
        [Token(Token = "0x600EC9D")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC9D nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Weight__BackingField;
        }
        [Token(Token = "0x600EC9E")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC9E nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Weight__BackingField = value;
        }
    }

    [Token(Token = "0x1700223B")]
    [JsonProperty("Result")]
    public EQteResultType Result
    {
        [Token(Token = "0x600EC9F")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC9F nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Result__BackingField;
        }
        [Token(Token = "0x600ECA0")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600ECA0 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Result__BackingField = value;
        }
    }

    [Token(Token = "0x600ECA1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QteEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECA1 token=0x600ECA1 RVA=0x6C2000");
    }
}
