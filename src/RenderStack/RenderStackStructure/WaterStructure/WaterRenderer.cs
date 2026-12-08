// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.SnowStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x200010F")]
public class WaterRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000875")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4000876")]
    [FieldOffset(Offset = "0x18")]
    private readonly Water _feature;

    [Token(Token = "0x4000877")]
    [FieldOffset(Offset = "0x20")]
    private readonly Snow _snow;

    [Token(Token = "0x4000878")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _waterEffectsCommandBuffer;

    [Token(Token = "0x4000879")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _waterCommandBuffer;

    [Token(Token = "0x400087A")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _underwaterCommandBuffer;

    [Token(Token = "0x400087B")]
    [FieldOffset(Offset = "0x40")]
    private readonly WaterEffects _waterEffects;

    [Token(Token = "0x400087C")]
    [FieldOffset(Offset = "0x48")]
    private readonly WaterSurface _waterSurface;

    [Token(Token = "0x400087D")]
    [FieldOffset(Offset = "0x50")]
    private readonly Underwater _underwater;

    [Token(Token = "0x400087E")]
    [FieldOffset(Offset = "0x58")]
    private bool _recorded;

    [Token(Token = "0x1700031C")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000755")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000755 token=0x6000755 RVA=0xB5B000"); }
    }

    [Token(Token = "0x6000756")]
    [Address(RVA = "0x4ACA2D0", Offset = "0x4AC8CD0", VA = "0x184ACA2D0")]
    public WaterRenderer(FeatureContext featureContext, Water feature, Snow snow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000756 token=0x6000756 RVA=0x4ACA2D0");
    }

    [Token(Token = "0x6000757")]
    [Address(RVA = "0x4ACA9C0", Offset = "0x4AC93C0", VA = "0x184ACA9C0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000757 token=0x6000757 RVA=0x4ACA9C0");
    }

    [Token(Token = "0x6000758")]
    [Address(RVA = "0x4ACB360", Offset = "0x4AC9D60", VA = "0x184ACB360", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000758 token=0x6000758 RVA=0x4ACB360");
    }

    [Token(Token = "0x6000759")]
    [Address(RVA = "0xD4D0D0", Offset = "0xD4BAD0", VA = "0x180D4D0D0", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000759 token=0x6000759 RVA=0xD4D0D0");
    }
}
