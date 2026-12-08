// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Quests;

[Token(Token = "0x2004222")]
public interface IConditionalController : IDisposable
{
    [Token(Token = "0x601920E")]
    void Run();

    [Token(Token = "0x601920F")]
    void CheckUseItemCounter(string target, float count, string locationId, List<string> zoneIds);

    [Token(Token = "0x6019210")]
    void CheckShootFlareCounter(string zoneID);

    [Token(Token = "0x6019211")]
    void CheckHealthEffectsCounter(HealthEffects effects, string locationId, List<string> zoneIds);

    [Token(Token = "0x6019212")]
    void CheckTriggerConditionCounter(string target, HealthEffects effects, string locationId);

    [Token(Token = "0x6019213")]
    void CheckExitConditionCounters(
        ExitStatus exitStatus,
        float pastTime,
        string locationId,
        string exitName,
        HealthEffects effects,
        List<string> zoneIds
    );

    [Token(Token = "0x6019214")]
    void CheckKillConditionCounter(
        string target,
        string enemyProfileId,
        List<string> targetEquipment,
        [CanBeNull] Item weapon,
        EBodyPart bodyPart,
        string locationId,
        float distance,
        string role,
        int hour,
        HealthEffects enemyEffects,
        HealthEffects effects,
        List<string> zoneIds,
        string[] buffs,
        string[] enemyBuffs
    );

    [Token(Token = "0x6019215")]
    void CheckShotConditionCounter(
        string target,
        string enemyProfileId,
        List<string> targetEquipment,
        [CanBeNull] Item weapon,
        EBodyPart bodyPart,
        string locationId,
        float distance,
        string role,
        int hour,
        HealthEffects enemyEffects,
        HealthEffects effects,
        List<string> zoneIds,
        string[] buffs,
        string[] enemyBuffs
    );
}
