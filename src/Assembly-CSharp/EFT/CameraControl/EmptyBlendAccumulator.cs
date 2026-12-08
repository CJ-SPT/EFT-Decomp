// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.BlendStructure;

namespace EFT.CameraControl;

[Token(Token = "0x2003484")]
public sealed class EmptyBlendAccumulator : EmptyEffectAccumulator
{
    [Token(Token = "0x4010C6F")]
    [FieldOffset(Offset = "0x38")]
    private readonly Blend _effect;

    [Token(Token = "0x4010C70")]
    [FieldOffset(Offset = "0x40")]
    private float _startTime;

    [Token(Token = "0x4010C71")]
    [FieldOffset(Offset = "0x44")]
    private float _inTime;

    [Token(Token = "0x4010C72")]
    [FieldOffset(Offset = "0x48")]
    private bool _fade;

    [Token(Token = "0x4010C73")]
    [FieldOffset(Offset = "0x4C")]
    private float _amount;

    [Token(Token = "0x6013E52")]
    [Address(RVA = "0x12B7610", Offset = "0x12B6010", VA = "0x1812B7610")]
    public EmptyBlendAccumulator(IEffectsController effectsController, Blend effect, float maxEffectValue, params Type[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E52 token=0x6013E52 RVA=0x12B7610");
    }

    [Token(Token = "0x6013E53")]
    [Address(RVA = "0x12B7760", Offset = "0x12B6160", VA = "0x1812B7760", Slot = "4")]
    public override void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E53 token=0x6013E53 RVA=0x12B7760");
    }

    [Token(Token = "0x6013E54")]
    [Address(RVA = "0x12B78F0", Offset = "0x12B62F0", VA = "0x1812B78F0", Slot = "5")]
    public override void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E54 token=0x6013E54 RVA=0x12B78F0");
    }

    [Token(Token = "0x6013E55")]
    [Address(RVA = "0x12B7A60", Offset = "0x12B6460", VA = "0x1812B7A60", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E55 token=0x6013E55 RVA=0x12B7A60");
    }

    [Token(Token = "0x6013E56")]
    [Address(RVA = "0x12B7BC0", Offset = "0x12B65C0", VA = "0x1812B7BC0", Slot = "8")]
    public override void Toggle(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E56 token=0x6013E56 RVA=0x12B7BC0");
    }
}
