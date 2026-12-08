// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.RadialBlurStructure;

[Token(Token = "0x200005D")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Radial Blur")]
public class RadialBlurProfile : ImageEffectProfile<RadialBlur>
{
    [Token(Token = "0x40002CF")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40002D0")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _amount;

    [Token(Token = "0x40002D1")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _maxAmount;

    [Token(Token = "0x40002D2")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(2f, 24f)]
    private int _samples;

    [Token(Token = "0x40002D3")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Vector2 _center;

    [Token(Token = "0x40002D4")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private int _quality;

    [Token(Token = "0x170000FA")]
    public Shader Shader
    {
        [Token(Token = "0x6000245")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000245 token=0x6000245 RVA=0x7246A0"); }
    }

    [Token(Token = "0x170000FB")]
    public float Amount
    {
        [Token(Token = "0x6000246")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000246 token=0x6000246 RVA=0x8AF510"); }
    }

    [Token(Token = "0x170000FC")]
    public float MaxAmount
    {
        [Token(Token = "0x6000247")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000247 token=0x6000247 RVA=0xCE5970"); }
    }

    [Token(Token = "0x170000FD")]
    public int Samples
    {
        [Token(Token = "0x6000248")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000248 token=0x6000248 RVA=0x871A70"); }
    }

    [Token(Token = "0x170000FE")]
    public Vector2 Center
    {
        [Token(Token = "0x6000249")]
        [Address(RVA = "0xE289D0", Offset = "0xE273D0", VA = "0x180E289D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000249 token=0x6000249 RVA=0xE289D0"); }
    }

    [Token(Token = "0x170000FF")]
    public int Quality
    {
        [Token(Token = "0x600024A")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024A token=0x600024A RVA=0x954BF0"); }
    }

    [Token(Token = "0x600024B")]
    [Address(RVA = "0x4A11990", Offset = "0x4A10390", VA = "0x184A11990", Slot = "6")]
    protected override RadialBlur CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024B token=0x600024B RVA=0x4A11990");
    }

    [Token(Token = "0x600024C")]
    [Address(RVA = "0x4A11B20", Offset = "0x4A10520", VA = "0x184A11B20")]
    public RadialBlurProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024C token=0x600024C RVA=0x4A11B20");
    }
}
