// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.StencilShadowsStructure.SceneObjects;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.StencilShadowsStructure;

[Token(Token = "0x200014D")]
public class StencilShadowsRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000A2A")]
    private const float MinFogPortalAlpha = 0.82f;

    [Token(Token = "0x4000A2B")]
    private const string StencilShadowsMarkerName = "StencilShadows";

    [Token(Token = "0x4000A2C")]
    private const string StencilAnalyticSourcesMarkerName = "AnalyticSources";

    [Token(Token = "0x4000A2D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int CullID;

    [Token(Token = "0x4000A2E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ZTestID;

    [Token(Token = "0x4000A2F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int CullingFade;

    [Token(Token = "0x4000A30")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int StencilValueId;

    [Token(Token = "0x4000A31")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int ShadowId;

    [Token(Token = "0x4000A32")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int StencilAmbientColorId;

    [Token(Token = "0x4000A33")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int StencilFogAttenuationId;

    [Token(Token = "0x4000A34")]
    [FieldOffset(Offset = "0x10")]
    private readonly StencilShadows _stencilShadows;

    [Token(Token = "0x4000A35")]
    [FieldOffset(Offset = "0x18")]
    private readonly StencilShadowsProfile _profile;

    [Token(Token = "0x4000A36")]
    [FieldOffset(Offset = "0x20")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4000A37")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4000A38")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _depthWriteMaterial;

    [Token(Token = "0x4000A39")]
    [FieldOffset(Offset = "0x38")]
    private readonly Material _clearStencilMaterial;

    [Token(Token = "0x4000A3A")]
    [FieldOffset(Offset = "0x40")]
    private readonly Material _writeStencilMaterial;

    [Token(Token = "0x4000A3B")]
    [FieldOffset(Offset = "0x48")]
    private readonly Material _analyticSourceMaterial;

    [Token(Token = "0x4000A3C")]
    [FieldOffset(Offset = "0x50")]
    private readonly Mesh _quadMesh;

    [Token(Token = "0x4000A3D")]
    [FieldOffset(Offset = "0x58")]
    private readonly Mesh _qubeMesh;

    [Token(Token = "0x4000A3E")]
    [FieldOffset(Offset = "0x60")]
    private readonly List<StencilShadow> _shadows;

    [Token(Token = "0x4000A3F")]
    [FieldOffset(Offset = "0x68")]
    private readonly List<AnalyticSource> _sources;

    [Token(Token = "0x4000A40")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _texture;

    [Token(Token = "0x170003C4")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60008F5")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F5 token=0x60008F5 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x60008F6")]
    [Address(RVA = "0x4AE7B00", Offset = "0x4AE6500", VA = "0x184AE7B00")]
    public StencilShadowsRenderer(StencilShadows stencilShadows, StencilShadowsProfile profile, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F6 token=0x60008F6 RVA=0x4AE7B00");
    }

    [Token(Token = "0x60008F7")]
    [Address(RVA = "0x4AE81D0", Offset = "0x4AE6BD0", VA = "0x184AE81D0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F7 token=0x60008F7 RVA=0x4AE81D0");
    }

    [Token(Token = "0x60008F8")]
    [Address(RVA = "0x4AE82B0", Offset = "0x4AE6CB0", VA = "0x184AE82B0", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F8 token=0x60008F8 RVA=0x4AE82B0");
    }

    [Token(Token = "0x60008F9")]
    [Address(RVA = "0x4AE82C0", Offset = "0x4AE6CC0", VA = "0x184AE82C0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F9 token=0x60008F9 RVA=0x4AE82C0");
    }

    [Token(Token = "0x60008FA")]
    [Address(RVA = "0x4AE8400", Offset = "0x4AE6E00", VA = "0x184AE8400")]
    private void ResetTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008FA token=0x60008FA RVA=0x4AE8400");
    }

    [Token(Token = "0x60008FB")]
    [Address(RVA = "0x4AE85B0", Offset = "0x4AE6FB0", VA = "0x184AE85B0")]
    private void InitStencilBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008FB token=0x60008FB RVA=0x4AE85B0");
    }

    [Token(Token = "0x60008FC")]
    [Address(RVA = "0x4AE8960", Offset = "0x4AE7360", VA = "0x184AE8960")]
    private void DrawStencilShadows(Vector3 camPos, Plane[] frustumPlanes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008FC token=0x60008FC RVA=0x4AE8960");
    }

    [Token(Token = "0x60008FD")]
    [Address(RVA = "0x4AE8BF0", Offset = "0x4AE75F0", VA = "0x184AE8BF0")]
    private void DrawStencilShadow(StencilShadow ss, Vector3 camPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008FD token=0x60008FD RVA=0x4AE8BF0");
    }

    [Token(Token = "0x60008FE")]
    [Address(RVA = "0x4AE9070", Offset = "0x4AE7A70", VA = "0x184AE9070")]
    private void DrawAnalyticSources(Vector3 camPos, Plane[] frustumPlanes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008FE token=0x60008FE RVA=0x4AE9070");
    }

    [Token(Token = "0x60008FF")]
    [Address(RVA = "0x4AE9250", Offset = "0x4AE7C50", VA = "0x184AE9250")]
    private void DrawAnalyticSource(AnalyticSource source, Vector3 camPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008FF token=0x60008FF RVA=0x4AE9250");
    }

    [Token(Token = "0x6000900")]
    [Address(RVA = "0x4AE9820", Offset = "0x4AE8220", VA = "0x184AE9820")]
    static StencilShadowsRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000900 token=0x6000900 RVA=0x4AE9820");
    }
}
