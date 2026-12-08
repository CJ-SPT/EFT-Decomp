// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FisheyeStructure;

[Token(Token = "0x2000086")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Fisheye")]
public class FisheyeProfile : ImageEffectProfile<Fisheye>
{
    [Token(Token = "0x4000419")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400041A")]
    [FieldOffset(Offset = "0x30")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _intensity = 1f;

    [Token(Token = "0x400041B")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _strengthX = 0.05f;

    [Token(Token = "0x400041C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _strengthY = 0.05f;

    [Token(Token = "0x17000182")]
    public Shader Shader
    {
        [Token(Token = "0x6000382")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000382 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000183")]
    public float Intensity
    {
        [Token(Token = "0x6000383")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06000383 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x17000184")]
    public float StrengthX
    {
        [Token(Token = "0x6000384")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000384 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strengthX;
        }
    }

    [Token(Token = "0x17000185")]
    public float StrengthY
    {
        [Token(Token = "0x6000385")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000385 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strengthY;
        }
    }

    [Token(Token = "0x6000386")]
    [Address(RVA = "0x4A211C0", Offset = "0x4A1FBC0", VA = "0x184A211C0", Slot = "6")]
    protected override Fisheye CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000386; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        return new Fisheye(this);
    }

    [Token(Token = "0x6000387")]
    [Address(RVA = "0x4A21220", Offset = "0x4A1FC20", VA = "0x184A21220")]
    public FisheyeProfile()
    {
        // Reimplemented token=0x06000387; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
    }
}
