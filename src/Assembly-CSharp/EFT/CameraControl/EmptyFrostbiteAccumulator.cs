// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.FrostbiteStructure;

namespace EFT.CameraControl;

[Token(Token = "0x200348D")]
public sealed class EmptyFrostbiteAccumulator : EmptyEffectAccumulator
{
    [Token(Token = "0x4010C91")]
    private const float MIN_VALUE = 0.325f;

    [Token(Token = "0x4010C92")]
    private const float MAX_VALUE = 1f;

    [Token(Token = "0x4010C93")]
    [FieldOffset(Offset = "0x38")]
    private readonly RenderStackStructure.ImageEffects.FrostbiteStructure.FrostbiteEffect _effect;

    [Token(Token = "0x4010C94")]
    [FieldOffset(Offset = "0x40")]
    private bool _restore;

    [Token(Token = "0x6013E88")]
    [Address(RVA = "0x12BA5A0", Offset = "0x12B8FA0", VA = "0x1812BA5A0")]
    public EmptyFrostbiteAccumulator(
        IEffectsController controller,
        RenderStackStructure.ImageEffects.FrostbiteStructure.FrostbiteEffect effect,
        params Type[] types
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E88 token=0x6013E88 RVA=0x12BA5A0");
    }

    [Token(Token = "0x6013E89")]
    [Address(RVA = "0x12BA710", Offset = "0x12B9110", VA = "0x1812BA710", Slot = "4")]
    public override void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E89 token=0x6013E89 RVA=0x12BA710");
    }

    [Token(Token = "0x6013E8A")]
    [Address(RVA = "0x12BA7F0", Offset = "0x12B91F0", VA = "0x1812BA7F0", Slot = "5")]
    public override void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E8A token=0x6013E8A RVA=0x12BA7F0");
    }

    [Token(Token = "0x6013E8B")]
    [Address(RVA = "0x12BA8B0", Offset = "0x12B92B0", VA = "0x1812BA8B0")]
    private void UpdateMaxEffectValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E8B token=0x6013E8B RVA=0x12BA8B0");
    }

    [Token(Token = "0x6013E8C")]
    [Address(RVA = "0x12BA920", Offset = "0x12B9320", VA = "0x1812BA920", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E8C token=0x6013E8C RVA=0x12BA920");
    }
}
