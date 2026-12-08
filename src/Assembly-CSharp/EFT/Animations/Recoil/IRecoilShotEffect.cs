// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations.Recoil;

[Token(Token = "0x20029AA")]
public interface IRecoilShotEffect
{
    [Token(Token = "0x1700275F")]
    RotationRecoilProcessBase HandRotationRecoilEffect
    {
        [Token(Token = "0x60103BB")]
        get;
    }

    [Token(Token = "0x17002760")]
    RecoilProcessBase HandPositionRecoilEffect
    {
        [Token(Token = "0x60103BC")]
        get;
    }

    [Token(Token = "0x17002761")]
    RecoilProcessBase CameraRotationRecoilEffect
    {
        [Token(Token = "0x60103BD")]
        get;
    }

    [Token(Token = "0x17002762")]
    WeaponRecoil WeaponRecoilEffect
    {
        [Token(Token = "0x60103BE")]
        get;
    }

    [Token(Token = "0x17002763")]
    Vector3 SeparateIntensityFactors
    {
        [Token(Token = "0x60103BF")]
        get;
        [Token(Token = "0x60103C0")]
        set;
    }

    [Token(Token = "0x17002764")]
    Vector2 RecoilRotationStrength
    {
        [Token(Token = "0x60103C1")]
        get;
        [Token(Token = "0x60103C2")]
        set;
    }

    [Token(Token = "0x17002765")]
    Vector2 DegreeRecoil
    {
        [Token(Token = "0x60103C3")]
        get;
        [Token(Token = "0x60103C4")]
        set;
    }

    [Token(Token = "0x17002766")]
    Vector2 RecoilRadian
    {
        [Token(Token = "0x60103C5")]
        get;
        [Token(Token = "0x60103C6")]
        set;
    }

    [Token(Token = "0x17002767")]
    ShotEffector.RecoilShotVal[] RecoilProcessValues
    {
        [Token(Token = "0x60103C7")]
        get;
        [Token(Token = "0x60103C8")]
        set;
    }

    [Token(Token = "0x60103C9")]
    void FixedUpdate(float deltaTime);

    [Token(Token = "0x60103CA")]
    void AddRecoilForce(float incomingForce);

    [Token(Token = "0x60103CB")]
    void CalculateBaseRecoilParameters(
        float recoilSuspensionY,
        float weaponRecoilAngle,
        float weaponRecoilDispersion,
        List<ShotsGroupSettings> shotsGroupSettingsList
    );

    [Token(Token = "0x60103CC")]
    void RecalculateRecoilParamsOnChangeWeapon(
        WeaponTemplate template,
        GlobalConfiguration.AimingConfiguration AimingConfig,
        Player.FirearmController firearmController,
        float recoilSuppressionX,
        float recoilSuppressionY,
        float recoilSuppressionFactor,
        float modsFactorRecoil
    );

    [Token(Token = "0x60103CD")]
    Vector3 GetHandRotationRecoil();

    [Token(Token = "0x60103CE")]
    Vector3 GetHandPositionRecoil();

    [Token(Token = "0x60103CF")]
    Vector3 GetCameraRotationRecoil();
}
