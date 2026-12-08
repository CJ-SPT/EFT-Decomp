// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure;

[Token(Token = "0x2000077")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Grenade Flash")]
public class GrenadeFlashScreenEffectProfile : ImageEffectProfile<GrenadeFlashScreenEffect>
{
    [Token(Token = "0x4000387")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AnimationCurve _whiteBlack;

    [Token(Token = "0x4000388")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _flashMaterial;

    [Token(Token = "0x1700014E")]
    public AnimationCurve WhiteBlack
    {
        [Token(Token = "0x6000314")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000314 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._whiteBlack;
        }
    }

    [Token(Token = "0x1700014F")]
    public Material FlashMaterial
    {
        [Token(Token = "0x6000315")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000315 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._flashMaterial;
        }
    }

    [Token(Token = "0x6000316")]
    [Address(RVA = "0x4A1AF50", Offset = "0x4A19950", VA = "0x184A1AF50", Slot = "6")]
    protected override GrenadeFlashScreenEffect CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000316 token=0x6000316 RVA=0x4A1AF50");
    }

    [Token(Token = "0x6000317")]
    [Address(RVA = "0x4A1B000", Offset = "0x4A19A00", VA = "0x184A1B000")]
    public GrenadeFlashScreenEffectProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000317 token=0x6000317 RVA=0x4A1B000");
    }
}
