// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.PrecipitationOcclusionStructure;

[Token(Token = "0x2000185")]
[CreateAssetMenu(menuName = "RenderStack/Features/Precipitation Occlusion")]
public class PrecipitationOcclusionProfile : FeatureProfile<PrecipitationOcclusion>
{
    [Token(Token = "0x4000BD6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000BD7")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private EOcclusionDimensions _dimension;

    [Token(Token = "0x4000BD8")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _yBias;

    [Token(Token = "0x1700045F")]
    public Shader Shader
    {
        [Token(Token = "0x6000AA3")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA3 token=0x6000AA3 RVA=0x710A10"); }
    }

    [Token(Token = "0x17000460")]
    public EOcclusionDimensions Dimension
    {
        [Token(Token = "0x6000AA4")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA4 token=0x6000AA4 RVA=0x75EB90"); }
    }

    [Token(Token = "0x17000461")]
    public float YBias
    {
        [Token(Token = "0x6000AA5")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA5 token=0x6000AA5 RVA=0x8E9200"); }
    }

    [Token(Token = "0x6000AA6")]
    [Address(RVA = "0x4B03C50", Offset = "0x4B02650", VA = "0x184B03C50", Slot = "5")]
    protected override PrecipitationOcclusion CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA6 token=0x6000AA6 RVA=0x4B03C50");
    }

    [Token(Token = "0x6000AA7")]
    [Address(RVA = "0x4B03CE0", Offset = "0x4B026E0", VA = "0x184B03CE0")]
    public PrecipitationOcclusionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA7 token=0x6000AA7 RVA=0x4B03CE0");
    }
}
