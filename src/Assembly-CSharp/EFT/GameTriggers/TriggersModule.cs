// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x20033A9")]
public abstract class TriggersModule : MonoBehaviour
{
    [Token(Token = "0x40108FA")]
    [FieldOffset(Offset = "0x20")]
    private List<Action> _onDestroy;

    [Token(Token = "0x601396E")]
    public abstract bool TryGetQuestController(int playerRaidId, out QuestController questController);

    [Token(Token = "0x601396F")]
    public abstract bool TryGetHealthsController(int playerRaidId, out ActiveHealthController healthController);

    [Token(Token = "0x6013970")]
    protected abstract bool TryFindInteractiveObject(string id, out WorldInteractiveObject result);

    [Token(Token = "0x6013971")]
    public abstract bool TryFindInventoryController(int playerRaidId, out InventoryController inventoryController);

    [Token(Token = "0x6013972")]
    protected abstract IEnumerable<WorldInteractiveObject> WorldInteractiveObjects();

    [Token(Token = "0x6013973")]
    protected abstract bool TryFindSkillManager(int playerRaidId, out SkillManager result);

    [Token(Token = "0x6013974")]
    [Address(RVA = "0x126D4A0", Offset = "0x126BEA0", VA = "0x18126D4A0")]
    public bool TryRedeem(ITriggerRequirement triggerRequirement, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013974 token=0x6013974 RVA=0x126D4A0");
    }

    [Token(Token = "0x6013975")]
    [Address(RVA = "0x126D570", Offset = "0x126BF70", VA = "0x18126D570")]
    public bool Check(ITriggerRequirement triggerRequirement, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013975 token=0x6013975 RVA=0x126D570");
    }

    [Token(Token = "0x6013976")]
    public abstract bool ApplyDamage(int playerRaidId, DamageData[] damageData);

    [Token(Token = "0x6013977")]
    public abstract void Interact(WorldInteractiveObject wio, EInteractionType interactionType, int profileId);

    [Token(Token = "0x6013978")]
    public abstract void Interact(string interactableId, EInteractionType interactionType, int playerRaidId);

    [Token(Token = "0x6013979")]
    public abstract void Interact(string interactableId, EInteractionType interactionType, EDoorState consideringState, int playerRaidId);

    [Token(Token = "0x601397A")]
    [Address(RVA = "0x126D640", Offset = "0x126C040", VA = "0x18126D640")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601397A token=0x601397A RVA=0x126D640");
    }

    [Token(Token = "0x601397B")]
    [Address(RVA = "0x126D7A0", Offset = "0x126C1A0", VA = "0x18126D7A0")]
    protected TriggersModule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601397B token=0x601397B RVA=0x126D7A0");
    }
}
