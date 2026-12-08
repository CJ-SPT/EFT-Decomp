// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.StencilShadowsStructure.Other;

[Serializable]
[Token(Token = "0x2000151")]
public class CullingSettings
{
    [Token(Token = "0x4000A64")]
    [FieldOffset(Offset = "0x10")]
    public float Distance;

    [Token(Token = "0x4000A65")]
    [FieldOffset(Offset = "0x14")]
    public float FadeLength;

    [Token(Token = "0x4000A66")]
    [FieldOffset(Offset = "0x18")]
    private float _maxSqrtDistance;

    [Token(Token = "0x4000A67")]
    [FieldOffset(Offset = "0x1C")]
    private float _minSqrtDistance;

    [Token(Token = "0x4000A68")]
    [FieldOffset(Offset = "0x20")]
    private float _invSqrtDistRange;

    [Token(Token = "0x6000913")]
    [Address(RVA = "0x1FC2B50", Offset = "0x1FC1550", VA = "0x181FC2B50")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000913 token=0x6000913 RVA=0x1FC2B50");
    }

    [Token(Token = "0x6000914")]
    [Address(RVA = "0x1FC2B90", Offset = "0x1FC1590", VA = "0x181FC2B90")]
    public bool PassCulling(float sqrtDistance, out float fadeValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000914 token=0x6000914 RVA=0x1FC2B90");
    }

    [Token(Token = "0x6000915")]
    [Address(RVA = "0x1FC2BD0", Offset = "0x1FC15D0", VA = "0x181FC2BD0")]
    public CullingSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000915 token=0x6000915 RVA=0x1FC2BD0");
    }
}
