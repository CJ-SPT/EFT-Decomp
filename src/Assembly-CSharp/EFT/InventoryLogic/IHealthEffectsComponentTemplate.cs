// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT.HealthSystem;
using Il2CppDummyDll;
using JsonType;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D7B")]
public interface IHealthEffectsComponentTemplate : IStimulatorBuffsComponentTemplate
{
    [Token(Token = "0x17002B65")]
    float UseTime
    {
        [Token(Token = "0x6011928")]
        get;
    }

    [Token(Token = "0x17002B66")]
    KeyValuePair<EBodyPart, float>[] BodyPartTimeMults
    {
        [Token(Token = "0x6011929")]
        get;
    }

    [Token(Token = "0x17002B67")]
    Dictionary<EHealthFactorType, HealthEffectSpecification> HealthEffects
    {
        [Token(Token = "0x601192A")]
        get;
    }

    [Token(Token = "0x17002B68")]
    Dictionary<EDamageEffectType, DamageEffectSpecification> DamageEffects
    {
        [Token(Token = "0x601192B")]
        get;
    }
}
