// NATIVE-BACKED GAME SOURCE. Classic and Fast Bloom; original reviewed leaves retained.
// Evidence: evidence/renderstack-bloom-pair-recovery.json; evidence/renderstack-bloom-pair-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FastBloomStructure;

[Token(Token = "0x2000092")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Fast Bloom")]
public class FastBloomProfile : ImageEffectProfile<FastBloom>
{
    [Token(Token = "0x2000093")]
    public enum Resolution
    {
        [Token(Token = "0x400046A")]
        Low,

        [Token(Token = "0x400046B")]
        High,
    }

    [Token(Token = "0x2000094")]
    public enum BlurType
    {
        [Token(Token = "0x400046D")]
        Standard,

        [Token(Token = "0x400046E")]
        Sgx,
    }

    [Token(Token = "0x4000462")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000463")]
    [FieldOffset(Offset = "0x30")]
    [Space]
    [SerializeField]
    [Range(0f, 1.5f)]
    private float _threshold = 0.25f;

    [Token(Token = "0x4000464")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 2.5f)]
    private float _intensity = 0.75f;

    [Token(Token = "0x4000465")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0.25f, 5.5f)]
    private float _blurSize = 1f;

    [Token(Token = "0x4000466")]
    [FieldOffset(Offset = "0x3C")]
    [Space]
    [SerializeField]
    private Resolution _resolution;

    [Token(Token = "0x4000467")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(1f, 4f)]
    private int _blurIterations = 1;

    [Token(Token = "0x4000468")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private BlurType _blurType;

    [Token(Token = "0x170001A6")]
    public Shader Shader
    {
        [Token(Token = "0x60003D4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060003D4 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170001A7")]
    public float Threshold
    {
        [Token(Token = "0x60003D5")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060003D5 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._threshold;
        }
    }

    [Token(Token = "0x170001A8")]
    public float Intensity
    {
        [Token(Token = "0x60003D6")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060003D6 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x170001A9")]
    public float BlurSize
    {
        [Token(Token = "0x60003D7")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060003D7 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurSize;
        }
    }

    [Token(Token = "0x170001AA")]
    public Resolution GetResolution
    {
        [Token(Token = "0x60003D8")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get
        {
            // Reimplemented token=0x060003D8 nativeRVA=0x871A80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resolution;
        }
    }

    [Token(Token = "0x170001AB")]
    public int BlurIterations
    {
        [Token(Token = "0x60003D9")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x060003D9 nativeRVA=0x759E00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurIterations;
        }
    }

    [Token(Token = "0x170001AC")]
    public BlurType Blur
    {
        [Token(Token = "0x60003DA")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        get
        {
            // Reimplemented token=0x060003DA nativeRVA=0x954BF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurType;
        }
    }

    [Token(Token = "0x60003DB")]
    [Address(RVA = "0x4A24690", Offset = "0x4A23090", VA = "0x184A24690", Slot = "6")]
    protected override FastBloom CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060003DB; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        return new FastBloom(this);
    }

    [Token(Token = "0x60003DC")]
    [Address(RVA = "0x4A24830", Offset = "0x4A23230", VA = "0x184A24830")]
    public FastBloomProfile()
    {
        // Reimplemented token=0x060003DC; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
    }
}
