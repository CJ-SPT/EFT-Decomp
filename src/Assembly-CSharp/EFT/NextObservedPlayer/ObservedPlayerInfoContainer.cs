// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002AFA")]
public class ObservedPlayerInfoContainer
{
    [Token(Token = "0x400ED67")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x400ED68")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EPlayerSide Side__BackingField;

    [Token(Token = "0x400ED69")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string NickName__BackingField;

    [Token(Token = "0x400ED6A")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float Overweight__BackingField;

    [Token(Token = "0x400ED6B")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float TransitionSpeed__BackingField;

    [Token(Token = "0x400ED6C")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsHeavyBreathing__BackingField;

    [Token(Token = "0x400ED6D")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private float WalkOverweight__BackingField;

    [Token(Token = "0x400ED6E")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float SoundRadius__BackingField;

    [Token(Token = "0x400ED6F")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private bool BreathIsAudible__BackingField;

    [Token(Token = "0x400ED70")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float MinStepSound__BackingField;

    [Token(Token = "0x400ED71")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float BotSoundCoef__BackingField;

    [Token(Token = "0x400ED72")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool HeavyVestNoBodyDamageDeflectChance__BackingField;

    [Token(Token = "0x400ED73")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float WeaponDurabilityLosOnShotReduce__BackingField;

    [Token(Token = "0x400ED74")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float CovertMovementSpeed__BackingField;

    [Token(Token = "0x400ED75")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private float CovertMovementHardSurfaceReduction__BackingField;

    [Token(Token = "0x400ED76")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private float CovertMovementSoftSurfaceReduction__BackingField;

    [Token(Token = "0x400ED77")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private float CovertMovementEquipment__BackingField;

    [Token(Token = "0x400ED78")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private float AimingVolumeReduction__BackingField;

    [Token(Token = "0x400ED79")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private float PerkBushNoiseMultiplier__BackingField;

    [Token(Token = "0x400ED7A")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private float PerkBushSlowdownMultiplier__BackingField;

    [Token(Token = "0x400ED7B")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private float PerkRunSpeedMultiplier__BackingField;

    [Token(Token = "0x17002880")]
    public string Id
    {
        [Token(Token = "0x6010C5E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C5E nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x6010C5F")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C5F token=0x6010C5F RVA=0x700780"); }
    }

    [Token(Token = "0x17002881")]
    public EPlayerSide Side
    {
        [Token(Token = "0x6010C60")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C60 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Side__BackingField;
        }
        [Token(Token = "0x6010C61")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C61 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Side__BackingField = value;
        }
    }

    [Token(Token = "0x17002882")]
    public string NickName
    {
        [Token(Token = "0x6010C62")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C62 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NickName__BackingField;
        }
        [Token(Token = "0x6010C63")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C63 token=0x6010C63 RVA=0x710A20"); }
    }

    [Token(Token = "0x17002883")]
    public float Overweight
    {
        [Token(Token = "0x6010C64")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C64 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Overweight__BackingField;
        }
        [Token(Token = "0x6010C65")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C65 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Overweight__BackingField = value;
        }
    }

    [Token(Token = "0x17002884")]
    public float TransitionSpeed
    {
        [Token(Token = "0x6010C66")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C66 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransitionSpeed__BackingField;
        }
        [Token(Token = "0x6010C67")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C67 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TransitionSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17002885")]
    public bool IsHeavyBreathing
    {
        [Token(Token = "0x6010C68")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C68 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsHeavyBreathing__BackingField;
        }
        [Token(Token = "0x6010C69")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C69 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsHeavyBreathing__BackingField = value;
        }
    }

    [Token(Token = "0x17002886")]
    public float WalkOverweight
    {
        [Token(Token = "0x6010C6A")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C6A nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WalkOverweight__BackingField;
        }
        [Token(Token = "0x6010C6B")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C6B nativeRVA=0xE7E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WalkOverweight__BackingField = value;
        }
    }

    [Token(Token = "0x17002887")]
    public float SoundRadius
    {
        [Token(Token = "0x6010C6C")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C6C nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SoundRadius__BackingField;
        }
        [Token(Token = "0x6010C6D")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C6D nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SoundRadius__BackingField = value;
        }
    }

    [Token(Token = "0x17002888")]
    public bool BreathIsAudible
    {
        [Token(Token = "0x6010C6E")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C6E nativeRVA=0xBD7B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BreathIsAudible__BackingField;
        }
        [Token(Token = "0x6010C6F")]
        [Address(RVA = "0xC1C790", Offset = "0xC1B190", VA = "0x180C1C790")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C6F nativeRVA=0xC1C790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BreathIsAudible__BackingField = value;
        }
    }

    [Token(Token = "0x17002889")]
    public float MinStepSound
    {
        [Token(Token = "0x6010C70")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C70 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinStepSound__BackingField;
        }
        [Token(Token = "0x6010C71")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C71 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinStepSound__BackingField = value;
        }
    }

    [Token(Token = "0x1700288A")]
    public float BotSoundCoef
    {
        [Token(Token = "0x6010C72")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C72 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotSoundCoef__BackingField;
        }
        [Token(Token = "0x6010C73")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C73 nativeRVA=0xE16DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BotSoundCoef__BackingField = value;
        }
    }

    [Token(Token = "0x1700288B")]
    public bool HeavyVestNoBodyDamageDeflectChance
    {
        [Token(Token = "0x6010C74")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C74 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HeavyVestNoBodyDamageDeflectChance__BackingField;
        }
        [Token(Token = "0x6010C75")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C75 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HeavyVestNoBodyDamageDeflectChance__BackingField = value;
        }
    }

    [Token(Token = "0x1700288C")]
    public float WeaponDurabilityLosOnShotReduce
    {
        [Token(Token = "0x6010C76")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C76 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponDurabilityLosOnShotReduce__BackingField;
        }
        [Token(Token = "0x6010C77")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C77 nativeRVA=0xE486E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WeaponDurabilityLosOnShotReduce__BackingField = value;
        }
    }

    [Token(Token = "0x1700288D")]
    public float CovertMovementSpeed
    {
        [Token(Token = "0x6010C78")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C78 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CovertMovementSpeed__BackingField;
        }
        [Token(Token = "0x6010C79")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C79 nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CovertMovementSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x1700288E")]
    public float CovertMovementHardSurfaceReduction
    {
        [Token(Token = "0x6010C7A")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C7A nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CovertMovementHardSurfaceReduction__BackingField;
        }
        [Token(Token = "0x6010C7B")]
        [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C7B nativeRVA=0xE7E6E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CovertMovementHardSurfaceReduction__BackingField = value;
        }
    }

    [Token(Token = "0x1700288F")]
    public float CovertMovementSoftSurfaceReduction
    {
        [Token(Token = "0x6010C7C")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C7C nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CovertMovementSoftSurfaceReduction__BackingField;
        }
        [Token(Token = "0x6010C7D")]
        [Address(RVA = "0xE83490", Offset = "0xE81E90", VA = "0x180E83490")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C7D nativeRVA=0xE83490.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CovertMovementSoftSurfaceReduction__BackingField = value;
        }
    }

    [Token(Token = "0x17002890")]
    public float CovertMovementEquipment
    {
        [Token(Token = "0x6010C7E")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C7E nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CovertMovementEquipment__BackingField;
        }
        [Token(Token = "0x6010C7F")]
        [Address(RVA = "0xD99320", Offset = "0xD97D20", VA = "0x180D99320")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C7F nativeRVA=0xD99320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CovertMovementEquipment__BackingField = value;
        }
    }

    [Token(Token = "0x17002891")]
    public float AimingVolumeReduction
    {
        [Token(Token = "0x6010C80")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C80 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AimingVolumeReduction__BackingField;
        }
        [Token(Token = "0x6010C81")]
        [Address(RVA = "0xE7E6F0", Offset = "0xE7D0F0", VA = "0x180E7E6F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C81 nativeRVA=0xE7E6F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AimingVolumeReduction__BackingField = value;
        }
    }

    [Token(Token = "0x17002892")]
    public float PerkBushNoiseMultiplier
    {
        [Token(Token = "0x6010C82")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C82 nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PerkBushNoiseMultiplier__BackingField;
        }
        [Token(Token = "0x6010C83")]
        [Address(RVA = "0xFBB7E0", Offset = "0xFBA1E0", VA = "0x180FBB7E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C83 nativeRVA=0xFBB7E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PerkBushNoiseMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x17002893")]
    public float PerkBushSlowdownMultiplier
    {
        [Token(Token = "0x6010C84")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C84 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PerkBushSlowdownMultiplier__BackingField;
        }
        [Token(Token = "0x6010C85")]
        [Address(RVA = "0xFBB7F0", Offset = "0xFBA1F0", VA = "0x180FBB7F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C85 nativeRVA=0xFBB7F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PerkBushSlowdownMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x17002894")]
    public float PerkRunSpeedMultiplier
    {
        [Token(Token = "0x6010C86")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010C86 nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PerkRunSpeedMultiplier__BackingField;
        }
        [Token(Token = "0x6010C87")]
        [Address(RVA = "0xFBB800", Offset = "0xFBA200", VA = "0x180FBB800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010C87 nativeRVA=0xFBB800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PerkRunSpeedMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x6010C88")]
    [Address(RVA = "0xFBB810", Offset = "0xFBA210", VA = "0x180FBB810")]
    public void SetUpSpawnInfo(ObservedPlayerSpawnMessage spawnMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C88 token=0x6010C88 RVA=0xFBB810");
    }

    [Token(Token = "0x6010C89")]
    [Address(RVA = "0xFBB950", Offset = "0xFBA350", VA = "0x180FBB950")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C89 token=0x6010C89 RVA=0xFBB950");
    }

    [Token(Token = "0x6010C8A")]
    [Address(RVA = "0xFBBAD0", Offset = "0xFBA4D0", VA = "0x180FBBAD0")]
    private void ApplySkillParametersCommand(SkillsParamsCommandMessage skillsParamsCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C8A token=0x6010C8A RVA=0xFBBAD0");
    }

    [Token(Token = "0x6010C8B")]
    [Address(RVA = "0xFBBB20", Offset = "0xFBA520", VA = "0x180FBBB20")]
    private void ApplyPerkParametersCommand(PerksParamsCommandMessage perksParamsCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C8B token=0x6010C8B RVA=0xFBBB20");
    }

    [Token(Token = "0x6010C8C")]
    [Address(RVA = "0xFBBB50", Offset = "0xFBA550", VA = "0x180FBBB50")]
    private void ApplyPhysicalParametersCommand(PhysicalParametersCommandMessage physicalParametersCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C8C token=0x6010C8C RVA=0xFBBB50");
    }

    [Token(Token = "0x6010C8D")]
    [Address(RVA = "0xFBBB90", Offset = "0xFBA590", VA = "0x180FBBB90")]
    public ObservedPlayerInfoContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C8D token=0x6010C8D RVA=0xFBBB90");
    }
}
