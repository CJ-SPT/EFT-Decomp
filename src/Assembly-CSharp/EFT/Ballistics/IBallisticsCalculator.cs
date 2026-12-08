// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x200363D")]
public interface IBallisticsCalculator
{
    [Token(Token = "0x17003673")]
    int ActiveShotsCount
    {
        [Token(Token = "0x6014C8E")]
        get;
    }

    [Token(Token = "0x17003674")]
    BallisticCollider DefaultHitBody
    {
        [Token(Token = "0x6014C91")]
        get;
    }

    [Token(Token = "0x6014C89")]
    Shot Shoot(
        Ammo ammo,
        Vector3 shotPosition,
        Vector3 shotDirection,
        Vector3 abc,
        int playerRaidId,
        Item item,
        float speedFactor,
        int fragmentIndex
    );

    [Token(Token = "0x6014C8A")]
    void ShotMultiProjectileShot(
        Ammo ammo,
        Vector3 shotPosition,
        Vector3 shotDirection,
        float speedFactor,
        List<Shot> preAllocatedShots,
        Vector3 abc,
        int playerRaidId,
        Item item
    );

    [Token(Token = "0x6014C8B")]
    Shot Shoot(
        Ammo ammo,
        Vector3 shotPosition,
        Vector3 shotDirection,
        int fireIndex,
        int playerRaidId,
        Item item,
        float speedFactor,
        int fragmentIndex
    );

    [Token(Token = "0x6014C8C")]
    Shot Shoot(
        Ammo ammo,
        Vector3 shotPosition,
        Vector3 shotDirection,
        int playerRaidId,
        Item item,
        float speedFactor,
        int fragmentIndex,
        Transform ammoPrefab,
        bool needReturnToPool
    );

    [Token(Token = "0x6014C8D")]
    void ManualUpdate(float deltaTime);

    [Token(Token = "0x6014C8F")]
    Shot GetActiveShot(int shotsIndex);

    [Token(Token = "0x6014C90")]
    void ClearShots();
}
