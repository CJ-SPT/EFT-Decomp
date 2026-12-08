// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CEA")]
public interface IStatisticsManager
{
    [Token(Token = "0x17001C9C")]
    TimeSpan CurrentSessionLength
    {
        [Token(Token = "0x600BF08")]
        get;
    }

    [Token(Token = "0x1400023D")]
    event Action OnUniqueLoot;

    [Token(Token = "0x600BEFE")]
    void Init(Player player);

    [Token(Token = "0x600BEFF")]
    void BeginStatisticsSession();

    [Token(Token = "0x600BF00")]
    void EndStatisticsSession(ExitStatus exitStatus, float pastTime);

    [Token(Token = "0x600BF01")]
    void OnGrabLoot(Item item);

    [Token(Token = "0x600BF02")]
    void AddDoorExperience(bool breached);

    [Token(Token = "0x600BF03")]
    void OnEnemyKill(
        DamageInfo damage,
        EDamageType lethalDamageType,
        EBodyPart bodyPart,
        EPlayerSide playerSide,
        WildSpawnType role,
        string playerAccountId,
        string playerProfileId,
        string playerName,
        string groupId,
        int level,
        int killExp,
        float distance,
        int hour,
        List<string> targetEquipment,
        HealthEffects enemyEffects,
        List<string> zoneIds,
        bool isFriendly,
        bool isAI,
        string[] enemyBuffs
    );

    [Token(Token = "0x600BF04")]
    void OnEnemyDamage(
        DamageInfo damage,
        EBodyPart bodyPart,
        string playerProfileId,
        EPlayerSide playerSide,
        WildSpawnType role,
        string groupId,
        float fullHealth,
        bool isHeavyDamage,
        float distance,
        int hour,
        List<string> targetEquipment,
        HealthEffects enemyEffects,
        List<string> zoneIds,
        string[] enemyBuffs
    );

    [Token(Token = "0x600BF05")]
    void OnInteractWithLootContainer(Item item);

    [Token(Token = "0x600BF06")]
    void OnShot(Weapon weapon, Ammo ammo);

    [Token(Token = "0x600BF07")]
    void OnGroupMemberConnected(Inventory inventory);
}
