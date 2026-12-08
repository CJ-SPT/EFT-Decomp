// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Water;

[Token(Token = "0x200223D")]
public class WaterSurfaceRenderer : IWaterRenderer, IWaterDrawingResults
{
    [Token(Token = "0x400C500")]
    [FieldOffset(Offset = "0x10")]
    private readonly WaterProperties _properties;

    [Token(Token = "0x400C501")]
    [FieldOffset(Offset = "0x18")]
    private IReadOnlyList<WaterDrawingResults> _drawingResults;

    [Token(Token = "0x400C502")]
    [FieldOffset(Offset = "0x20")]
    private RenderTargetIdentifier[] _mrt;

    [Token(Token = "0x17001FA4")]
    public bool Enabled
    {
        [Token(Token = "0x600DC77")]
        [Address(RVA = "0xBFF220", Offset = "0xBFDC20", VA = "0x180BFF220", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC77 token=0x600DC77 RVA=0xBFF220"); }
    }

    [Token(Token = "0x600DC78")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public WaterSurfaceRenderer(WaterProperties properties)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC78 token=0x600DC78 RVA=0x700780");
    }

    [Token(Token = "0x600DC79")]
    [Address(RVA = "0xBFF3C0", Offset = "0xBFDDC0", VA = "0x180BFF3C0", Slot = "5")]
    public void Render(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC79 token=0x600DC79 RVA=0xBFF3C0");
    }

    [Token(Token = "0x600DC7A")]
    [Address(RVA = "0xBFF520", Offset = "0xBFDF20", VA = "0x180BFF520")]
    public void Configure(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC7A token=0x600DC7A RVA=0xBFF520");
    }

    [Token(Token = "0x600DC7B")]
    [Address(RVA = "0xBFFC10", Offset = "0xBFE610", VA = "0x180BFFC10", Slot = "6")]
    public void Cleanup(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC7B token=0x600DC7B RVA=0xBFFC10");
    }

    [Token(Token = "0x600DC7C")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "7")]
    public void SetDrawingResults(IReadOnlyList<WaterDrawingResults> results)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC7C token=0x600DC7C RVA=0x759C30");
    }

    [Token(Token = "0x600DC7D")]
    [Address(RVA = "0xBFFD50", Offset = "0xBFE750", VA = "0x180BFFD50")]
    private void RenderFrontFace(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC7D token=0x600DC7D RVA=0xBFFD50");
    }

    [Token(Token = "0x600DC7E")]
    [Address(RVA = "0xC00150", Offset = "0xBFEB50", VA = "0x180C00150")]
    private void RenderRestoreFrontFace(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC7E token=0x600DC7E RVA=0xC00150");
    }

    [Token(Token = "0x600DC7F")]
    [Address(RVA = "0xC005B0", Offset = "0xBFEFB0", VA = "0x180C005B0")]
    private void Update(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC7F token=0x600DC7F RVA=0xC005B0");
    }

    [Token(Token = "0x600DC80")]
    [Address(RVA = "0xC007C0", Offset = "0xBFF1C0", VA = "0x180C007C0")]
    private void SetupRenderTargets(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC80 token=0x600DC80 RVA=0xC007C0");
    }
}
