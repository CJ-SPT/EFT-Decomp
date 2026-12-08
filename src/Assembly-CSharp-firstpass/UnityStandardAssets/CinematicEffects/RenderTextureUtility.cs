// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.CinematicEffects;

[Token(Token = "0x2000065")]
public class RenderTextureUtility
{
    [Token(Token = "0x40002EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private List<RenderTexture> m_TemporaryRTs;

    [Token(Token = "0x600017F")]
    [Address(RVA = "0x6F74B0", Offset = "0x6F5EB0", VA = "0x1806F74B0")]
    public RenderTexture GetTemporaryRenderTexture(
        int width,
        int height,
        [Optional] [DefaultParameterValue(0)] int depthBuffer,
        [Optional] [MetadataOffset(Offset = "0x2986FE")] FilterMode filterMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600017F token=0x600017F RVA=0x6F74B0");
    }

    [Token(Token = "0x6000180")]
    [Address(RVA = "0x6F75D0", Offset = "0x6F5FD0", VA = "0x1806F75D0")]
    public void ReleaseTemporaryRenderTexture(RenderTexture rt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000180 token=0x6000180 RVA=0x6F75D0");
    }

    [Token(Token = "0x6000181")]
    [Address(RVA = "0x6F7800", Offset = "0x6F6200", VA = "0x1806F7800")]
    public void ReleaseAllTemporaryRenderTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000181 token=0x6000181 RVA=0x6F7800");
    }

    [Token(Token = "0x6000182")]
    [Address(RVA = "0x6F7990", Offset = "0x6F6390", VA = "0x1806F7990")]
    public RenderTextureUtility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000182 token=0x6000182 RVA=0x6F7990");
    }
}
