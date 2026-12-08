// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.HueFocusStructure;

[Token(Token = "0x2000073")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Hue Focus")]
public class HueFocusProfile : ImageEffectProfile<HueFocus>
{
    [Token(Token = "0x400035D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400035E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 360f)]
    private float _hue;

    [Token(Token = "0x400035F")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(1f, 180f)]
    private float _range;

    [Token(Token = "0x4000360")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _boost;

    [Token(Token = "0x4000361")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _amount;

    [Token(Token = "0x17000138")]
    public Shader Shader
    {
        [Token(Token = "0x60002EE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EE token=0x60002EE RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000139")]
    public float Hue
    {
        [Token(Token = "0x60002EF")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EF token=0x60002EF RVA=0x8AF510"); }
    }

    [Token(Token = "0x1700013A")]
    public float Range
    {
        [Token(Token = "0x60002F0")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F0 token=0x60002F0 RVA=0xCE5970"); }
    }

    [Token(Token = "0x1700013B")]
    public float Boost
    {
        [Token(Token = "0x60002F1")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F1 token=0x60002F1 RVA=0x715F00"); }
    }

    [Token(Token = "0x1700013C")]
    public float Amount
    {
        [Token(Token = "0x60002F2")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F2 token=0x60002F2 RVA=0x715F20"); }
    }

    [Token(Token = "0x60002F3")]
    [Address(RVA = "0x4A1A000", Offset = "0x4A18A00", VA = "0x184A1A000", Slot = "6")]
    protected override HueFocus CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F3 token=0x60002F3 RVA=0x4A1A000");
    }

    [Token(Token = "0x60002F4")]
    [Address(RVA = "0x4A1A180", Offset = "0x4A18B80", VA = "0x184A1A180")]
    public HueFocusProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F4 token=0x60002F4 RVA=0x4A1A180");
    }
}
