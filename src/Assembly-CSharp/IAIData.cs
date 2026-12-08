// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.EnvironmentEffect;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005E7")]
public interface IAIData
{
    [Token(Token = "0x1700070F")]
    PlayerHostilityData PlayerHostilityData
    {
        [Token(Token = "0x6002C54")]
        get;
    }

    [Token(Token = "0x17000710")]
    BotHostilityData BotHostilityData
    {
        [Token(Token = "0x6002C55")]
        get;
    }

    [Token(Token = "0x17000711")]
    AIVisitedThrowGrenadePlace VisitedThrowGrenadePlace
    {
        [Token(Token = "0x6002C56")]
        get;
    }

    [Token(Token = "0x17000712")]
    IAIDataRoomLogic roomLogicLogic
    {
        [Token(Token = "0x6002C57")]
        get;
    }

    [Token(Token = "0x17000713")]
    HashSet<AIPlaceInfo> CurrentZones
    {
        [Token(Token = "0x6002C58")]
        get;
    }

    [Token(Token = "0x17000714")]
    bool IsAI
    {
        [Token(Token = "0x6002C59")]
        get;
    }

    [Token(Token = "0x17000715")]
    bool UseZombieSimpleAnimator
    {
        [Token(Token = "0x6002C5A")]
        get;
    }

    [Token(Token = "0x17000716")]
    BotOwner BotOwner
    {
        [Token(Token = "0x6002C5B")]
        get;
        [Token(Token = "0x6002C5C")]
        set;
    }

    [Token(Token = "0x17000717")]
    AIDataRequestController AskRequests
    {
        [Token(Token = "0x6002C5D")]
        get;
    }

    [Token(Token = "0x17000718")]
    int EnvironmentId
    {
        [Token(Token = "0x6002C5E")]
        get;
    }

    [Token(Token = "0x17000719")]
    AIPlaceInfo PlaceInfo
    {
        [Token(Token = "0x6002C5F")]
        get;
    }

    [Token(Token = "0x1700071A")]
    bool HaveHelmet
    {
        [Token(Token = "0x6002C60")]
        get;
    }

    [Token(Token = "0x1700071B")]
    bool IsAxe
    {
        [Token(Token = "0x6002C61")]
        get;
    }

    [Token(Token = "0x1700071C")]
    bool ShallPursuit
    {
        [Token(Token = "0x6002C62")]
        get;
    }

    [Token(Token = "0x1700071D")]
    bool IsInTree
    {
        [Token(Token = "0x6002C63")]
        get;
    }

    [Token(Token = "0x1700071E")]
    float FoliageIntersectionPercent
    {
        [Token(Token = "0x6002C64")]
        get;
    }

    [Token(Token = "0x1700071F")]
    Transform CurrentFoliageRoot
    {
        [Token(Token = "0x6002C65")]
        get;
    }

    [Token(Token = "0x17000720")]
    Collider CurrentFoliageTrigger
    {
        [Token(Token = "0x6002C66")]
        get;
    }

    [Token(Token = "0x17000721")]
    float PowerOfEquipment
    {
        [Token(Token = "0x6002C67")]
        get;
    }

    [Token(Token = "0x17000722")]
    float LastShotTime
    {
        [Token(Token = "0x6002C68")]
        get;
    }

    [Token(Token = "0x17000723")]
    bool IsScavAttacker
    {
        [Token(Token = "0x6002C69")]
        get;
    }

    [Token(Token = "0x17000724")]
    bool IAmBoss
    {
        [Token(Token = "0x6002C6A")]
        get;
    }

    [Token(Token = "0x17000725")]
    bool IsNoOffsetShooting
    {
        [Token(Token = "0x6002C6B")]
        get;
    }

    [Token(Token = "0x17000726")]
    bool PlayerLoyaltyIsAggressor
    {
        [Token(Token = "0x6002C6C")]
        get;
    }

    [Token(Token = "0x17000727")]
    bool PlayerLoyaltyBossNoAttack
    {
        [Token(Token = "0x6002C6D")]
        get;
    }

    [Token(Token = "0x17000728")]
    bool PlayerLoyaltyCanBeFreeKilled
    {
        [Token(Token = "0x6002C6E")]
        get;
    }

    [Token(Token = "0x17000729")]
    string PlayerProfileNickname
    {
        [Token(Token = "0x6002C6F")]
        get;
    }

    [Token(Token = "0x1700072A")]
    Player Player
    {
        [Token(Token = "0x6002C70")]
        get;
    }

    [Token(Token = "0x1700072B")]
    float FlarePower
    {
        [Token(Token = "0x6002C71")]
        get;
    }

    [Token(Token = "0x1700072C")]
    bool IsInside
    {
        [Token(Token = "0x6002C72")]
        get;
    }

    [Token(Token = "0x1700072D")]
    bool UsingLight
    {
        [Token(Token = "0x6002C73")]
        get;
    }

    [Token(Token = "0x1700072E")]
    bool GetFlare
    {
        [Token(Token = "0x6002C74")]
        get;
    }

    [Token(Token = "0x1700072F")]
    float PoseVisibilityCoef
    {
        [Token(Token = "0x6002C75")]
        get;
    }

    [Token(Token = "0x17000730")]
    AIBossPlayer AIBossPlayer
    {
        [Token(Token = "0x6002C76")]
        get;
    }

    [Token(Token = "0x17000731")]
    float LastResetPlaceInfo
    {
        [Token(Token = "0x6002C77")]
        get;
    }

    [Token(Token = "0x17000732")]
    bool IsDrunk
    {
        [Token(Token = "0x6002C78")]
        get;
    }

    [Token(Token = "0x17000733")]
    DateTime DrinkTimestamp
    {
        [Token(Token = "0x6002C79")]
        get;
    }

    [Token(Token = "0x17000734")]
    bool IsMute
    {
        [Token(Token = "0x6002C7A")]
        get;
    }

    [Token(Token = "0x1400005D")]
    event Action<AIData> OnBecomeScavAttacker;

    [Token(Token = "0x1400005E")]
    event Action<AIPlaceInfo> OnComeToPlace;

    [Token(Token = "0x1400005F")]
    event Action<AIPlaceInfo> OnLeavePlace;

    [Token(Token = "0x6002C7B")]
    void Activate();

    [Token(Token = "0x6002C7C")]
    void KillEnemy(Player player);

    [Token(Token = "0x6002C7D")]
    void TryPlayShootSound(Player getPlayer, Vector3 position, AISoundType spredPower);

    [Token(Token = "0x6002C7E")]
    void SetStationaryWeapon(Weapon stationaryWeaponItem);

    [Token(Token = "0x6002C7F")]
    void TacticalModeChange(bool p0);

    [Token(Token = "0x6002C80")]
    void SetEnvironment(IndoorTrigger trigger);

    [Token(Token = "0x6002C83")]
    bool IsBossOrFollowerRequireRevenge();

    [Token(Token = "0x6002C84")]
    void LeavePlace(AIPlaceInfo aiPlaceInfo);

    [Token(Token = "0x6002C85")]
    void AddPlaceInfo(AIPlaceInfo aiPlaceInfo);

    [Token(Token = "0x6002C86")]
    void Dispose();

    [Token(Token = "0x6002C87")]
    void BecomeDrunk();

    [Token(Token = "0x6002C88")]
    void SetAttackByLoyalityScav();

    [Token(Token = "0x6002C8D")]
    void DrawGizmosSelectedVoxel();

    [Token(Token = "0x6002C8E")]
    void CalcPower();

    [Token(Token = "0x6002C8F")]
    void EnterTree(TreeInteractive treeInteractive);

    [Token(Token = "0x6002C90")]
    void StayInTree(TreeInteractive treeInteractive, Collider enteredCollider, Collider triggerCollider);

    [Token(Token = "0x6002C91")]
    void ExitTree(TreeInteractive treeInteractive);

    [Token(Token = "0x6002C92")]
    void SetPosToVoxel(Vector3 ownerPosition);

    [Token(Token = "0x6002C93")]
    void LateUpdate();

    [Token(Token = "0x6002C94")]
    void DrawGizmosFoliageIntersection();
}
