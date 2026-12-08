// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.NoiseGlitchStructure;

[Token(Token = "0x2000064")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Noise Glitch")]
public class NoiseGlitchProfile : ImageEffectProfile<NoiseGlitch>
{
    [Token(Token = "0x400030A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x400030B")]
    [FieldOffset(Offset = "0x30")]
    [Space]
    [SerializeField]
    private AnimationCurve _clipCurve;

    [Token(Token = "0x400030C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _dropoutCurve;

    [Token(Token = "0x17000113")]
    public Material Material
    {
        [Token(Token = "0x6000283")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000283 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x17000114")]
    public AnimationCurve ClipCurve
    {
        [Token(Token = "0x6000284")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000284 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._clipCurve;
        }
    }

    [Token(Token = "0x17000115")]
    public AnimationCurve DropoutCurve
    {
        [Token(Token = "0x6000285")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000285 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dropoutCurve;
        }
    }

    [Token(Token = "0x6000286")]
    [Address(RVA = "0x4A151C0", Offset = "0x4A13BC0", VA = "0x184A151C0", Slot = "6")]
    protected override NoiseGlitch CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000286 token=0x6000286 RVA=0x4A151C0");
    }

    [Token(Token = "0x6000287")]
    [Address(RVA = "0x4A15370", Offset = "0x4A13D70", VA = "0x184A15370")]
    public NoiseGlitchProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000287 token=0x6000287 RVA=0x4A15370");
    }
}
