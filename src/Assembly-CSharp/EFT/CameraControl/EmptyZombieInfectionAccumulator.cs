// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Effects;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.InfectionEffectStructure;

namespace EFT.CameraControl;

[Token(Token = "0x2003496")]
public sealed class EmptyZombieInfectionAccumulator : EmptyEffectAccumulator, IForceMaxValueOnStartAccumulator
{
    [Token(Token = "0x4010CB7")]
    private const float FORCE_APPLY_FADE_TIME = 1f;

    [Token(Token = "0x4010CB8")]
    [FieldOffset(Offset = "0x38")]
    private readonly RenderStackStructure.ImageEffects.InfectionEffectStructure.InfectionEffect _effect;

    [Token(Token = "0x4010CB9")]
    [FieldOffset(Offset = "0x40")]
    private readonly float _maxTime;

    [Token(Token = "0x4010CBA")]
    [FieldOffset(Offset = "0x44")]
    private readonly float _debuffPercentage;

    [Token(Token = "0x4010CBB")]
    [FieldOffset(Offset = "0x48")]
    private bool _isMaxValue;

    [Token(Token = "0x4010CBC")]
    [FieldOffset(Offset = "0x4C")]
    private float _timePassed;

    [Token(Token = "0x4010CBD")]
    [FieldOffset(Offset = "0x50")]
    private readonly HearingEffect _hearingEffect;

    [Token(Token = "0x6013EB9")]
    [Address(RVA = "0x12BE8E0", Offset = "0x12BD2E0", VA = "0x1812BE8E0")]
    public EmptyZombieInfectionAccumulator(
        IEffectsController controller,
        ZombieInfectionHearingEffect hearingEffect,
        RenderStackStructure.ImageEffects.InfectionEffectStructure.InfectionEffect effect,
        params Type[] types
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB9 token=0x6013EB9 RVA=0x12BE8E0");
    }

    [Token(Token = "0x6013EBA")]
    [Address(RVA = "0x12BEB20", Offset = "0x12BD520", VA = "0x1812BEB20", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EBA token=0x6013EBA RVA=0x12BEB20");
    }

    [Token(Token = "0x6013EBB")]
    [Address(RVA = "0x12BEBC0", Offset = "0x12BD5C0", VA = "0x1812BEBC0", Slot = "8")]
    public override void Toggle(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EBB token=0x6013EBB RVA=0x12BEBC0");
    }

    [Token(Token = "0x6013EBC")]
    [Address(RVA = "0x12BEC50", Offset = "0x12BD650", VA = "0x1812BEC50", Slot = "11")]
    public void ForceMaxValue(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EBC token=0x6013EBC RVA=0x12BEC50");
    }
}
