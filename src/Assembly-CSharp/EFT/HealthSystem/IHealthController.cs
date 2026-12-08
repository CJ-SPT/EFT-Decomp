// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CD2")]
public interface IHealthController : IBaseHealthController
{
    [Token(Token = "0x17002AB0")]
    float FallSafeHeight
    {
        [Token(Token = "0x60115CA")]
        set;
    }

    [Token(Token = "0x17002AB1")]
    bool IsAlive
    {
        [Token(Token = "0x60115CB")]
        get;
    }

    [Token(Token = "0x17002AB2")]
    float HealthRate
    {
        [Token(Token = "0x60115CC")]
        get;
    }

    [Token(Token = "0x17002AB3")]
    float EnergyRate
    {
        [Token(Token = "0x60115CD")]
        get;
    }

    [Token(Token = "0x17002AB4")]
    float HydrationRate
    {
        [Token(Token = "0x60115CE")]
        get;
    }

    [Token(Token = "0x17002AB5")]
    float TemperatureRate
    {
        [Token(Token = "0x60115CF")]
        get;
    }

    [Token(Token = "0x17002AB6")]
    float DamageCoeff
    {
        [Token(Token = "0x60115D0")]
        get;
    }

    [Token(Token = "0x17002AB7")]
    float StaminaCoeff
    {
        [Token(Token = "0x60115D1")]
        get;
    }

    [Token(Token = "0x17002AB8")]
    int UpdateTime
    {
        [Token(Token = "0x60115D2")]
        get;
    }

    [Token(Token = "0x17002AB9")]
    HealthEffects BodyPartEffects
    {
        [Token(Token = "0x60115E1")]
        get;
    }

    [Token(Token = "0x17002ABA")]
    float CarryingWeightAbsoluteModifier
    {
        [Token(Token = "0x60115ED")]
        get;
    }

    [Token(Token = "0x17002ABB")]
    float CarryingWeightRelativeModifier
    {
        [Token(Token = "0x60115EE")]
        get;
    }

    [Token(Token = "0x14000388")]
    event Action<IHealthEffect> EffectAddedEvent;

    [Token(Token = "0x14000389")]
    event Action<IHealthEffect> EffectStartedEvent;

    [Token(Token = "0x1400038A")]
    event Action<IHealthEffect> EffectUpdatedEvent;

    [Token(Token = "0x1400038B")]
    event Action<IHealthEffect> EffectResidualEvent;

    [Token(Token = "0x1400038C")]
    event Action<IHealthEffect> EffectRemovedEvent;

    [Token(Token = "0x1400038D")]
    event Action<IHealthEffect> EffectStatusUpdateEvent;

    [Token(Token = "0x1400038E")]
    event Action<EBodyPart, float, DamageInfo> ApplyDamageEvent;

    [Token(Token = "0x1400038F")]
    event Action<EBodyPart, float, DamageInfo> HealthChangedEvent;

    [Token(Token = "0x14000390")]
    event Action<float, IHealthEffect> EnergyChangedEvent;

    [Token(Token = "0x14000391")]
    event Action<float, IHealthEffect> HydrationChangedEvent;

    [Token(Token = "0x14000392")]
    event Action<float> TemperatureChangedEvent;

    [Token(Token = "0x14000393")]
    event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent;

    [Token(Token = "0x14000394")]
    event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent;

    [Token(Token = "0x14000395")]
    event Action<EDamageType> DiedEvent;

    [Token(Token = "0x14000396")]
    event Action<IHealthEffect> HealerDoneEvent;

    [Token(Token = "0x14000397")]
    event Action<Vector3, float, float> BurnEyesEvent;

    [Token(Token = "0x14000398")]
    event Action<IStimulatorBuff> StimulatorBuffEvent;

    [Token(Token = "0x14000399")]
    event Action<IStimulatorBuff> StimulatorBuffActivationEvent;

    [Token(Token = "0x60115D3")]
    bool IsBodyPartBroken(EBodyPart bodyPart);

    [Token(Token = "0x60115D4")]
    bool IsBodyPartDestroyed(EBodyPart bodyPart);

    [Token(Token = "0x60115D5")]
    void GetBodyPartsInCriticalCondition(float threshold, out int all, out int vital);

    [Token(Token = "0x60115D6")]
    void SetEncumbered(bool encumbered);

    [Token(Token = "0x60115D7")]
    void SetOverEncumbered(bool encumbered);

    [Token(Token = "0x60115D8")]
    void AddFatigue();

    [Token(Token = "0x60115D9")]
    void AddImmunityNotificationEffect();

    [Token(Token = "0x60115DA")]
    [CanBeNull]
    TEffect FindExistingEffect<TEffect>([Optional] [MetadataOffset(Offset = "0x10F5BB")] EBodyPart bodyPart)
        where TEffect : IHealthEffect;

    [Token(Token = "0x60115DB")]
    [CanBeNull]
    TEffect FindActiveEffect<TEffect>([Optional] [MetadataOffset(Offset = "0x10F5BC")] EBodyPart bodyPart)
        where TEffect : IHealthEffect;

    [Token(Token = "0x60115DC")]
    IEnumerable<TEffect> FindActiveEffects<TEffect>([Optional] [MetadataOffset(Offset = "0x10F5BD")] EBodyPart bodyPart)
        where TEffect : IHealthEffect;

    [Token(Token = "0x60115DD")]
    IEnumerable<IHealthEffect> GetAllActiveEffects([Optional] [MetadataOffset(Offset = "0x10F5BE")] EBodyPart bodyPart);

    [Token(Token = "0x60115DE")]
    IEnumerable<IHealthEffect> GetAllEffects([Optional] [MetadataOffset(Offset = "0x10F5BF")] EBodyPart bodyPart);

    [Token(Token = "0x60115DF")]
    IEnumerable<IHealthEffect> GetAllResidualEffects([Optional] [MetadataOffset(Offset = "0x10F5C0")] EBodyPart bodyPart);

    [Token(Token = "0x60115E0")]
    OneAndList<EBodyPart> BodyPartsPriority(Item item, bool continuousHealEnabled);

    [Token(Token = "0x60115E2")]
    bool IsItemForHealing(Item item);

    [Token(Token = "0x60115E3")]
    IResult HasPartsToApply(Item item);

    [Token(Token = "0x60115E4")]
    bool CanApplyItem(Item item, EBodyPart bodyPart);

    [Token(Token = "0x60115E5")]
    bool ApplyItem(Item item, OneAndList<EBodyPart> bodyPart, [Optional] float? amount);

    [Token(Token = "0x60115E6")]
    bool ApplyItem(Item item, EBodyPart bodyPart, [Optional] float? amount);

    [Token(Token = "0x60115E7")]
    void CancelApplyingItem();

    [Token(Token = "0x60115E8")]
    bool TryTriggerTearGasCoughIfNeeded(Item item);

    [Token(Token = "0x60115E9")]
    void ManualUpdate(float deltaTime);

    [Token(Token = "0x60115EA")]
    void SyncEffects();

    [Token(Token = "0x60115EB")]
    void PropagateAllEffects();

    [Token(Token = "0x60115EC")]
    string[] ActiveBuffsNames();

    [Token(Token = "0x60115EF")]
    void DisableMetabolism();
}
