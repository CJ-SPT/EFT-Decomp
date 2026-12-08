// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.CrosshairEffectStructure;

[Token(Token = "0x20000AD")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Crosshair Effect")]
public class CrosshairEffectProfile : ImageEffectProfile<CrosshairEffect>
{
    [Token(Token = "0x4000567")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000568")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Min(1f)]
    private float _nightVisionBrightness;

    [Token(Token = "0x17000215")]
    public Shader Shader
    {
        [Token(Token = "0x60004D4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060004D4 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000216")]
    public float NightVisionBrightness
    {
        [Token(Token = "0x60004D5")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060004D5 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._nightVisionBrightness;
        }
    }

    [Token(Token = "0x60004D6")]
    [Address(RVA = "0x4AA24B0", Offset = "0x4AA0EB0", VA = "0x184AA24B0", Slot = "6")]
    protected override CrosshairEffect CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D6 token=0x60004D6 RVA=0x4AA24B0");
    }

    [Token(Token = "0x60004D7")]
    [Address(RVA = "0x4AA2510", Offset = "0x4AA0F10", VA = "0x184AA2510")]
    public CrosshairEffectProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D7 token=0x60004D7 RVA=0x4AA2510");
    }
}
