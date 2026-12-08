// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TextureMaskStructure;

[Token(Token = "0x200004F")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Texture Mask")]
public class TextureMaskProfile : ImageEffectProfile<TextureMask>
{
    [Token(Token = "0x400021F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000220")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Color _color;

    [Token(Token = "0x4000221")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _stretch;

    [Token(Token = "0x170000A6")]
    public Shader Shader
    {
        [Token(Token = "0x60001AB")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060001AB nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170000A7")]
    public Color Color
    {
        [Token(Token = "0x60001AC")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AC token=0x60001AC RVA=0xCD24C0"); }
    }

    [Token(Token = "0x170000A8")]
    public bool Stretch
    {
        [Token(Token = "0x60001AD")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x060001AD nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._stretch;
        }
    }

    [Token(Token = "0x60001AE")]
    [Address(RVA = "0x4A0C3F0", Offset = "0x4A0ADF0", VA = "0x184A0C3F0", Slot = "6")]
    protected override TextureMask CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AE token=0x60001AE RVA=0x4A0C3F0");
    }

    [Token(Token = "0x60001AF")]
    [Address(RVA = "0x4A0C460", Offset = "0x4A0AE60", VA = "0x184A0C460")]
    public TextureMaskProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001AF token=0x60001AF RVA=0x4A0C460");
    }
}
