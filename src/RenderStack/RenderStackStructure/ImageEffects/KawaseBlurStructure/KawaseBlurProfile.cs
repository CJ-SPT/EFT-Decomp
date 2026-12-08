// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.KawaseBlurStructure;

[Token(Token = "0x200006C")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Kawase Blur")]
public class KawaseBlurProfile : ImageEffectProfile<KawaseBlur>
{
    [Token(Token = "0x4000339")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400033A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _intensity;

    [Token(Token = "0x400033B")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 4f)]
    private float _radius;

    [Token(Token = "0x400033C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(1f, 8f)]
    private int _iterations;

    [Token(Token = "0x400033D")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(1f, 4f)]
    private int _downsample;

    [Token(Token = "0x17000127")]
    public Shader Shader
    {
        [Token(Token = "0x60002C3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C3 token=0x60002C3 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000128")]
    public float Intensity
    {
        [Token(Token = "0x60002C4")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C4 token=0x60002C4 RVA=0x8AF510"); }
    }

    [Token(Token = "0x17000129")]
    public float Radius
    {
        [Token(Token = "0x60002C5")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C5 token=0x60002C5 RVA=0xCE5970"); }
    }

    [Token(Token = "0x1700012A")]
    public int Iterations
    {
        [Token(Token = "0x60002C6")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C6 token=0x60002C6 RVA=0x871A70"); }
    }

    [Token(Token = "0x1700012B")]
    public int Downsample
    {
        [Token(Token = "0x60002C7")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C7 token=0x60002C7 RVA=0x871A80"); }
    }

    [Token(Token = "0x60002C8")]
    [Address(RVA = "0x4A186A0", Offset = "0x4A170A0", VA = "0x184A186A0", Slot = "6")]
    protected override KawaseBlur CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C8 token=0x60002C8 RVA=0x4A186A0");
    }

    [Token(Token = "0x60002C9")]
    [Address(RVA = "0x4A18810", Offset = "0x4A17210", VA = "0x184A18810")]
    public KawaseBlurProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C9 token=0x60002C9 RVA=0x4A18810");
    }
}
