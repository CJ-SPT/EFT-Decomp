// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000607")]
public interface IBotAiming
{
    [Token(Token = "0x1700079D")]
    Vector3 EndTargetPoint
    {
        [Token(Token = "0x6002E3A")]
        get;
    }

    [Token(Token = "0x1700079E")]
    bool IsReady
    {
        [Token(Token = "0x6002E3B")]
        get;
    }

    [Token(Token = "0x1700079F")]
    bool AlwaysTurnOnLight
    {
        [Token(Token = "0x6002E3C")]
        get;
    }

    [Token(Token = "0x170007A0")]
    Vector3 RealTargetPoint
    {
        [Token(Token = "0x6002E3D")]
        get;
    }

    [Token(Token = "0x170007A1")]
    float LastDist2Target
    {
        [Token(Token = "0x6002E3E")]
        get;
    }

    [Token(Token = "0x170007A2")]
    bool HardAim
    {
        [Token(Token = "0x6002E3F")]
        get;
    }

    [Token(Token = "0x14000067")]
    event Action<Vector3> OnSettingsTarget;

    [Token(Token = "0x6002E40")]
    void LoseTarget();

    [Token(Token = "0x6002E41")]
    void SetTarget(BotAimTarget trg);

    [Token(Token = "0x6002E42")]
    void SetNextAimingDelay(float nextAimingDelay);

    [Token(Token = "0x6002E43")]
    void TriggerPressedDone();

    [Token(Token = "0x6002E44")]
    void ShootDone(Weapon weapon);

    [Token(Token = "0x6002E45")]
    void NodeUpdate();

    [Token(Token = "0x6002E46")]
    void Activate();

    [Token(Token = "0x6002E47")]
    void GetHit(DamageInfo damageInfo);

    [Token(Token = "0x6002E48")]
    void DrawGizmosSelected();

    [Token(Token = "0x6002E49")]
    void ManualUpdate();

    [Token(Token = "0x6002E4A")]
    void RotateX(float angToRotate);

    [Token(Token = "0x6002E4B")]
    void RotateY(float deltaAngle);

    [Token(Token = "0x6002E4C")]
    void SetWeapon(Weapon weapon);

    [Token(Token = "0x6002E4D")]
    void SetTracers(bool isTracers);

    [Token(Token = "0x6002E4E")]
    void Move(float delta = 0f);

    [Token(Token = "0x6002E4F")]
    void NextShotMiss(int missCount);

    [Token(Token = "0x6002E50")]
    void OnDrawGizmos();

    [Token(Token = "0x6002E51")]
    void DebugDraw();

    [Token(Token = "0x6002E52")]
    void Dispose();
}
