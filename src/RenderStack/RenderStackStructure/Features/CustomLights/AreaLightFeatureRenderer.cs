// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000336")]
public sealed class AreaLightFeatureRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001591")]
    [FieldOffset(Offset = "0x10")]
    private readonly AreaLightFeature _feature;

    [Token(Token = "0x4001592")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4001593")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4001594")]
    [FieldOffset(Offset = "0x28")]
    private readonly int _keywordMask;

    [Token(Token = "0x4001595")]
    [FieldOffset(Offset = "0x30")]
    private RenderTargetIdentifier _recordedTarget;

    [Token(Token = "0x4001596")]
    [FieldOffset(Offset = "0x58")]
    private int _recordedCommandVersion;

    [Token(Token = "0x4001597")]
    [FieldOffset(Offset = "0x60")]
    private IBaseLightDrawer<AreaLight> _recordedDrawer;

    [Token(Token = "0x4001598")]
    [FieldOffset(Offset = "0x68")]
    private bool _hasRecorded;

    [Token(Token = "0x1700080A")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001581")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001581 token=0x6001581 RVA=0xB5B000"); }
    }

    [Token(Token = "0x1700080B")]
    internal Camera Camera
    {
        [Token(Token = "0x6001582")]
        [Address(RVA = "0x1B39C60", Offset = "0x1B38660", VA = "0x181B39C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001582 token=0x6001582 RVA=0x1B39C60"); }
    }

    [Token(Token = "0x6001583")]
    [Address(RVA = "0x4A3F0E0", Offset = "0x4A3DAE0", VA = "0x184A3F0E0")]
    public AreaLightFeatureRenderer(AreaLightFeature feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001583 token=0x6001583 RVA=0x4A3F0E0");
    }

    [Token(Token = "0x6001584")]
    [Address(RVA = "0x4A3F420", Offset = "0x4A3DE20", VA = "0x184A3F420", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001584 token=0x6001584 RVA=0x4A3F420");
    }

    [Token(Token = "0x6001585")]
    [Address(RVA = "0x4A3F4C0", Offset = "0x4A3DEC0", VA = "0x184A3F4C0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001585 token=0x6001585 RVA=0x4A3F4C0");
    }

    [Token(Token = "0x6001586")]
    [Address(RVA = "0x4A3F900", Offset = "0x4A3E300", VA = "0x184A3F900", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001586 token=0x6001586 RVA=0x4A3F900");
    }

    [Token(Token = "0x6001587")]
    [Address(RVA = "0x4A3F910", Offset = "0x4A3E310", VA = "0x184A3F910")]
    private bool NeedRecord(RenderTargetIdentifier target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001587 token=0x6001587 RVA=0x4A3F910");
    }
}
