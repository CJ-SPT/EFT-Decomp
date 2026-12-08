// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Animations.Recoil;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations.NewRecoil;

[Serializable]
[Token(Token = "0x20029A9")]
public class NewRecoilShotEffect : IRecoilShotEffect
{
    [Token(Token = "0x400E66F")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Влияние внешних пассивных еффектов смещения, напр Эффект Дыхания")]
    public bool UseOffset;

    [Token(Token = "0x400E670")]
    [FieldOffset(Offset = "0x11")]
    [Tooltip("Задействовать отдачу")]
    public bool RecoilEffectOn;

    [Token(Token = "0x400E671")]
    [FieldOffset(Offset = "0x12")]
    public bool ProgressPowerOn;

    [Token(Token = "0x400E672")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("С какого выстрела по счету начинаеться прогрессирование силы выстрела до полной")]
    public int ProgressPowerShot;

    [Token(Token = "0x400E673")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Мультипликатор  входящих параметров разброса вращения")]
    public float IncomingRotationStrengthMultiplier;

    [Token(Token = "0x400E674")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Настройки влияния на оси вращения смещения во время выстрела, здесь можно усилить ослабить кажду ось.")]
    public ShotEffector.RecoilShotVal[] ShotRecoilProcessValues;

    [Token(Token = "0x400E675")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip(
        "Настройки групп выстрелов, если один и тот же выстрел попадает в разные группы, то значения из этих групп суммируются при расчетах. Приходит из таксы"
    )]
    public List<ShotsGroupSettings> ShotsGroupsSettings;

    [Token(Token = "0x400E676")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Базовый расброс силы вращения, все расчеты ведутся от нее")]
    public Vector2 BasicRecoilRotationStrengthRange;

    [Token(Token = "0x400E677")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Базовый расброс силы смещения позиции, все расчеты ведутся от нее")]
    public Vector2 BasicRecoilPositionStrengthRange;

    [Token(Token = "0x400E678")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Номер выстрела стабилизации во время автоматического огня")]
    public int RecoilStableShotIndex;

    [Token(Token = "0x400E679")]
    [FieldOffset(Offset = "0x48")]
    public NewRotationRecoilProcess HandRotationRecoil;

    [Token(Token = "0x400E67A")]
    [FieldOffset(Offset = "0x50")]
    public RecoilProcessBase HandPositionRecoil;

    [Token(Token = "0x400E67B")]
    [FieldOffset(Offset = "0x58")]
    public RecoilProcessBase CameraRotationRecoil;

    [Token(Token = "0x400E67C")]
    [FieldOffset(Offset = "0x60")]
    public WeaponRecoil WeaponRecoil;

    [Token(Token = "0x400E67D")]
    [FieldOffset(Offset = "0x68")]
    [HideInInspector]
    public Vector2 BasicPlayerRecoilRotationStrength;

    [Token(Token = "0x400E67E")]
    [FieldOffset(Offset = "0x70")]
    [HideInInspector]
    public Vector2 BasicPlayerRecoilPositionStrength;

    [Token(Token = "0x400E67F")]
    [FieldOffset(Offset = "0x78")]
    [HideInInspector]
    public Vector2 BasicPlayerRecoilDegreeRange;

    [Token(Token = "0x400E680")]
    [FieldOffset(Offset = "0x80")]
    [HideInInspector]
    public Vector3 RecoilDirection;

    [Token(Token = "0x400E681")]
    [FieldOffset(Offset = "0x8C")]
    [HideInInspector]
    public Vector2 BasicRecoilRadian;

    [Token(Token = "0x400E682")]
    [FieldOffset(Offset = "0x94")]
    [HideInInspector]
    public Vector3 IntensitySeparateFactors;

    [Token(Token = "0x400E683")]
    [FieldOffset(Offset = "0xA0")]
    [HideInInspector]
    public Vector2 OverheatBarrelMove;

    [Token(Token = "0x400E684")]
    [FieldOffset(Offset = "0xA8")]
    [HideInInspector]
    public float BarrelMoveMult;

    [Token(Token = "0x400E685")]
    [FieldOffset(Offset = "0xB0")]
    private Player.FirearmController _firearmController;

    [Token(Token = "0x400E686")]
    [FieldOffset(Offset = "0xB8")]
    private int _autoFireShotIndex;

    [Token(Token = "0x400E687")]
    [FieldOffset(Offset = "0xBC")]
    private bool _autoFireOn;

    [Token(Token = "0x17002756")]
    public RotationRecoilProcessBase HandRotationRecoilEffect
    {
        [Token(Token = "0x601039F")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601039F token=0x601039F RVA=0x718780"); }
    }

    [Token(Token = "0x17002757")]
    public RecoilProcessBase HandPositionRecoilEffect
    {
        [Token(Token = "0x60103A0")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "5")]
        get
        {
            // Reimplemented token=0x060103A0 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HandPositionRecoil;
        }
    }

    [Token(Token = "0x17002758")]
    public RecoilProcessBase CameraRotationRecoilEffect
    {
        [Token(Token = "0x60103A1")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "6")]
        get
        {
            // Reimplemented token=0x060103A1 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CameraRotationRecoil;
        }
    }

    [Token(Token = "0x17002759")]
    public WeaponRecoil WeaponRecoilEffect
    {
        [Token(Token = "0x60103A2")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "7")]
        get
        {
            // Reimplemented token=0x060103A2 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponRecoil;
        }
    }

    [Token(Token = "0x1700275A")]
    public ShotEffector.RecoilShotVal[] RecoilProcessValues
    {
        [Token(Token = "0x60103A3")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "16")]
        get
        {
            // Reimplemented token=0x060103A3 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShotRecoilProcessValues;
        }
        [Token(Token = "0x60103A4")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "17")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103A4 token=0x60103A4 RVA=0x710A20"); }
    }

    [Token(Token = "0x1700275B")]
    public Vector2 RecoilRotationStrength
    {
        [Token(Token = "0x60103A5")]
        [Address(RVA = "0xF03D50", Offset = "0xF02750", VA = "0x180F03D50", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103A5 token=0x60103A5 RVA=0xF03D50"); }
        [Token(Token = "0x60103A6")]
        [Address(RVA = "0xF03D70", Offset = "0xF02770", VA = "0x180F03D70", Slot = "11")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103A6 token=0x60103A6 RVA=0xF03D70"); }
    }

    [Token(Token = "0x1700275C")]
    public Vector3 SeparateIntensityFactors
    {
        [Token(Token = "0x60103A7")]
        [Address(RVA = "0xF03D80", Offset = "0xF02780", VA = "0x180F03D80", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103A7 token=0x60103A7 RVA=0xF03D80"); }
        [Token(Token = "0x60103A8")]
        [Address(RVA = "0xF03DA0", Offset = "0xF027A0", VA = "0x180F03DA0", Slot = "9")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103A8 token=0x60103A8 RVA=0xF03DA0"); }
    }

    [Token(Token = "0x1700275D")]
    public Vector2 DegreeRecoil
    {
        [Token(Token = "0x60103A9")]
        [Address(RVA = "0xF03DC0", Offset = "0xF027C0", VA = "0x180F03DC0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103A9 token=0x60103A9 RVA=0xF03DC0"); }
        [Token(Token = "0x60103AA")]
        [Address(RVA = "0xE50250", Offset = "0xE4EC50", VA = "0x180E50250", Slot = "13")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103AA token=0x60103AA RVA=0xE50250"); }
    }

    [Token(Token = "0x1700275E")]
    public Vector2 RecoilRadian
    {
        [Token(Token = "0x60103AB")]
        [Address(RVA = "0xF03DE0", Offset = "0xF027E0", VA = "0x180F03DE0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103AB token=0x60103AB RVA=0xF03DE0"); }
        [Token(Token = "0x60103AC")]
        [Address(RVA = "0xF03E00", Offset = "0xF02800", VA = "0x180F03E00", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103AC token=0x60103AC RVA=0xF03E00"); }
    }

    [Token(Token = "0x60103AD")]
    [Address(RVA = "0xF03E10", Offset = "0xF02810", VA = "0x180F03E10", Slot = "18")]
    public void FixedUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103AD token=0x60103AD RVA=0xF03E10");
    }

    [Token(Token = "0x60103AE")]
    [Address(RVA = "0xF040E0", Offset = "0xF02AE0", VA = "0x180F040E0", Slot = "19")]
    public void AddRecoilForce(float incomingForce)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103AE token=0x60103AE RVA=0xF040E0");
    }

    [Token(Token = "0x60103AF")]
    [Address(RVA = "0xF043D0", Offset = "0xF02DD0", VA = "0x180F043D0")]
    private float GetMultiplierByShotIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103AF token=0x60103AF RVA=0xF043D0");
    }

    [Token(Token = "0x60103B0")]
    [Address(RVA = "0xF04420", Offset = "0xF02E20", VA = "0x180F04420")]
    private void CalculateRecoilDirection(Vector2 finalRecoilRadian, float rotationRecoilPower, float positionRecoilPower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B0 token=0x60103B0 RVA=0xF04420");
    }

    [Token(Token = "0x60103B1")]
    [Address(RVA = "0xF04570", Offset = "0xF02F70", VA = "0x180F04570")]
    private void CalculateShotRecoilPower(float incomingForce, out float rotationRecoilPower, out float positionRecoilPower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B1 token=0x60103B1 RVA=0xF04570");
    }

    [Token(Token = "0x60103B2")]
    [Address(RVA = "0xF04890", Offset = "0xF03290", VA = "0x180F04890")]
    private void CalculateShotRecoilRadian(out Vector2 recoilRadian)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B2 token=0x60103B2 RVA=0xF04890");
    }

    [Token(Token = "0x60103B3")]
    [Address(RVA = "0xF04B30", Offset = "0xF03530", VA = "0x180F04B30", Slot = "20")]
    public void CalculateBaseRecoilParameters(
        float recoilSuspensionY,
        float weaponRecoilAngle,
        float weaponRecoilDispersion,
        List<ShotsGroupSettings> shotsGroupSettingsList
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B3 token=0x60103B3 RVA=0xF04B30");
    }

    [Token(Token = "0x60103B4")]
    [Address(RVA = "0xF04C20", Offset = "0xF03620", VA = "0x180F04C20", Slot = "21")]
    public void RecalculateRecoilParamsOnChangeWeapon(
        WeaponTemplate template,
        GlobalConfiguration.AimingConfiguration AimingConfig,
        Player.FirearmController firearmController,
        float recoilSuppressionX,
        float recoilSuppressionY,
        float recoilSuppressionFactor,
        float modsFactorRecoil
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B4 token=0x60103B4 RVA=0xF04C20");
    }

    [Token(Token = "0x60103B5")]
    [Address(RVA = "0xF05010", Offset = "0xF03A10", VA = "0x180F05010")]
    private void SetUseOffsetToRecoilProcesses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B5 token=0x60103B5 RVA=0xF05010");
    }

    [Token(Token = "0x60103B6")]
    [Address(RVA = "0xF05050", Offset = "0xF03A50", VA = "0x180F05050")]
    private void CheckAutoFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B6 token=0x60103B6 RVA=0xF05050");
    }

    [Token(Token = "0x60103B7")]
    [Address(RVA = "0xF051B0", Offset = "0xF03BB0", VA = "0x180F051B0", Slot = "22")]
    public Vector3 GetHandRotationRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B7 token=0x60103B7 RVA=0xF051B0");
    }

    [Token(Token = "0x60103B8")]
    [Address(RVA = "0xF05200", Offset = "0xF03C00", VA = "0x180F05200", Slot = "23")]
    public Vector3 GetHandPositionRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B8 token=0x60103B8 RVA=0xF05200");
    }

    [Token(Token = "0x60103B9")]
    [Address(RVA = "0xF05250", Offset = "0xF03C50", VA = "0x180F05250", Slot = "24")]
    public Vector3 GetCameraRotationRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103B9 token=0x60103B9 RVA=0xF05250");
    }

    [Token(Token = "0x60103BA")]
    [Address(RVA = "0xF052A0", Offset = "0xF03CA0", VA = "0x180F052A0")]
    public NewRecoilShotEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103BA token=0x60103BA RVA=0xF052A0");
    }
}
