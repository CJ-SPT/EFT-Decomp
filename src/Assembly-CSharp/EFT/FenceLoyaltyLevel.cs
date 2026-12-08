// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001759")]
public sealed class FenceLoyaltyLevel
{
    [Token(Token = "0x4008B82")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("HostileBosses")]
    public readonly bool HostileBosses;

    [Token(Token = "0x4008B83")]
    [FieldOffset(Offset = "0x11")]
    [JsonProperty("ScavAttackSupport")]
    public readonly bool ScavAttackSupport;

    [Token(Token = "0x4008B84")]
    [FieldOffset(Offset = "0x12")]
    [JsonProperty("ReactOnMarkOnUnknowns")]
    public readonly bool ReactOnMarkOnUnknowns;

    [Token(Token = "0x4008B85")]
    [FieldOffset(Offset = "0x13")]
    [JsonProperty("HostileScavs")]
    public readonly bool HostileScavs;

    [Token(Token = "0x4008B86")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("BotSpreadoutChance")]
    public readonly float BotSpreadoutChance;

    [Token(Token = "0x4008B87")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("BotGetInCoverChance")]
    public readonly float BotGetInCoverChance;

    [Token(Token = "0x4008B88")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("BotApplySilenceChance")]
    public readonly float BotApplySilenceChance;

    [Token(Token = "0x4008B89")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("BotStopChance")]
    public readonly float BotStopChance;

    [Token(Token = "0x4008B8A")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("BotHelpChance")]
    public readonly float BotHelpChance;

    [Token(Token = "0x4008B8B")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("BotFollowChance")]
    public readonly float BotFollowChance;

    [Token(Token = "0x4008B8C")]
    [FieldOffset(Offset = "0x2C")]
    [JsonProperty("SavageCooldownModifier")]
    public readonly float SavageCooldownModifier;

    [Token(Token = "0x4008B8D")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("ScavCaseTimeModifier")]
    public readonly float ScavCaseTimeModifier;

    [Token(Token = "0x4008B8E")]
    [FieldOffset(Offset = "0x34")]
    [JsonProperty("PaidExitCostModifier")]
    public readonly float PaidExitCostModifier;

    [Token(Token = "0x4008B8F")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("ScavEquipmentSpawnChanceModifier")]
    public readonly float ScavEquipmentSpawnChanceModifier;

    [Token(Token = "0x4008B90")]
    [FieldOffset(Offset = "0x3C")]
    [JsonProperty("PriceModifier")]
    public readonly float PriceModifier;

    [Token(Token = "0x4008B91")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("ExfiltrationPriceModifier")]
    public readonly float ExfiltrationPriceModifier;

    [Token(Token = "0x4008B92")]
    [FieldOffset(Offset = "0x44")]
    [JsonProperty("AvailableExits")]
    public readonly int AvailableExits;

    [Token(Token = "0x4008B93")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("PriceModTaxi")]
    public readonly float PriceModTaxi;

    [Token(Token = "0x4008B94")]
    [FieldOffset(Offset = "0x4C")]
    [JsonProperty("PriceModDelivery")]
    public readonly float PriceModDelivery;

    [Token(Token = "0x4008B95")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("PriceModCleanUp")]
    public readonly float PriceModCleanUp;

    [Token(Token = "0x4008B96")]
    [FieldOffset(Offset = "0x54")]
    [JsonProperty("CanInteractWithBtr")]
    public readonly bool CanInteractWithBtr;

    [Token(Token = "0x4008B97")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("DeliveryGridSize")]
    public readonly Vector3 DeliveryGridSize;

    [Token(Token = "0x4008B98")]
    [FieldOffset(Offset = "0x64")]
    [JsonProperty("CircleOfCultistsBonusPercent")]
    public readonly float CircleOfCultistsBonusPercent;

    [Token(Token = "0x4008B99")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("TransitGridSize")]
    public readonly Vector3 TransitGridSize;

    [Token(Token = "0x4008B9A")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private double StandingRequired__BackingField;

    [Token(Token = "0x4008B9B")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool IsMaxLevel__BackingField;

    [Token(Token = "0x4008B9C")]
    [FieldOffset(Offset = "0x81")]
    [CompilerGenerated]
    private bool IsMinLevel__BackingField;

    [Token(Token = "0x170016FB")]
    public double StandingRequired
    {
        [Token(Token = "0x6009820")]
        [Address(RVA = "0x2524DE0", Offset = "0x25237E0", VA = "0x182524DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009820 nativeRVA=0x2524DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StandingRequired__BackingField;
        }
        [Token(Token = "0x6009821")]
        [Address(RVA = "0x2524DF0", Offset = "0x25237F0", VA = "0x182524DF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009821 nativeRVA=0x2524DF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StandingRequired__BackingField = value;
        }
    }

    [Token(Token = "0x170016FC")]
    public bool IsMaxLevel
    {
        [Token(Token = "0x6009822")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009822 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMaxLevel__BackingField;
        }
        [Token(Token = "0x6009823")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009823 nativeRVA=0xA53B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMaxLevel__BackingField = value;
        }
    }

    [Token(Token = "0x170016FD")]
    public bool IsMinLevel
    {
        [Token(Token = "0x6009824")]
        [Address(RVA = "0x1087AA0", Offset = "0x10864A0", VA = "0x181087AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009824 nativeRVA=0x1087AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMinLevel__BackingField;
        }
        [Token(Token = "0x6009825")]
        [Address(RVA = "0x1087AB0", Offset = "0x10864B0", VA = "0x181087AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009825 nativeRVA=0x1087AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMinLevel__BackingField = value;
        }
    }

    [Token(Token = "0x6009826")]
    [Address(RVA = "0x2524E00", Offset = "0x2523800", VA = "0x182524E00")]
    public void Init(double minStanding, bool first, bool last)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009826 token=0x6009826 RVA=0x2524E00");
    }

    [Token(Token = "0x6009827")]
    [Address(RVA = "0x2524E20", Offset = "0x2523820", VA = "0x182524E20")]
    public FenceLoyaltyLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009827 token=0x6009827 RVA=0x2524E20");
    }
}
