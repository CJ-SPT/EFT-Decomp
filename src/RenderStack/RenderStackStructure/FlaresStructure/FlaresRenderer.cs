// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x200028D")]
public class FlaresRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001142")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4001143")]
    [FieldOffset(Offset = "0x18")]
    private readonly BatchCollection _batches;

    [Token(Token = "0x4001144")]
    [FieldOffset(Offset = "0x20")]
    private readonly InjectionPoint _injectionPoint;

    [Token(Token = "0x4001145")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x170006DB")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600112A")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112A token=0x600112A RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600112B")]
    [Address(RVA = "0x4B60050", Offset = "0x4B5EA50", VA = "0x184B60050")]
    public FlaresRenderer(FeatureContext featureContext, BatchCollection batches, InjectionPoint injectionPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112B token=0x600112B RVA=0x4B60050");
    }

    [Token(Token = "0x600112C")]
    [Address(RVA = "0x4B602B0", Offset = "0x4B5ECB0", VA = "0x184B602B0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112C token=0x600112C RVA=0x4B602B0");
    }

    [Token(Token = "0x600112D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112D token=0x600112D RVA=0x6C2000");
    }

    [Token(Token = "0x600112E")]
    [Address(RVA = "0x4B602F0", Offset = "0x4B5ECF0", VA = "0x184B602F0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112E token=0x600112E RVA=0x4B602F0");
    }

    [Token(Token = "0x600112F")]
    [Address(RVA = "0x113D7B0", Offset = "0x113C1B0", VA = "0x18113D7B0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112F token=0x600112F RVA=0x113D7B0");
    }

    [Token(Token = "0x6001130")]
    [Address(RVA = "0x4B60400", Offset = "0x4B5EE00", VA = "0x184B60400")]
    private void Draw(IReadOnlyList<FlareBatch> batches)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001130 token=0x6001130 RVA=0x4B60400");
    }
}
