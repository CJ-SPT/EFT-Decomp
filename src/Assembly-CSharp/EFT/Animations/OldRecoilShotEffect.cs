// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Animations.Recoil;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
[Token(Token = "0x2002994")]
public class OldRecoilShotEffect : IRecoilShotEffect
{
    [Token(Token = "0x400E52C")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Влияние внешних пассивных еффектов смещения, напр Эффект Дыхания")]
    public bool UseOffset;

    [Token(Token = "0x400E52D")]
    [FieldOffset(Offset = "0x11")]
    [Tooltip("Задействовать отдачу")]
    public bool RecoilEffectOn;

    [Token(Token = "0x400E52E")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Настройки влияния на оси вращения смещения во время выстрела, здесь можно усилить ослабить кажду ось.")]
    public ShotEffector.RecoilShotVal[] ShotRecoilProcessValues;

    [Token(Token = "0x400E52F")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Базовый расброс силы вращения, все расчеты ведутся от нее")]
    public Vector2 BasicRecoilRotationStrength;

    [Token(Token = "0x400E530")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Базовый расброс силы смещения позиции, все расчеты ведутся от нее")]
    public Vector2 BasicRecoilPositionStrength;

    [Token(Token = "0x400E531")]
    [FieldOffset(Offset = "0x30")]
    public OldRotationRecoilProcess HandRotationRecoil;

    [Token(Token = "0x400E532")]
    [FieldOffset(Offset = "0x38")]
    public RecoilProcessBase HandPositionRecoil;

    [Token(Token = "0x400E533")]
    [FieldOffset(Offset = "0x40")]
    public RecoilProcessBase CameraRotationRecoil;

    [Token(Token = "0x400E534")]
    [FieldOffset(Offset = "0x48")]
    public WeaponRecoil WeaponRecoil;

    [Token(Token = "0x400E535")]
    [FieldOffset(Offset = "0x50")]
    [HideInInspector]
    public Vector2 BasicPlayerRecoilRotationStrength;

    [Token(Token = "0x400E536")]
    [FieldOffset(Offset = "0x58")]
    [HideInInspector]
    public Vector2 BasicPlayerRecoilPositionStrength;

    [Token(Token = "0x400E537")]
    [FieldOffset(Offset = "0x60")]
    [HideInInspector]
    public Vector2 BasicPlayerRecoilDegreeRange;

    [Token(Token = "0x400E538")]
    [FieldOffset(Offset = "0x68")]
    [HideInInspector]
    public Vector3 RecoilDirection;

    [Token(Token = "0x400E539")]
    [FieldOffset(Offset = "0x74")]
    [HideInInspector]
    public Vector2 BasicRecoilRadian;

    [Token(Token = "0x400E53A")]
    [FieldOffset(Offset = "0x7C")]
    [HideInInspector]
    public Vector3 IntensitySeparateFactors;

    [Token(Token = "0x400E53B")]
    [FieldOffset(Offset = "0x88")]
    [HideInInspector]
    public Vector2 OverheatBarrelMove;

    [Token(Token = "0x400E53C")]
    [FieldOffset(Offset = "0x90")]
    [HideInInspector]
    public float BarrelMoveMult;

    [Token(Token = "0x400E53D")]
    [FieldOffset(Offset = "0x98")]
    private Player.FirearmController _firearmController;

    [Token(Token = "0x1700271C")]
    public RotationRecoilProcessBase HandRotationRecoilEffect
    {
        [Token(Token = "0x6010297")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010297 token=0x6010297 RVA=0x78C440"); }
    }

    [Token(Token = "0x1700271D")]
    public RecoilProcessBase HandPositionRecoilEffect
    {
        [Token(Token = "0x6010298")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "5")]
        get
        {
            // Reimplemented token=0x06010298 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HandPositionRecoil;
        }
    }

    [Token(Token = "0x1700271E")]
    public RecoilProcessBase CameraRotationRecoilEffect
    {
        [Token(Token = "0x6010299")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06010299 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CameraRotationRecoil;
        }
    }

    [Token(Token = "0x1700271F")]
    public WeaponRecoil WeaponRecoilEffect
    {
        [Token(Token = "0x601029A")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "7")]
        get
        {
            // Reimplemented token=0x0601029A nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponRecoil;
        }
    }

    [Token(Token = "0x17002720")]
    public ShotEffector.RecoilShotVal[] RecoilProcessValues
    {
        [Token(Token = "0x601029B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "16")]
        get
        {
            // Reimplemented token=0x0601029B nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShotRecoilProcessValues;
        }
        [Token(Token = "0x601029C")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "17")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601029C token=0x601029C RVA=0x759C30"); }
    }

    [Token(Token = "0x17002721")]
    public Vector2 RecoilRotationStrength
    {
        [Token(Token = "0x601029D")]
        [Address(RVA = "0xEE3F90", Offset = "0xEE2990", VA = "0x180EE3F90", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601029D token=0x601029D RVA=0xEE3F90"); }
        [Token(Token = "0x601029E")]
        [Address(RVA = "0xEE3FB0", Offset = "0xEE29B0", VA = "0x180EE3FB0", Slot = "11")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601029E token=0x601029E RVA=0xEE3FB0"); }
    }

    [Token(Token = "0x17002722")]
    public Vector3 SeparateIntensityFactors
    {
        [Token(Token = "0x601029F")]
        [Address(RVA = "0xEE3FC0", Offset = "0xEE29C0", VA = "0x180EE3FC0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601029F token=0x601029F RVA=0xEE3FC0"); }
        [Token(Token = "0x60102A0")]
        [Address(RVA = "0xEE3FE0", Offset = "0xEE29E0", VA = "0x180EE3FE0", Slot = "9")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A0 token=0x60102A0 RVA=0xEE3FE0"); }
    }

    [Token(Token = "0x17002723")]
    public Vector2 DegreeRecoil
    {
        [Token(Token = "0x60102A1")]
        [Address(RVA = "0xE17240", Offset = "0xE15C40", VA = "0x180E17240", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A1 token=0x60102A1 RVA=0xE17240"); }
        [Token(Token = "0x60102A2")]
        [Address(RVA = "0xEE4000", Offset = "0xEE2A00", VA = "0x180EE4000", Slot = "13")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A2 token=0x60102A2 RVA=0xEE4000"); }
    }

    [Token(Token = "0x17002724")]
    public Vector2 RecoilRadian
    {
        [Token(Token = "0x60102A3")]
        [Address(RVA = "0xEE4010", Offset = "0xEE2A10", VA = "0x180EE4010", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A3 token=0x60102A3 RVA=0xEE4010"); }
        [Token(Token = "0x60102A4")]
        [Address(RVA = "0xEE4030", Offset = "0xEE2A30", VA = "0x180EE4030", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A4 token=0x60102A4 RVA=0xEE4030"); }
    }

    [Token(Token = "0x60102A5")]
    [Address(RVA = "0xEE4040", Offset = "0xEE2A40", VA = "0x180EE4040", Slot = "18")]
    public void FixedUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A5 token=0x60102A5 RVA=0xEE4040");
    }

    [Token(Token = "0x60102A6")]
    [Address(RVA = "0xEE40D0", Offset = "0xEE2AD0", VA = "0x180EE40D0", Slot = "19")]
    public void AddRecoilForce(float incomingForce)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A6 token=0x60102A6 RVA=0xEE40D0");
    }

    [Token(Token = "0x60102A7")]
    [Address(RVA = "0xEE42C0", Offset = "0xEE2CC0", VA = "0x180EE42C0", Slot = "20")]
    public void CalculateBaseRecoilParameters(
        float recoilSuspensionY,
        float weaponRecoilAngle,
        float weaponRecoilDispersion,
        List<ShotsGroupSettings> shotsGroupSettingsList
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A7 token=0x60102A7 RVA=0xEE42C0");
    }

    [Token(Token = "0x60102A8")]
    [Address(RVA = "0xEE4350", Offset = "0xEE2D50", VA = "0x180EE4350", Slot = "21")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A8 token=0x60102A8 RVA=0xEE4350");
    }

    [Token(Token = "0x60102A9")]
    [Address(RVA = "0xEE44C0", Offset = "0xEE2EC0", VA = "0x180EE44C0")]
    public float ConvertFromTaxanomy(float f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102A9 token=0x60102A9 RVA=0xEE44C0");
    }

    [Token(Token = "0x60102AA")]
    [Address(RVA = "0xEE44D0", Offset = "0xEE2ED0", VA = "0x180EE44D0", Slot = "22")]
    public Vector3 GetHandRotationRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102AA token=0x60102AA RVA=0xEE44D0");
    }

    [Token(Token = "0x60102AB")]
    [Address(RVA = "0xEE4520", Offset = "0xEE2F20", VA = "0x180EE4520", Slot = "23")]
    public Vector3 GetHandPositionRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102AB token=0x60102AB RVA=0xEE4520");
    }

    [Token(Token = "0x60102AC")]
    [Address(RVA = "0xEE4570", Offset = "0xEE2F70", VA = "0x180EE4570", Slot = "24")]
    public Vector3 GetCameraRotationRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102AC token=0x60102AC RVA=0xEE4570");
    }

    [Token(Token = "0x60102AD")]
    [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0")]
    public Vector3 GetWeaponRotationRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102AD token=0x60102AD RVA=0x6E30E0");
    }

    [Token(Token = "0x60102AE")]
    [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0")]
    public Vector3 GetWeaponPositionRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102AE token=0x60102AE RVA=0x6E30E0");
    }

    [Token(Token = "0x60102AF")]
    [Address(RVA = "0xEE45C0", Offset = "0xEE2FC0", VA = "0x180EE45C0")]
    public OldRecoilShotEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102AF token=0x60102AF RVA=0xEE45C0");
    }
}
