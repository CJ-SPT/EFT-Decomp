// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure;

[Token(Token = "0x2000020")]
public interface IUpscaler
{
    [Token(Token = "0x1700002A")]
    DynamicRenderTarget HighResTarget
    {
        [Token(Token = "0x6000089")]
        get;
    }

    [Token(Token = "0x1700002B")]
    DynamicRenderTarget LowResTarget
    {
        [Token(Token = "0x600008A")]
        get;
    }

    [Token(Token = "0x1700002C")]
    DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600008B")]
        get;
    }

    [Token(Token = "0x1700002D")]
    InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600008C")]
        get;
    }

    [Token(Token = "0x600008D")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
    bool IsEmpty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008D token=0x600008D RVA=0x6C3680");
    }

    [Token(Token = "0x600008E")]
    void PrepareRender(FeatureContext featureContext);

    [Token(Token = "0x600008F")]
    void Render(FeatureContext featureContext);

    [Token(Token = "0x6000090")]
    void Dispose();

    [Token(Token = "0x6000091")]
    void NotifySizeChanged(Vector2Int newSize);
}
