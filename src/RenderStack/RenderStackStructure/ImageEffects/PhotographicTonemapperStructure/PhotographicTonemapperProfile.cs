// NATIVE-BACKED GAME SOURCE. Tone-mapping and curve behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-tone-mapping-recovery.json; evidence/renderstack-tone-mapping-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.PhotographicTonemapperStructure;

[Token(Token = "0x2000061")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Photographic Tonemapper")]
public class PhotographicTonemapperProfile : ImageEffectProfile<PhotographicTonemapper>
{
    [Token(Token = "0x40002F8")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40002F9")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Mode _mode;

    [Token(Token = "0x40002FA")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private AdaptiveTexSize _adaptiveTextureSize;

    [Token(Token = "0x40002FB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _curve;

    [Token(Token = "0x40002FC")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _exposure;

    [Token(Token = "0x40002FD")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _middleGrey;

    [Token(Token = "0x40002FE")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _white;

    [Token(Token = "0x40002FF")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _adaptionSpeed;

    [Token(Token = "0x17000107")]
    public Shader Shader
    {
        [Token(Token = "0x600026A")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600026A nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000108")]
    public Mode Mode
    {
        [Token(Token = "0x600026B")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x0600026B nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mode;
        }
    }

    [Token(Token = "0x17000109")]
    public AnimationCurve Curve
    {
        [Token(Token = "0x600026C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600026C nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._curve;
        }
    }

    [Token(Token = "0x1700010A")]
    public float Exposure
    {
        [Token(Token = "0x600026D")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x0600026D nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._exposure;
        }
    }

    [Token(Token = "0x1700010B")]
    public float MiddleGrey
    {
        [Token(Token = "0x600026E")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x0600026E nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._middleGrey;
        }
    }

    [Token(Token = "0x1700010C")]
    public float White
    {
        [Token(Token = "0x600026F")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x0600026F nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._white;
        }
    }

    [Token(Token = "0x1700010D")]
    public float AdaptionSpeed
    {
        [Token(Token = "0x6000270")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06000270 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._adaptionSpeed;
        }
    }

    [Token(Token = "0x1700010E")]
    public AdaptiveTexSize AdaptiveTextureSize
    {
        [Token(Token = "0x6000271")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        get
        {
            // Reimplemented token=0x06000271 nativeRVA=0x70EAD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._adaptiveTextureSize;
        }
    }

    [Token(Token = "0x6000272")]
    [Address(RVA = "0x4A145D0", Offset = "0x4A12FD0", VA = "0x184A145D0", Slot = "6")]
    protected override PhotographicTonemapper CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000272; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        return new PhotographicTonemapper(this);
    }

    [Token(Token = "0x6000273")]
    [Address(RVA = "0x4A14630", Offset = "0x4A13030", VA = "0x184A14630")]
    public PhotographicTonemapperProfile()
    {
        // Reimplemented token=0x06000273; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
    }
}
