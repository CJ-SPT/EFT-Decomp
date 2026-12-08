// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.MotionBlurStructure;

[Token(Token = "0x2000069")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Motion Blur")]
public class MotionBlurProfile : ImageEffectProfile<MotionBlur>
{
    [Token(Token = "0x400032B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400032C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 0.92f)]
    private float _blurAmount = 0.8f;

    [Token(Token = "0x17000120")]
    public Shader Shader
    {
        [Token(Token = "0x60002AE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060002AE nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000121")]
    public float BlurAmount
    {
        [Token(Token = "0x60002AF")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060002AF nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurAmount;
        }
    }

    [Token(Token = "0x60002B0")]
    [Address(RVA = "0x4A17970", Offset = "0x4A16370", VA = "0x184A17970", Slot = "6")]
    protected override MotionBlur CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060002B0; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        return new MotionBlur(context, this);
    }

    [Token(Token = "0x60002B1")]
    [Address(RVA = "0x4A179E0", Offset = "0x4A163E0", VA = "0x184A179E0")]
    public MotionBlurProfile()
    {
        // Reimplemented token=0x060002B1; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
    }
}
