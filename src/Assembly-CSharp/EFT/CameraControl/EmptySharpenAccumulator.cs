// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.SharpenStructure;

namespace EFT.CameraControl;

[Token(Token = "0x2003491")]
public sealed class EmptySharpenAccumulator : EmptyEffectAccumulator
{
    [Token(Token = "0x4010CA5")]
    [FieldOffset(Offset = "0x38")]
    private readonly Sharpen _effect;

    [Token(Token = "0x4010CA6")]
    [FieldOffset(Offset = "0x40")]
    private float _defaultSharpenStrength;

    [Token(Token = "0x4010CA7")]
    [FieldOffset(Offset = "0x44")]
    private bool _isSubscribed;

    [Token(Token = "0x6013E9E")]
    [Address(RVA = "0x12BC430", Offset = "0x12BAE30", VA = "0x1812BC430")]
    public EmptySharpenAccumulator(IEffectsController effectsController, Sharpen effect, float maxEffectValue, params Type[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E9E token=0x6013E9E RVA=0x12BC430");
    }

    [Token(Token = "0x6013E9F")]
    [Address(RVA = "0x12BC590", Offset = "0x12BAF90", VA = "0x1812BC590", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E9F token=0x6013E9F RVA=0x12BC590");
    }

    [Token(Token = "0x6013EA0")]
    [Address(RVA = "0x12BC680", Offset = "0x12BB080", VA = "0x1812BC680")]
    public void ChangeDefaultSharpenValue(float defaultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA0 token=0x6013EA0 RVA=0x12BC680");
    }
}
