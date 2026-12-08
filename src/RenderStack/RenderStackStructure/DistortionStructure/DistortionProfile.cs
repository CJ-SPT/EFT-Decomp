// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.DistortionStructure;

[Token(Token = "0x20002A3")]
[CreateAssetMenu(menuName = "RenderStack/Features/Distortion")]
public class DistortionProfile : FeatureProfile<Distortion>
{
    [Token(Token = "0x40011A8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _drawRenderers;

    [Token(Token = "0x40011A9")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _distortionPoint;

    [Token(Token = "0x40011AA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40011AB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _distortion;

    [Token(Token = "0x40011AC")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(1f, 4f)]
    public int _blurIterations;

    [Token(Token = "0x17000700")]
    public InjectionPoint DrawRenderers
    {
        [Token(Token = "0x60011BF")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BF token=0x60011BF RVA=0x710A10"); }
    }

    [Token(Token = "0x17000701")]
    public InjectionPoint DistortionPoint
    {
        [Token(Token = "0x60011C0")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C0 token=0x60011C0 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000702")]
    public Shader Shader
    {
        [Token(Token = "0x60011C1")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C1 token=0x60011C1 RVA=0x78C440"); }
    }

    [Token(Token = "0x17000703")]
    public float Distortion
    {
        [Token(Token = "0x60011C2")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C2 token=0x60011C2 RVA=0x715F00"); }
    }

    [Token(Token = "0x17000704")]
    public int BlurIterations
    {
        [Token(Token = "0x60011C3")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C3 token=0x60011C3 RVA=0x871A80"); }
    }

    [Token(Token = "0x60011C4")]
    [Address(RVA = "0x4B69890", Offset = "0x4B68290", VA = "0x184B69890", Slot = "5")]
    protected override Distortion CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C4 token=0x60011C4 RVA=0x4B69890");
    }

    [Token(Token = "0x60011C5")]
    [Address(RVA = "0x4B699E0", Offset = "0x4B683E0", VA = "0x184B699E0")]
    public DistortionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C5 token=0x60011C5 RVA=0x4B699E0");
    }
}
