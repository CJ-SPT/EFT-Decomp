// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002B0")]
internal sealed class DistantShadowsRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001219")]
    [FieldOffset(Offset = "0x10")]
    private readonly DistantShadows _feature;

    [Token(Token = "0x400121A")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x400121B")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _setup;

    [Token(Token = "0x400121C")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _cleanup;

    [Token(Token = "0x400121D")]
    [FieldOffset(Offset = "0x30")]
    private CommandBuffer _update;

    [Token(Token = "0x400121E")]
    [FieldOffset(Offset = "0x38")]
    private bool _disposed;

    [Token(Token = "0x1700072E")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001241")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001241 token=0x6001241 RVA=0xB5B000"); }
    }

    [Token(Token = "0x1700072F")]
    internal bool IsActive
    {
        [Token(Token = "0x6001242")]
        [Address(RVA = "0x4B73140", Offset = "0x4B71B40", VA = "0x184B73140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001242 token=0x6001242 RVA=0x4B73140"); }
    }

    [Token(Token = "0x17000730")]
    internal Camera Camera
    {
        [Token(Token = "0x6001243")]
        [Address(RVA = "0x1B39C60", Offset = "0x1B38660", VA = "0x181B39C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001243 token=0x6001243 RVA=0x1B39C60"); }
    }

    [Token(Token = "0x17000731")]
    internal RenderStackStructure.Data.CameraType CameraType
    {
        [Token(Token = "0x6001244")]
        [Address(RVA = "0x498ADF0", Offset = "0x49897F0", VA = "0x18498ADF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001244 token=0x6001244 RVA=0x498ADF0"); }
    }

    [Token(Token = "0x6001245")]
    [Address(RVA = "0x4B731F0", Offset = "0x4B71BF0", VA = "0x184B731F0")]
    public DistantShadowsRenderer(DistantShadows feature, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001245 token=0x6001245 RVA=0x4B731F0");
    }

    [Token(Token = "0x6001246")]
    [Address(RVA = "0x4B73590", Offset = "0x4B71F90", VA = "0x184B73590", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001246 token=0x6001246 RVA=0x4B73590");
    }

    [Token(Token = "0x6001247")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001247 token=0x6001247 RVA=0x6C2000");
    }

    [Token(Token = "0x6001248")]
    [Address(RVA = "0x4B736C0", Offset = "0x4B720C0", VA = "0x184B736C0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001248 token=0x6001248 RVA=0x4B736C0");
    }

    [Token(Token = "0x6001249")]
    [Address(RVA = "0x4B73800", Offset = "0x4B72200", VA = "0x184B73800")]
    internal void SetUpdate(CommandBuffer update)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001249 token=0x6001249 RVA=0x4B73800");
    }
}
