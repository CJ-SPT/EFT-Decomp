// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.Ballistics;
using EFT.Character;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001736")]
public interface IObserverToPlayerBridge
{
    [Token(Token = "0x170016BE")]
    string Nickname
    {
        [Token(Token = "0x600978E")]
        get;
    }

    [Token(Token = "0x170016BF")]
    IAIData AIData
    {
        [Token(Token = "0x600978F")]
        get;
    }

    [Token(Token = "0x170016C0")]
    float CharacterSpeed
    {
        [Token(Token = "0x6009790")]
        get;
    }

    [Token(Token = "0x170016C1")]
    float AverageRotationSpeed
    {
        [Token(Token = "0x6009791")]
        get;
    }

    [Token(Token = "0x170016C2")]
    float BotSoundCoef
    {
        [Token(Token = "0x6009792")]
        get;
    }

    [Token(Token = "0x170016C3")]
    float BushNoiseMultiplier
    {
        [Token(Token = "0x6009793")]
        get;
    }

    [Token(Token = "0x170016C4")]
    bool IsAI
    {
        [Token(Token = "0x6009794")]
        get;
    }

    [Token(Token = "0x170016C5")]
    float SoundRadius
    {
        [Token(Token = "0x6009795")]
        get;
    }

    [Token(Token = "0x170016C6")]
    Vector3 Velocity
    {
        [Token(Token = "0x6009796")]
        get;
    }

    [Token(Token = "0x170016C7")]
    ICharacterController CharacterController
    {
        [Token(Token = "0x6009798")]
        get;
    }

    [Token(Token = "0x170016C8")]
    EPlayerState CurrentStataName
    {
        [Token(Token = "0x6009799")]
        get;
    }

    [Token(Token = "0x170016C9")]
    IPlayer iPlayer
    {
        [Token(Token = "0x600979A")]
        get;
    }

    [Token(Token = "0x170016CA")]
    bool IsZombie
    {
        [Token(Token = "0x600979B")]
        get;
    }

    [Token(Token = "0x170016CB")]
    IMovementContextAdapter MovementContextAdapter
    {
        [Token(Token = "0x600979C")]
        get;
    }

    [Token(Token = "0x170016CC")]
    HitReaction HitReaction
    {
        [Token(Token = "0x600979D")]
        get;
    }

    [Token(Token = "0x170016CD")]
    EPointOfView PointOfView
    {
        [Token(Token = "0x600979E")]
        get;
    }

    [Token(Token = "0x170016CE")]
    WeaponSoundPlayer WeaponSoundPlayer
    {
        [Token(Token = "0x600979F")]
        get;
    }

    [Token(Token = "0x170016CF")]
    string ItemInHandTemplateID
    {
        [Token(Token = "0x60097A1")]
        get;
    }

    [Token(Token = "0x6009797")]
    bool HasBodyPartCollider(Collider col);

    [Token(Token = "0x60097A0")]
    PlayerHitInfo ApplyShot(
        DamageInfo damageInfo,
        EBodyPart bodyPartType,
        EBodyPartColliderType colliderType,
        EArmorPlateCollider armorPlateCollider,
        ShotId shotId
    );

    [Token(Token = "0x60097A2")]
    void ShotReactions(DamageInfo shot, EBodyPart bodyPart);

    [Token(Token = "0x60097A3")]
    void Dispose();
}
