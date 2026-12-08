// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029CC")]
public class EffectOnPlayerStatusCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x20029CD")]
    public enum EHealthEffectType
    {
        [Token(Token = "0x400E750")]
        None,

        [Token(Token = "0x400E751")]
        HeavyBleeding,

        [Token(Token = "0x400E752")]
        Fracture,

        [Token(Token = "0x400E753")]
        LightBleeding,

        [Token(Token = "0x400E754")]
        Contusion,

        [Token(Token = "0x400E755")]
        Pain,

        [Token(Token = "0x400E756")]
        Stun,

        [Token(Token = "0x400E757")]
        Flash,

        [Token(Token = "0x400E758")]
        Tremor,

        [Token(Token = "0x400E759")]
        Intoxication,

        [Token(Token = "0x400E75A")]
        LethalIntoxication,

        [Token(Token = "0x400E75B")]
        RadExposure,

        [Token(Token = "0x400E75C")]
        Dehydration,

        [Token(Token = "0x400E75D")]
        Exhaustion,

        [Token(Token = "0x400E75E")]
        FullHealthRegeneration,

        [Token(Token = "0x400E75F")]
        Regeneration,

        [Token(Token = "0x400E760")]
        Berserk,

        [Token(Token = "0x400E761")]
        BodyTemperature,

        [Token(Token = "0x400E762")]
        Disorientation,

        [Token(Token = "0x400E763")]
        ZombieInfection,

        [Token(Token = "0x400E764")]
        LowEdgeHealth,

        [Token(Token = "0x400E765")]
        PainKiller,

        [Token(Token = "0x400E766")]
        SandingScreen,

        [Token(Token = "0x400E767")]
        Wound,

        [Token(Token = "0x400E768")]
        TunnelVision,

        [Token(Token = "0x400E769")]
        Encumbered,

        [Token(Token = "0x400E76A")]
        OverEncumbered,

        [Token(Token = "0x400E76B")]
        ChronicStaminaFatigue,

        [Token(Token = "0x400E76C")]
        ImmunityPreventedNegativeEffect,

        [Token(Token = "0x400E76D")]
        HalloweenBuff,

        [Token(Token = "0x400E76E")]
        Misfire,

        [Token(Token = "0x400E76F")]
        StaminaZero,

        [Token(Token = "0x400E770")]
        Panic,

        [Token(Token = "0x400E771")]
        Frostbite,

        [Token(Token = "0x400E772")]
        TearGas,

        [Token(Token = "0x400E773")]
        DamageModifier,

        [Token(Token = "0x400E774")]
        HealthBoost,

        [Token(Token = "0x400E775")]
        Endurance,

        [Token(Token = "0x400E776")]
        Stimulator,

        [Token(Token = "0x400E777")]
        StimulatorBuff,

        [Token(Token = "0x400E778")]
        StimulatorDebuff,

        [Token(Token = "0x400E779")]
        MusclePain,
    }

    [Token(Token = "0x400E74D")]
    [FieldOffset(Offset = "0x10")]
    public EHealthEffectType ChangedEffectType;

    [Token(Token = "0x400E74E")]
    [FieldOffset(Offset = "0x14")]
    public bool IsActive;

    [Token(Token = "0x17002788")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104BD")]
        [Address(RVA = "0xDBAAC0", Offset = "0xDB94C0", VA = "0x180DBAAC0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104BD token=0x60104BD RVA=0xDBAAC0"); }
    }

    [Token(Token = "0x60104BC")]
    [Address(RVA = "0xF0CC40", Offset = "0xF0B640", VA = "0x180F0CC40")]
    public static EffectOnPlayerStatusCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104BC token=0x60104BC RVA=0xF0CC40");
    }

    [Token(Token = "0x60104BE")]
    [Address(RVA = "0xF0CC80", Offset = "0xF0B680", VA = "0x180F0CC80", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104BE token=0x60104BE RVA=0xF0CC80");
    }

    [Token(Token = "0x60104BF")]
    [Address(RVA = "0xF0CD10", Offset = "0xF0B710", VA = "0x180F0CD10", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104BF token=0x60104BF RVA=0xF0CD10");
    }

    [Token(Token = "0x60104C0")]
    [Address(RVA = "0xF0CDB0", Offset = "0xF0B7B0", VA = "0x180F0CDB0")]
    public static bool GetEffectTypeForChange(out EHealthEffectType effectType, IHealthEffect healthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C0 token=0x60104C0 RVA=0xF0CDB0");
    }

    [Token(Token = "0x60104C1")]
    [Address(RVA = "0xF0D700", Offset = "0xF0C100", VA = "0x180F0D700")]
    public static bool GetEffectTypeForDisplayType(out EHealthEffectType effectType, Type displayType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C1 token=0x60104C1 RVA=0xF0D700");
    }

    [Token(Token = "0x60104C2")]
    [Address(RVA = "0xF0E900", Offset = "0xF0D300", VA = "0x180F0E900", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C2 token=0x60104C2 RVA=0xF0E900");
    }

    [Token(Token = "0x60104C3")]
    [Address(RVA = "0xF0E960", Offset = "0xF0D360", VA = "0x180F0E960", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C3 token=0x60104C3 RVA=0xF0E960");
    }

    [Token(Token = "0x60104C4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EffectOnPlayerStatusCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C4 token=0x60104C4 RVA=0x6C2000");
    }
}
