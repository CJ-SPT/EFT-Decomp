// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using Diz.LanguageExtensions;
using EFT.CameraControl;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016CA")]
public interface IPlayer
{
    [Token(Token = "0x170015F3")]
    int RaidId
    {
        [Token(Token = "0x6009465")]
        get;
    }

    [Token(Token = "0x170015F4")]
    int Id
    {
        [Token(Token = "0x6009466")]
        get;
    }

    [Token(Token = "0x170015F5")]
    EPlayerSide Side
    {
        [Token(Token = "0x6009467")]
        get;
    }

    [Token(Token = "0x170015F6")]
    string GroupId
    {
        [Token(Token = "0x6009468")]
        get;
    }

    [Token(Token = "0x170015F7")]
    string TeamId
    {
        [Token(Token = "0x6009469")]
        get;
    }

    [Token(Token = "0x170015F8")]
    Vector3 LookDirection
    {
        [Token(Token = "0x600946A")]
        get;
    }

    [Token(Token = "0x170015F9")]
    Vector3 Position
    {
        [Token(Token = "0x600946B")]
        get;
    }

    [Token(Token = "0x170015FA")]
    BifacialTransform Transform
    {
        [Token(Token = "0x600946C")]
        get;
    }

    [Token(Token = "0x170015FB")]
    BifacialTransform WeaponRoot
    {
        [Token(Token = "0x600946D")]
        get;
    }

    [Token(Token = "0x170015FC")]
    IHealthController HealthController
    {
        [Token(Token = "0x600946E")]
        get;
    }

    [Token(Token = "0x170015FD")]
    Profile Profile
    {
        [Token(Token = "0x600946F")]
        get;
    }

    [Token(Token = "0x170015FE")]
    IAIData AIData
    {
        [Token(Token = "0x6009470")]
        get;
    }

    [Token(Token = "0x170015FF")]
    PlayerLoyaltyData Loyalty
    {
        [Token(Token = "0x6009471")]
        get;
    }

    [Token(Token = "0x17001600")]
    bool IsAI
    {
        [Token(Token = "0x6009472")]
        get;
    }

    [Token(Token = "0x17001601")]
    Dictionary<BodyPartType, EnemyPart> MainParts
    {
        [Token(Token = "0x6009473")]
        get;
    }

    [Token(Token = "0x17001602")]
    string ProfileId
    {
        [Token(Token = "0x6009474")]
        get;
    }

    [Token(Token = "0x17001603")]
    string AccountId
    {
        [Token(Token = "0x6009475")]
        get;
    }

    [Token(Token = "0x17001604")]
    InventoryController InventoryController
    {
        [Token(Token = "0x6009476")]
        get;
    }

    [Token(Token = "0x17001605")]
    IPlayerSearchController SearchController
    {
        [Token(Token = "0x6009477")]
        get;
    }

    [Token(Token = "0x17001606")]
    PlayerRecorderController RecorderController
    {
        [Token(Token = "0x6009479")]
        get;
    }

    [Token(Token = "0x17001607")]
    PlayerBones PlayerBones
    {
        [Token(Token = "0x600947A")]
        get;
    }

    [Token(Token = "0x17001608")]
    bool IsYourPlayer
    {
        [Token(Token = "0x600947B")]
        get;
    }

    [Token(Token = "0x17001609")]
    PlayerBody PlayerBody
    {
        [Token(Token = "0x600947C")]
        get;
    }

    [Token(Token = "0x1700160A")]
    ICharacterController CharacterController
    {
        [Token(Token = "0x600947D")]
        get;
    }

    [Token(Token = "0x1700160B")]
    bool IsInBufferZone
    {
        [Token(Token = "0x6009484")]
        get;
        [Token(Token = "0x6009485")]
        set;
    }

    [Token(Token = "0x1700160C")]
    EPlayerBtrState BtrState
    {
        [Token(Token = "0x6009486")]
        get;
        [Token(Token = "0x6009487")]
        set;
    }

    [Token(Token = "0x1700160D")]
    bool StateIsSuitableForHandInput
    {
        [Token(Token = "0x6009488")]
        get;
    }

    [Token(Token = "0x1700160E")]
    Vector2 Rotation
    {
        [Token(Token = "0x600948D")]
        get;
    }

    [Token(Token = "0x1700160F")]
    Vector3 Velocity
    {
        [Token(Token = "0x600948F")]
        get;
    }

    [Token(Token = "0x17001610")]
    Player.EUpdateMode ArmsUpdateMode
    {
        [Token(Token = "0x6009492")]
        get;
    }

    [Token(Token = "0x17001611")]
    EUpdateQueue ArmsUpdateQueue
    {
        [Token(Token = "0x6009493")]
        get;
    }

    [Token(Token = "0x17001612")]
    ECameraType VisibleToCameraType
    {
        [Token(Token = "0x6009494")]
        get;
    }

    [Token(Token = "0x17001613")]
    bool IsVisibleToCamera
    {
        [Token(Token = "0x6009495")]
        get;
    }

    [Token(Token = "0x14000196")]
    event Action<IPlayer> OnIPlayerDeadOrUnspawn;

    [Token(Token = "0x6009478")]
    Option<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true);

    [Token(Token = "0x600947E")]
    void OnDeserializeFromServer(byte channelId, IBitReaderStream reader);

    [Token(Token = "0x600947F")]
    RadioTransmitterRecodableComponent FindRadioTransmitter();

    [Token(Token = "0x6009480")]
    CultistAmulet FindCultistAmulet();

    [Token(Token = "0x6009481")]
    bool HasMarkOfUnknown(out MarkOfUnknown markOfUnknown);

    [Token(Token = "0x6009489")]
    void SetInteractInHands(EInteraction interaction);

    [Token(Token = "0x600948A")]
    void PlantItemLocalOnly(Item item, string zone);

    [Token(Token = "0x600948B")]
    void UpdateInteractionCast();

    [Token(Token = "0x600948C")]
    void HandleFlareSuccessEvent(Vector3 position, AmmoTemplate ammoTemplate);

    [Token(Token = "0x600948E")]
    Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight);

    [Token(Token = "0x6009490")]
    IAnimator GetArmsAnimatorCommon();

    [Token(Token = "0x6009491")]
    void SetArmsAnimatorCommon(IAnimator animator);
}
