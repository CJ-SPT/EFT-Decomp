// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x200033F")]
public sealed class TubeLightFeatureRenderer : IFeatureRenderer
{
    [Token(Token = "0x40015BE")]
    [FieldOffset(Offset = "0x10")]
    private readonly TubeLightFeature _feature;

    [Token(Token = "0x40015BF")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x40015C0")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x40015C1")]
    [FieldOffset(Offset = "0x28")]
    private readonly int _keywordMask;

    [Token(Token = "0x40015C2")]
    [FieldOffset(Offset = "0x30")]
    private RenderTargetIdentifier _recordedTarget;

    [Token(Token = "0x40015C3")]
    [FieldOffset(Offset = "0x58")]
    private int _recordedCommandVersion;

    [Token(Token = "0x40015C4")]
    [FieldOffset(Offset = "0x60")]
    private IBaseLightDrawer<TubeLight> _recordedDrawer;

    [Token(Token = "0x40015C5")]
    [FieldOffset(Offset = "0x68")]
    private bool _hasRecorded;

    [Token(Token = "0x17000816")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60015C4")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C4 token=0x60015C4 RVA=0xB5B000"); }
    }

    [Token(Token = "0x17000817")]
    internal Camera Camera
    {
        [Token(Token = "0x60015C5")]
        [Address(RVA = "0x1B39C60", Offset = "0x1B38660", VA = "0x181B39C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C5 token=0x60015C5 RVA=0x1B39C60"); }
    }

    [Token(Token = "0x60015C6")]
    [Address(RVA = "0x4A43240", Offset = "0x4A41C40", VA = "0x184A43240")]
    public TubeLightFeatureRenderer(TubeLightFeature feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C6 token=0x60015C6 RVA=0x4A43240");
    }

    [Token(Token = "0x60015C7")]
    [Address(RVA = "0x4A43580", Offset = "0x4A41F80", VA = "0x184A43580", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C7 token=0x60015C7 RVA=0x4A43580");
    }

    [Token(Token = "0x60015C8")]
    [Address(RVA = "0x4A43620", Offset = "0x4A42020", VA = "0x184A43620", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C8 token=0x60015C8 RVA=0x4A43620");
    }

    [Token(Token = "0x60015C9")]
    [Address(RVA = "0x4A3F900", Offset = "0x4A3E300", VA = "0x184A3F900", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C9 token=0x60015C9 RVA=0x4A3F900");
    }

    [Token(Token = "0x60015CA")]
    [Address(RVA = "0x4A43A60", Offset = "0x4A42460", VA = "0x184A43A60")]
    private bool NeedRecord(RenderTargetIdentifier target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015CA token=0x60015CA RVA=0x4A43A60");
    }
}
