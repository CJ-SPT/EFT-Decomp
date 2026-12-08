// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.RadialBlurStructure;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x2003490")]
public sealed class EmptyRadialBlurAccumulator : EmptyEffectAccumulator
{
    [Token(Token = "0x4010C9C")]
    private const int SIN_PERIOD = 3;

    [Token(Token = "0x4010C9D")]
    private const int COS_PERIOD = 7;

    [Token(Token = "0x4010C9E")]
    private const float AMPLITUDE = 0.2f;

    [Token(Token = "0x4010C9F")]
    private const float NOISE_BORDER = 2f;

    [Token(Token = "0x4010CA0")]
    [FieldOffset(Offset = "0x38")]
    private readonly RadialBlur _effect;

    [Token(Token = "0x4010CA1")]
    [FieldOffset(Offset = "0x40")]
    private readonly Player _player;

    [Token(Token = "0x4010CA2")]
    [FieldOffset(Offset = "0x48")]
    private float _painStrength;

    [Token(Token = "0x4010CA3")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private bool ForceActivePainSources__BackingField;

    [Token(Token = "0x4010CA4")]
    [FieldOffset(Offset = "0x50")]
    public Vector2 StrengthRange;

    [Token(Token = "0x17003437")]
    public bool ForceActivePainSources
    {
        [Token(Token = "0x6013E98")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013E98 nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ForceActivePainSources__BackingField;
        }
        [Token(Token = "0x6013E99")]
        [Address(RVA = "0xCA9AB0", Offset = "0xCA84B0", VA = "0x180CA9AB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013E99 nativeRVA=0xCA9AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ForceActivePainSources__BackingField = value;
        }
    }

    [Token(Token = "0x6013E9A")]
    [Address(RVA = "0x12BBA90", Offset = "0x12BA490", VA = "0x1812BBA90")]
    public EmptyRadialBlurAccumulator(IEffectsController controller, RadialBlur effect, float maxValue, Player player, params Type[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E9A token=0x6013E9A RVA=0x12BBA90");
    }

    [Token(Token = "0x6013E9B")]
    [Address(RVA = "0x12BBC70", Offset = "0x12BA670", VA = "0x1812BBC70", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E9B token=0x6013E9B RVA=0x12BBC70");
    }

    [Token(Token = "0x6013E9C")]
    [Address(RVA = "0x12BC0E0", Offset = "0x12BAAE0", VA = "0x1812BC0E0", Slot = "7")]
    protected override float CurrentAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E9C token=0x6013E9C RVA=0x12BC0E0");
    }

    [Token(Token = "0x6013E9D")]
    [Address(RVA = "0x12BC2E0", Offset = "0x12BACE0", VA = "0x1812BC2E0", Slot = "8")]
    public override void Toggle(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E9D token=0x6013E9D RVA=0x12BC2E0");
    }
}
