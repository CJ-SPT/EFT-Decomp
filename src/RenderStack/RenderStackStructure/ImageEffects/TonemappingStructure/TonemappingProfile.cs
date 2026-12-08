// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TonemappingStructure;

[Token(Token = "0x200004B")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Tonemapping")]
public class TonemappingProfile : ImageEffectProfile<Tonemapping>
{
    [Token(Token = "0x4000204")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000205")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TonemapType _tonemapType;

    [Token(Token = "0x4000206")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Vector3 _values;

    [Token(Token = "0x4000207")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector3 _secondaryToneValues;

    [Token(Token = "0x4000208")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private Vector4 _shadowToneValues;

    [Token(Token = "0x1700009E")]
    public Shader Shader
    {
        [Token(Token = "0x6000195")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000195 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700009F")]
    public TonemapType TonemapType
    {
        [Token(Token = "0x6000196")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06000196 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._tonemapType;
        }
    }

    [Token(Token = "0x170000A0")]
    public Vector3 Values
    {
        [Token(Token = "0x6000197")]
        [Address(RVA = "0xDC7250", Offset = "0xDC5C50", VA = "0x180DC7250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000197 token=0x6000197 RVA=0xDC7250"); }
    }

    [Token(Token = "0x170000A1")]
    public Vector3 SecondaryToneValues
    {
        [Token(Token = "0x6000198")]
        [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000198 token=0x6000198 RVA=0x1B05210"); }
    }

    [Token(Token = "0x170000A2")]
    public Vector4 ShadowToneValues
    {
        [Token(Token = "0x6000199")]
        [Address(RVA = "0x1F5DD90", Offset = "0x1F5C790", VA = "0x181F5DD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000199 token=0x6000199 RVA=0x1F5DD90"); }
    }

    [Token(Token = "0x600019A")]
    [Address(RVA = "0x4A0B520", Offset = "0x4A09F20", VA = "0x184A0B520", Slot = "6")]
    protected override Tonemapping CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600019A token=0x600019A RVA=0x4A0B520");
    }

    [Token(Token = "0x600019B")]
    [Address(RVA = "0x4A0B590", Offset = "0x4A09F90", VA = "0x184A0B590")]
    public TonemappingProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600019B token=0x600019B RVA=0x4A0B590");
    }
}
