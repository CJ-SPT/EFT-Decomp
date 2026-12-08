// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure;
using RenderStackStructure.ImageEffects.TonemappingStructure;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x200348C")]
public sealed class EmptyFlashAccumulator : EmptyEffectAccumulator
{
    [Token(Token = "0x4010C8D")]
    [FieldOffset(Offset = "0x38")]
    private readonly RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure.GrenadeFlashScreenEffect _screenEffect;

    [Token(Token = "0x4010C8E")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<IHealthEffect> _indoorEffects;

    [Token(Token = "0x4010C8F")]
    [FieldOffset(Offset = "0x48")]
    private readonly Tonemapping _tonemapping;

    [Token(Token = "0x4010C90")]
    [FieldOffset(Offset = "0x50")]
    private readonly Vector3 _tonemappingValues;

    [Token(Token = "0x6013E83")]
    [Address(RVA = "0x12B9EA0", Offset = "0x12B88A0", VA = "0x1812B9EA0")]
    public EmptyFlashAccumulator(
        IEffectsController controller,
        RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure.GrenadeFlashScreenEffect effect,
        Tonemapping tonemapping,
        params Type[] types
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E83 token=0x6013E83 RVA=0x12B9EA0");
    }

    [Token(Token = "0x6013E84")]
    [Address(RVA = "0x12BA100", Offset = "0x12B8B00", VA = "0x1812BA100", Slot = "4")]
    public override void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E84 token=0x6013E84 RVA=0x12BA100");
    }

    [Token(Token = "0x6013E85")]
    [Address(RVA = "0x12BA260", Offset = "0x12B8C60", VA = "0x1812BA260", Slot = "5")]
    public override void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E85 token=0x6013E85 RVA=0x12BA260");
    }

    [Token(Token = "0x6013E86")]
    [Address(RVA = "0x12BA390", Offset = "0x12B8D90", VA = "0x1812BA390", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E86 token=0x6013E86 RVA=0x12BA390");
    }

    [Token(Token = "0x6013E87")]
    [Address(RVA = "0x12BA4D0", Offset = "0x12B8ED0", VA = "0x1812BA4D0")]
    [CompilerGenerated]
    private float _003CUpdateAmount_003Eb__7_0(IHealthEffect e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E87 token=0x6013E87 RVA=0x12BA4D0");
    }
}
