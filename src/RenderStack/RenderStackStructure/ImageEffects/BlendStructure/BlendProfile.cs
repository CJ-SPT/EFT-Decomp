// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.BlendStructure;

[Token(Token = "0x20000D0")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Blend")]
public class BlendProfile : ImageEffectProfile<Blend>
{
    [Token(Token = "0x40006A0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40006A1")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture _texture;

    [Token(Token = "0x40006A2")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _amount;

    [Token(Token = "0x40006A3")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private BlendMode _mode;

    [Token(Token = "0x17000287")]
    public Shader Shader
    {
        [Token(Token = "0x60005BE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060005BE nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000288")]
    public Texture Texture
    {
        [Token(Token = "0x60005BF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060005BF nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._texture;
        }
    }

    [Token(Token = "0x17000289")]
    public float Amount
    {
        [Token(Token = "0x60005C0")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060005C0 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._amount;
        }
    }

    [Token(Token = "0x1700028A")]
    public BlendMode Mode
    {
        [Token(Token = "0x60005C1")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get
        {
            // Reimplemented token=0x060005C1 nativeRVA=0x871A80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mode;
        }
    }

    [Token(Token = "0x60005C2")]
    [Address(RVA = "0x4AAF240", Offset = "0x4AADC40", VA = "0x184AAF240", Slot = "6")]
    protected override Blend CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005C2 token=0x60005C2 RVA=0x4AAF240");
    }

    [Token(Token = "0x60005C3")]
    [Address(RVA = "0x4AAF3C0", Offset = "0x4AADDC0", VA = "0x184AAF3C0")]
    public BlendProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005C3 token=0x60005C3 RVA=0x4AAF3C0");
    }
}
