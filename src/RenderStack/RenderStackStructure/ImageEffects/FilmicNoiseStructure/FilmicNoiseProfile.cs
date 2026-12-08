// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FilmicNoiseStructure;

[Token(Token = "0x200008A")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Filmic Noise")]
public class FilmicNoiseProfile : ImageEffectProfile<FilmicNoise>
{
    [Token(Token = "0x4000428")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Texture2D _texture;

    [Token(Token = "0x4000429")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _intensity;

    [Token(Token = "0x400042A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x17000188")]
    public Texture2D Texture
    {
        [Token(Token = "0x6000391")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000391 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._texture;
        }
    }

    [Token(Token = "0x17000189")]
    public float Intensity
    {
        [Token(Token = "0x6000392")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06000392 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x1700018A")]
    public Shader Shader
    {
        [Token(Token = "0x6000393")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000393 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x6000394")]
    [Address(RVA = "0x4A21E10", Offset = "0x4A20810", VA = "0x184A21E10", Slot = "6")]
    protected override FilmicNoise CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000394 token=0x6000394 RVA=0x4A21E10");
    }

    [Token(Token = "0x6000395")]
    [Address(RVA = "0x4A21E80", Offset = "0x4A20880", VA = "0x184A21E80")]
    public FilmicNoiseProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000395 token=0x6000395 RVA=0x4A21E80");
    }
}
