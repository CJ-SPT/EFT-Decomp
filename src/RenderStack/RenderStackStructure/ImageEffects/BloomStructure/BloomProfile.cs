// NATIVE-BACKED GAME SOURCE. Classic and Fast Bloom; original reviewed leaves retained.
// Evidence: evidence/renderstack-bloom-pair-recovery.json; evidence/renderstack-bloom-pair-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.BloomStructure;

[Token(Token = "0x20000C4")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Bloom")]
public class BloomProfile : ImageEffectProfile<Bloom>
{
    [Token(Token = "0x40005FB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private BloomScreenBlendMode _screenBlendMode = BloomScreenBlendMode.Add;

    [Token(Token = "0x40005FC")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private HDRBloomMode _hdr = HDRBloomMode.Off;

    [Token(Token = "0x40005FD")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _sepBlurSpread = 1.5f;

    [Token(Token = "0x40005FE")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _useSrcAlphaAsMask = 0.5f;

    [Token(Token = "0x40005FF")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _bloomIntensity = 1f;

    [Token(Token = "0x4000600")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _bloomThreshold = 0.5f;

    [Token(Token = "0x4000601")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(1f, 7f)]
    private int _bloomBlurIterations = 2;

    [Token(Token = "0x4000602")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Shader _separableBlurShader;

    [Token(Token = "0x4000603")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Shader _screenBlendShader;

    [Token(Token = "0x4000604")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Shader _brightPassFilterShader;

    [Token(Token = "0x17000248")]
    public BloomScreenBlendMode ScreenBlendMode
    {
        [Token(Token = "0x6000547")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x06000547 nativeRVA=0x75EB90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._screenBlendMode;
        }
    }

    [Token(Token = "0x17000249")]
    public HDRBloomMode Hdr
    {
        [Token(Token = "0x6000548")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get
        {
            // Reimplemented token=0x06000548 nativeRVA=0x871A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hdr;
        }
    }

    [Token(Token = "0x1700024A")]
    public float SepBlurSpread
    {
        [Token(Token = "0x6000549")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06000549 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sepBlurSpread;
        }
    }

    [Token(Token = "0x1700024B")]
    public float UseSrcAlphaAsMask
    {
        [Token(Token = "0x600054A")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x0600054A nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._useSrcAlphaAsMask;
        }
    }

    [Token(Token = "0x1700024C")]
    public float BloomIntensity
    {
        [Token(Token = "0x600054B")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x0600054B nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloomIntensity;
        }
    }

    [Token(Token = "0x1700024D")]
    public float BloomThreshold
    {
        [Token(Token = "0x600054C")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x0600054C nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloomThreshold;
        }
    }

    [Token(Token = "0x1700024E")]
    public int BloomBlurIterations
    {
        [Token(Token = "0x600054D")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x0600054D nativeRVA=0x759E00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloomBlurIterations;
        }
    }

    [Token(Token = "0x1700024F")]
    public Shader SeparableBlurShader
    {
        [Token(Token = "0x600054E")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600054E nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._separableBlurShader;
        }
    }

    [Token(Token = "0x17000250")]
    public Shader ScreenBlendShader
    {
        [Token(Token = "0x600054F")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600054F nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._screenBlendShader;
        }
    }

    [Token(Token = "0x17000251")]
    public Shader BrightPassFilterShader
    {
        [Token(Token = "0x6000550")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06000550 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._brightPassFilterShader;
        }
    }

    [Token(Token = "0x6000551")]
    [Address(RVA = "0x4AAA000", Offset = "0x4AA8A00", VA = "0x184AAA000", Slot = "6")]
    protected override Bloom CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000551; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        return new Bloom(context, this);
    }

    [Token(Token = "0x6000552")]
    [Address(RVA = "0x4AAA070", Offset = "0x4AA8A70", VA = "0x184AAA070")]
    public BloomProfile()
    {
        // Reimplemented token=0x06000552; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
    }
}
