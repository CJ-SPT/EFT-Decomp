// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.DesaturateStructure;

namespace EFT.CameraControl;

[Token(Token = "0x2003488")]
public sealed class EmptyDesaturateMaskAccumulator : EmptyEffectAccumulator
{
    [Token(Token = "0x4010C7B")]
    private const float MAX_VALUE = 1f;

    [Token(Token = "0x4010C7C")]
    private const float STANDARD_VALUE = 0f;

    [Token(Token = "0x4010C7D")]
    private const float RADIUS_CHANGE_SPEED = 0.2f;

    [Token(Token = "0x4010C7E")]
    private const float MASK_CHANGE_SPEED = 0.5f;

    [Token(Token = "0x4010C7F")]
    [FieldOffset(Offset = "0x38")]
    private readonly Desaturate _effect;

    [Token(Token = "0x4010C80")]
    [FieldOffset(Offset = "0x40")]
    private float _desaturateRadius;

    [Token(Token = "0x4010C81")]
    [FieldOffset(Offset = "0x44")]
    private float _minDesaturateRadius;

    [Token(Token = "0x4010C82")]
    [FieldOffset(Offset = "0x48")]
    private float _maxDesaturateRadius;

    [Token(Token = "0x4010C83")]
    [FieldOffset(Offset = "0x4C")]
    private bool _restoreDesaturateMask;

    [Token(Token = "0x4010C84")]
    [FieldOffset(Offset = "0x4D")]
    private bool _canUpdate;

    [Token(Token = "0x6013E67")]
    [Address(RVA = "0x12B8BA0", Offset = "0x12B75A0", VA = "0x1812B8BA0")]
    public EmptyDesaturateMaskAccumulator(IEffectsController controller, Desaturate effect, params Type[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E67 token=0x6013E67 RVA=0x12B8BA0");
    }

    [Token(Token = "0x6013E68")]
    [Address(RVA = "0x12B8CF0", Offset = "0x12B76F0", VA = "0x1812B8CF0", Slot = "4")]
    public override void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E68 token=0x6013E68 RVA=0x12B8CF0");
    }

    [Token(Token = "0x6013E69")]
    [Address(RVA = "0x12B8DD0", Offset = "0x12B77D0", VA = "0x1812B8DD0", Slot = "5")]
    public override void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E69 token=0x6013E69 RVA=0x12B8DD0");
    }

    [Token(Token = "0x6013E6A")]
    [Address(RVA = "0x12B8E90", Offset = "0x12B7890", VA = "0x1812B8E90")]
    private void UpdateMaxEffectValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E6A token=0x6013E6A RVA=0x12B8E90");
    }

    [Token(Token = "0x6013E6B")]
    [Address(RVA = "0x12B8FA0", Offset = "0x12B79A0", VA = "0x1812B8FA0", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E6B token=0x6013E6B RVA=0x12B8FA0");
    }

    [Token(Token = "0x6013E6C")]
    [Address(RVA = "0x12B9240", Offset = "0x12B7C40", VA = "0x1812B9240")]
    private void UpdateDesaturateRadius()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E6C token=0x6013E6C RVA=0x12B9240");
    }

    [Token(Token = "0x6013E6D")]
    [Address(RVA = "0x12B9350", Offset = "0x12B7D50", VA = "0x1812B9350")]
    private void UpdateDesaturateMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E6D token=0x6013E6D RVA=0x12B9350");
    }

    [Token(Token = "0x6013E6E")]
    [Address(RVA = "0x12B9460", Offset = "0x12B7E60", VA = "0x1812B9460")]
    private void CompleteRestore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E6E token=0x6013E6E RVA=0x12B9460");
    }
}
