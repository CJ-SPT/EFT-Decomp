// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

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
    private float _blurAmount;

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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B0 token=0x60002B0 RVA=0x4A17970");
    }

    [Token(Token = "0x60002B1")]
    [Address(RVA = "0x4A179E0", Offset = "0x4A163E0", VA = "0x184A179E0")]
    public MotionBlurProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B1 token=0x60002B1 RVA=0x4A179E0");
    }
}
