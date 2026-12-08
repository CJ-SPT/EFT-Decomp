// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.KawaseBlurStructure;

[Token(Token = "0x200006C")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Kawase Blur")]
public class KawaseBlurProfile : ImageEffectProfile<KawaseBlur>
{
    [Token(Token = "0x4000339")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400033A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _intensity = 1f;

    [Token(Token = "0x400033B")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 4f)]
    private float _radius = 1f;

    [Token(Token = "0x400033C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(1f, 8f)]
    private int _iterations = 4;

    [Token(Token = "0x400033D")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(1f, 4f)]
    private int _downsample = 2;

    [Token(Token = "0x17000127")]
    public Shader Shader
    {
        [Token(Token = "0x60002C3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060002C3 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000128")]
    public float Intensity
    {
        [Token(Token = "0x60002C4")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060002C4 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x17000129")]
    public float Radius
    {
        [Token(Token = "0x60002C5")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060002C5 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radius;
        }
    }

    [Token(Token = "0x1700012A")]
    public int Iterations
    {
        [Token(Token = "0x60002C6")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x060002C6 nativeRVA=0x871A70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._iterations;
        }
    }

    [Token(Token = "0x1700012B")]
    public int Downsample
    {
        [Token(Token = "0x60002C7")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get
        {
            // Reimplemented token=0x060002C7 nativeRVA=0x871A80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsample;
        }
    }

    [Token(Token = "0x60002C8")]
    [Address(RVA = "0x4A186A0", Offset = "0x4A170A0", VA = "0x184A186A0", Slot = "6")]
    protected override KawaseBlur CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060002C8; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        return new KawaseBlur(this);
    }

    [Token(Token = "0x60002C9")]
    [Address(RVA = "0x4A18810", Offset = "0x4A17210", VA = "0x184A18810")]
    public KawaseBlurProfile()
    {
        // Reimplemented token=0x060002C9; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
    }
}
