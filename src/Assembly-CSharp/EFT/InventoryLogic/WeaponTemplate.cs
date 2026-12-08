// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F6C")]
public class WeaponTemplate : CompoundItemTemplate, IRepairableComponentTemplate, IFoldableComponentTemplate, IFireModeComponentTemplate
{
    [Token(Token = "0x400F9A2")]
    public const int SINGLE_FIRE_RATE_DEFAULT = 240;

    [Token(Token = "0x400F9A3")]
    public const bool CAN_QUEUE_SECOND_SHOT_DEFAULT = true;

    [Token(Token = "0x400F9A4")]
    [FieldOffset(Offset = "0x170")]
    public Weapon.EReloadMode ReloadMode;

    [Token(Token = "0x400F9A5")]
    [FieldOffset(Offset = "0x178")]
    public string weapClass;

    [Token(Token = "0x400F9A6")]
    [FieldOffset(Offset = "0x180")]
    public string weapUseType;

    [Token(Token = "0x400F9A7")]
    [FieldOffset(Offset = "0x188")]
    public string ammoCaliber;

    [Token(Token = "0x400F9A8")]
    [FieldOffset(Offset = "0x190")]
    public bool AdjustCollimatorsToTrajectory;

    [Token(Token = "0x400F9A9")]
    [FieldOffset(Offset = "0x198")]
    public object[] weapAmmoTypes;

    [Token(Token = "0x400F9AA")]
    [FieldOffset(Offset = "0x1A0")]
    public float Durability;

    [Token(Token = "0x400F9AB")]
    [FieldOffset(Offset = "0x1A4")]
    public float MaxDurability;

    [Token(Token = "0x400F9AC")]
    [FieldOffset(Offset = "0x1A8")]
    public float RepairComplexity;

    [Token(Token = "0x400F9AD")]
    [FieldOffset(Offset = "0x1AC")]
    public float OperatingResource;

    [Token(Token = "0x400F9AE")]
    [FieldOffset(Offset = "0x1B0")]
    public float RecoilCategoryMultiplierHandRotation;

    [Token(Token = "0x400F9AF")]
    [FieldOffset(Offset = "0x1B4")]
    public float RecoilReturnSpeedHandRotation;

    [Token(Token = "0x400F9B0")]
    [FieldOffset(Offset = "0x1B8")]
    public float RecoilDampingHandRotation;

    [Token(Token = "0x400F9B1")]
    [FieldOffset(Offset = "0x1BC")]
    public float RecoilCamera;

    [Token(Token = "0x400F9B2")]
    [FieldOffset(Offset = "0x1C0")]
    public int RecoilStableIndexShot;

    [Token(Token = "0x400F9B3")]
    [FieldOffset(Offset = "0x1C4")]
    public float RecoilForceBack;

    [Token(Token = "0x400F9B4")]
    [FieldOffset(Offset = "0x1C8")]
    public float RecoilForceUp;

    [Token(Token = "0x400F9B5")]
    [FieldOffset(Offset = "0x1CC")]
    public int RecolDispersion;

    [Token(Token = "0x400F9B6")]
    [FieldOffset(Offset = "0x1D0")]
    public float RecoilPosZMult;

    [Token(Token = "0x400F9B7")]
    [FieldOffset(Offset = "0x1D4")]
    public float RecoilReturnPathDampingHandRotation;

    [Token(Token = "0x400F9B8")]
    [FieldOffset(Offset = "0x1D8")]
    public float RecoilReturnPathOffsetHandRotation;

    [Token(Token = "0x400F9B9")]
    [FieldOffset(Offset = "0x1DC")]
    public int RecoilAngle;

    [Token(Token = "0x400F9BA")]
    [FieldOffset(Offset = "0x1E0")]
    public float RecoilStableAngleIncreaseStep;

    [Token(Token = "0x400F9BB")]
    [FieldOffset(Offset = "0x1E4")]
    public Vector3 ProgressRecoilAngleOnStable;

    [Token(Token = "0x400F9BC")]
    [FieldOffset(Offset = "0x1F0")]
    public Vector3 RecoilCenter;

    [Token(Token = "0x400F9BD")]
    [FieldOffset(Offset = "0x1FC")]
    public Vector2 PostRecoilVerticalRangeHandRotation;

    [Token(Token = "0x400F9BE")]
    [FieldOffset(Offset = "0x204")]
    public Vector2 PostRecoilHorizontalRangeHandRotation;

    [Token(Token = "0x400F9BF")]
    [FieldOffset(Offset = "0x20C")]
    public Vector2 CameraToWeaponAngleSpeedRange;

    [Token(Token = "0x400F9C0")]
    [FieldOffset(Offset = "0x214")]
    public float CameraToWeaponAngleStep;

    [Token(Token = "0x400F9C1")]
    [FieldOffset(Offset = "0x218")]
    public ShotsGroupSettings[] ShotsGroupSettings;

    [Token(Token = "0x400F9C2")]
    [FieldOffset(Offset = "0x220")]
    public float CameraSnap;

    [Token(Token = "0x400F9C3")]
    [FieldOffset(Offset = "0x224")]
    public Vector3 MountingPosition;

    [Token(Token = "0x400F9C4")]
    [FieldOffset(Offset = "0x230")]
    public float MountVerticalRecoilMultiplier;

    [Token(Token = "0x400F9C5")]
    [FieldOffset(Offset = "0x234")]
    public float MountHorizontalRecoilMultiplier;

    [Token(Token = "0x400F9C6")]
    [FieldOffset(Offset = "0x238")]
    public float MountReturnSpeedHandMultiplier;

    [Token(Token = "0x400F9C7")]
    [FieldOffset(Offset = "0x23C")]
    public float MountCameraSnapMultiplier;

    [Token(Token = "0x400F9C8")]
    [FieldOffset(Offset = "0x240")]
    public bool ResetAfterShot;

    [Token(Token = "0x400F9C9")]
    [FieldOffset(Offset = "0x248")]
    public WeaponRecoil WeaponRecoilSettings;

    [Token(Token = "0x400F9CA")]
    [FieldOffset(Offset = "0x250")]
    public WeaponAiming WeaponAimSettings;

    [Token(Token = "0x400F9CB")]
    [FieldOffset(Offset = "0x258")]
    public float Ergonomics;

    [Token(Token = "0x400F9CC")]
    [FieldOffset(Offset = "0x25C")]
    public float Velocity;

    [Token(Token = "0x400F9CD")]
    [FieldOffset(Offset = "0x260")]
    public int durabSpawnMin;

    [Token(Token = "0x400F9CE")]
    [FieldOffset(Offset = "0x264")]
    public int durabSpawnMax;

    [Token(Token = "0x400F9CF")]
    [FieldOffset(Offset = "0x268")]
    public bool isFastReload;

    [Token(Token = "0x400F9D0")]
    [FieldOffset(Offset = "0x269")]
    public bool isChamberLoad;

    [Token(Token = "0x400F9D1")]
    [FieldOffset(Offset = "0x26C")]
    public int ShotgunDispersion;

    [Token(Token = "0x400F9D2")]
    [FieldOffset(Offset = "0x270")]
    public int bFirerate;

    [Token(Token = "0x400F9D3")]
    [FieldOffset(Offset = "0x274")]
    public int SingleFireRate;

    [Token(Token = "0x400F9D4")]
    [FieldOffset(Offset = "0x278")]
    public bool CanQueueSecondShot;

    [Token(Token = "0x400F9D5")]
    [FieldOffset(Offset = "0x27C")]
    public int bEffDist;

    [Token(Token = "0x400F9D6")]
    [FieldOffset(Offset = "0x280")]
    public int bHearDist;

    [Token(Token = "0x400F9D7")]
    [FieldOffset(Offset = "0x284")]
    public bool isBoltCatch;

    [Token(Token = "0x400F9D8")]
    [FieldOffset(Offset = "0x288")]
    public string defMagType;

    [Token(Token = "0x400F9D9")]
    [FieldOffset(Offset = "0x290")]
    public string defAmmo;

    [Token(Token = "0x400F9DA")]
    [FieldOffset(Offset = "0x298")]
    public float AimPlane;

    [Token(Token = "0x400F9DB")]
    [FieldOffset(Offset = "0x2A0")]
    public Slot[] Chambers;

    [Token(Token = "0x400F9DC")]
    [FieldOffset(Offset = "0x2A8")]
    public float CenterOfImpact;

    [Token(Token = "0x400F9DD")]
    [FieldOffset(Offset = "0x2AC")]
    public float DoubleActionAccuracyPenalty;

    [Token(Token = "0x400F9DE")]
    [FieldOffset(Offset = "0x2B0")]
    public float DeviationMax;

    [Token(Token = "0x400F9DF")]
    [FieldOffset(Offset = "0x2B4")]
    public float DeviationCurve;

    [Token(Token = "0x400F9E0")]
    [FieldOffset(Offset = "0x2B8")]
    public bool MustBoltBeOpennedForExternalReload;

    [Token(Token = "0x400F9E1")]
    [FieldOffset(Offset = "0x2B9")]
    public bool MustBoltBeOpennedForInternalReload;

    [Token(Token = "0x400F9E2")]
    [FieldOffset(Offset = "0x2BA")]
    public bool Foldable;

    [Token(Token = "0x400F9E3")]
    [FieldOffset(Offset = "0x2BB")]
    public bool Retractable;

    [Token(Token = "0x400F9E4")]
    [FieldOffset(Offset = "0x2BC")]
    public bool BoltAction;

    [Token(Token = "0x400F9E5")]
    [FieldOffset(Offset = "0x2BD")]
    public bool ManualBoltCatch;

    [Token(Token = "0x400F9E6")]
    [FieldOffset(Offset = "0x2C0")]
    public Vector3 TacticalReloadStiffnes;

    [Token(Token = "0x400F9E7")]
    [FieldOffset(Offset = "0x2CC")]
    public float TacticalReloadFixation;

    [Token(Token = "0x400F9E8")]
    [FieldOffset(Offset = "0x2D0")]
    public Vector3 RotationCenter;

    [Token(Token = "0x400F9E9")]
    [FieldOffset(Offset = "0x2DC")]
    public Vector3 RotationCenterNoStock;

    [Token(Token = "0x400F9EA")]
    [FieldOffset(Offset = "0x2E8")]
    public int IronSightRange;

    [Token(Token = "0x400F9EB")]
    [FieldOffset(Offset = "0x2EC")]
    public float HipInnaccuracyGain;

    [Token(Token = "0x400F9EC")]
    [FieldOffset(Offset = "0x2F0")]
    public float HipAccuracyRestorationDelay;

    [Token(Token = "0x400F9ED")]
    [FieldOffset(Offset = "0x2F4")]
    public float HipAccuracyRestorationSpeed;

    [Token(Token = "0x400F9EE")]
    [FieldOffset(Offset = "0x2F8")]
    public float MountingHorizontalOutOfBreathMultiplier;

    [Token(Token = "0x400F9EF")]
    [FieldOffset(Offset = "0x2FC")]
    public float MountingVerticalOutOfBreathMultiplier;

    [Token(Token = "0x400F9F0")]
    [FieldOffset(Offset = "0x300")]
    private AmmoTemplate _defAmmoTemplate;

    [Token(Token = "0x400F9F1")]
    [FieldOffset(Offset = "0x308")]
    public bool CompactHandling;

    [Token(Token = "0x400F9F2")]
    [FieldOffset(Offset = "0x30C")]
    public float SightingRange;

    [Token(Token = "0x400F9F3")]
    [FieldOffset(Offset = "0x310")]
    public bool AllowJam;

    [Token(Token = "0x400F9F4")]
    [FieldOffset(Offset = "0x311")]
    public bool AllowFeed;

    [Token(Token = "0x400F9F5")]
    [FieldOffset(Offset = "0x312")]
    public bool AllowMisfire;

    [Token(Token = "0x400F9F6")]
    [FieldOffset(Offset = "0x313")]
    public bool AllowSlide;

    [Token(Token = "0x400F9F7")]
    [FieldOffset(Offset = "0x314")]
    public float BaseMalfunctionChance;

    [Token(Token = "0x400F9F8")]
    [FieldOffset(Offset = "0x318")]
    public float AimSensitivity;

    [Token(Token = "0x400F9F9")]
    [FieldOffset(Offset = "0x31C")]
    public float DurabilityBurnRatio;

    [Token(Token = "0x400F9FA")]
    [FieldOffset(Offset = "0x320")]
    public float HeatFactorGun;

    [Token(Token = "0x400F9FB")]
    [FieldOffset(Offset = "0x324")]
    public float CoolFactorGun;

    [Token(Token = "0x400F9FC")]
    [FieldOffset(Offset = "0x328")]
    public bool AllowOverheat;

    [Token(Token = "0x400F9FD")]
    [FieldOffset(Offset = "0x32C")]
    public float HeatFactorByShot;

    [Token(Token = "0x400F9FE")]
    [FieldOffset(Offset = "0x330")]
    public float CoolFactorGunMods;

    [Token(Token = "0x400F9FF")]
    [FieldOffset(Offset = "0x334")]
    public bool IsFlareGun;

    [Token(Token = "0x400FA00")]
    [FieldOffset(Offset = "0x335")]
    public bool IsOneoff;

    [Token(Token = "0x400FA01")]
    [FieldOffset(Offset = "0x336")]
    public bool IsGrenadeLauncher;

    [Token(Token = "0x400FA02")]
    [FieldOffset(Offset = "0x337")]
    public bool NoFiremodeOnBoltcatch;

    [Token(Token = "0x400FA03")]
    [FieldOffset(Offset = "0x338")]
    public bool IsStationaryWeapon;

    [Token(Token = "0x400FA04")]
    [FieldOffset(Offset = "0x339")]
    public bool IsBeltMachineGun;

    [Token(Token = "0x400FA05")]
    [FieldOffset(Offset = "0x33A")]
    public bool BlockLeftStance;

    [Token(Token = "0x400FA06")]
    [FieldOffset(Offset = "0x33B")]
    public bool WithAnimatorAiming;

    [Token(Token = "0x400FA07")]
    [FieldOffset(Offset = "0x33C")]
    public bool IsMountable;

    [Token(Token = "0x400FA08")]
    [FieldOffset(Offset = "0x33D")]
    public bool UseAltMountBone;

    [Token(Token = "0x400FA09")]
    [FieldOffset(Offset = "0x33E")]
    public bool CanUnloadAmmoByPlayer;

    [Token(Token = "0x400FA0A")]
    [FieldOffset(Offset = "0x340")]
    public WeaponTemplateAudioSettings AudioSettings;

    [Token(Token = "0x400FA0B")]
    [FieldOffset(Offset = "0x348")]
    public float MinRepairDegradation;

    [Token(Token = "0x400FA0C")]
    [FieldOffset(Offset = "0x34C")]
    public float MaxRepairDegradation;

    [Token(Token = "0x400FA0D")]
    [FieldOffset(Offset = "0x350")]
    public int SizeReduceRight;

    [Token(Token = "0x400FA0E")]
    [FieldOffset(Offset = "0x358")]
    public string FoldedSlot;

    [Token(Token = "0x400FA0F")]
    [FieldOffset(Offset = "0x360")]
    public Weapon.EFireMode[] weapFireType;

    [Token(Token = "0x400FA10")]
    [FieldOffset(Offset = "0x368")]
    public int BurstShotsCount;

    [Token(Token = "0x17002E3A")]
    public string MasteringLocalizationKey
    {
        [Token(Token = "0x6012207")]
        [Address(RVA = "0x10F32B0", Offset = "0x10F1CB0", VA = "0x1810F32B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012207 token=0x6012207 RVA=0x10F32B0"); }
    }

    [Token(Token = "0x17002E3B")]
    public AmmoTemplate DefAmmoTemplate
    {
        [Token(Token = "0x6012208")]
        [Address(RVA = "0x10F3300", Offset = "0x10F1D00", VA = "0x1810F3300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012208 token=0x6012208 RVA=0x10F3300"); }
    }

    [Token(Token = "0x17002E3C")]
    private int EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EDurability
    {
        [Token(Token = "0x6012209")]
        [Address(RVA = "0xF14630", Offset = "0xF13030", VA = "0x180F14630", Slot = "12")]
        get
        {
            // Reimplemented token=0x06012209 nativeRVA=0xF14630.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 100;
        }
    }

    [Token(Token = "0x17002E3D")]
    private int EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxDurability
    {
        [Token(Token = "0x601220A")]
        [Address(RVA = "0xF14630", Offset = "0xF13030", VA = "0x180F14630", Slot = "13")]
        get
        {
            // Reimplemented token=0x0601220A nativeRVA=0xF14630.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 100;
        }
    }

    [Token(Token = "0x17002E3E")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMinRepairDegradation
    {
        [Token(Token = "0x601220B")]
        [Address(RVA = "0x10F35B0", Offset = "0x10F1FB0", VA = "0x1810F35B0", Slot = "14")]
        get
        {
            // Reimplemented token=0x0601220B nativeRVA=0x10F35B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinRepairDegradation;
        }
    }

    [Token(Token = "0x17002E3F")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxRepairDegradation
    {
        [Token(Token = "0x601220C")]
        [Address(RVA = "0x10F35C0", Offset = "0x10F1FC0", VA = "0x1810F35C0", Slot = "15")]
        get
        {
            // Reimplemented token=0x0601220C nativeRVA=0x10F35C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxRepairDegradation;
        }
    }

    [Token(Token = "0x17002E40")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMinRepairKitDegradation
    {
        [Token(Token = "0x601220D")]
        [Address(RVA = "0x10F35B0", Offset = "0x10F1FB0", VA = "0x1810F35B0", Slot = "16")]
        get
        {
            // Reimplemented token=0x0601220D nativeRVA=0x10F35B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinRepairDegradation;
        }
    }

    [Token(Token = "0x17002E41")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxRepairKitDegradation
    {
        [Token(Token = "0x601220E")]
        [Address(RVA = "0x10F35C0", Offset = "0x10F1FC0", VA = "0x1810F35C0", Slot = "17")]
        get
        {
            // Reimplemented token=0x0601220E nativeRVA=0x10F35C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxRepairDegradation;
        }
    }

    [Token(Token = "0x17002E42")]
    private int EFT_002EInventoryLogic_002EIFoldableComponentTemplate_002ESizeReduceRight
    {
        [Token(Token = "0x601220F")]
        [Address(RVA = "0x10F35D0", Offset = "0x10F1FD0", VA = "0x1810F35D0", Slot = "19")]
        get
        {
            // Reimplemented token=0x0601220F nativeRVA=0x10F35D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SizeReduceRight;
        }
    }

    [Token(Token = "0x17002E43")]
    private string EFT_002EInventoryLogic_002EIFoldableComponentTemplate_002EFoldedSlot
    {
        [Token(Token = "0x6012210")]
        [Address(RVA = "0x80B180", Offset = "0x809B80", VA = "0x18080B180", Slot = "18")]
        get
        {
            // Reimplemented token=0x06012210 nativeRVA=0x80B180.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FoldedSlot;
        }
    }

    [Token(Token = "0x17002E44")]
    private Weapon.EFireMode[] EFT_002EInventoryLogic_002EIFireModeComponentTemplate_002EAvailablEFireModes
    {
        [Token(Token = "0x6012211")]
        [Address(RVA = "0x80B1F0", Offset = "0x809BF0", VA = "0x18080B1F0", Slot = "20")]
        get
        {
            // Reimplemented token=0x06012211 nativeRVA=0x80B1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.weapFireType;
        }
    }

    [Token(Token = "0x17002E45")]
    private int EFT_002EInventoryLogic_002EIFireModeComponentTemplate_002EBurstShotsCount
    {
        [Token(Token = "0x6012212")]
        [Address(RVA = "0x10F35E0", Offset = "0x10F1FE0", VA = "0x1810F35E0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06012212 nativeRVA=0x10F35E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BurstShotsCount;
        }
    }

    [Token(Token = "0x6012213")]
    [Address(RVA = "0x10F35F0", Offset = "0x10F1FF0", VA = "0x1810F35F0")]
    public WeaponTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012213 token=0x6012213 RVA=0x10F35F0");
    }
}
