// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.WettingStructure;

[Token(Token = "0x20000D8")]
[CreateAssetMenu(menuName = "RenderStack/Features/Wetting")]
public class WettingProfile : FeatureProfile<Wetting>
{
    [Token(Token = "0x40006C4")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40006C5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x40006C6")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Color _diffuseColor;

    [Token(Token = "0x40006C7")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Color _specColor;

    [Token(Token = "0x40006C8")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _wetBias;

    [Token(Token = "0x17000298")]
    public Shader Shader
    {
        [Token(Token = "0x60005E4")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060005E4 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000299")]
    public Color DiffuseColor
    {
        [Token(Token = "0x60005E5")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E5 token=0x60005E5 RVA=0xCD24C0"); }
    }

    [Token(Token = "0x1700029A")]
    public Color SpecColor
    {
        [Token(Token = "0x60005E6")]
        [Address(RVA = "0x8E9D10", Offset = "0x8E8710", VA = "0x1808E9D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E6 token=0x60005E6 RVA=0x8E9D10"); }
    }

    [Token(Token = "0x1700029B")]
    public float WetBias
    {
        [Token(Token = "0x60005E7")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x060005E7 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._wetBias;
        }
    }

    [Token(Token = "0x1700029C")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60005E8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060005E8 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x60005E9")]
    [Address(RVA = "0x4AB1650", Offset = "0x4AB0050", VA = "0x184AB1650", Slot = "5")]
    protected override Wetting CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E9 token=0x60005E9 RVA=0x4AB1650");
    }

    [Token(Token = "0x60005EA")]
    [Address(RVA = "0x4AB16B0", Offset = "0x4AB00B0", VA = "0x184AB16B0")]
    public WettingProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EA token=0x60005EA RVA=0x4AB16B0");
    }
}
