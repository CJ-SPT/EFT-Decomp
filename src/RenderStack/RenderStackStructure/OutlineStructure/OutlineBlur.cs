// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.OutlineStructure;

[Token(Token = "0x20001AF")]
internal sealed class OutlineBlur : IDisposable
{
    [Token(Token = "0x20001B0")]
    private enum Pass
    {
        [Token(Token = "0x4000D08")]
        Copy,

        [Token(Token = "0x4000D09")]
        CopyDepth,

        [Token(Token = "0x4000D0A")]
        HorizontalBlur,

        [Token(Token = "0x4000D0B")]
        VerticalBlur,
    }

    [Token(Token = "0x4000D00")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int SourceId;

    [Token(Token = "0x4000D01")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int GaussianWeightsId;

    [Token(Token = "0x4000D02")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int SampleCountId;

    [Token(Token = "0x4000D03")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int RadiusId;

    [Token(Token = "0x4000D04")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int SourceMipId;

    [Token(Token = "0x4000D05")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<int, ComputeBuffer> _weights;

    [Token(Token = "0x4000D06")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x6000C1A")]
    [Address(RVA = "0x4B18B00", Offset = "0x4B17500", VA = "0x184B18B00")]
    public OutlineBlur(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1A token=0x6000C1A RVA=0x4B18B00");
    }

    [Token(Token = "0x6000C1B")]
    [Address(RVA = "0x4B18C60", Offset = "0x4B17660", VA = "0x184B18C60", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1B token=0x6000C1B RVA=0x4B18C60");
    }

    [Token(Token = "0x6000C1C")]
    [Address(RVA = "0x4B18E50", Offset = "0x4B17850", VA = "0x184B18E50")]
    public void Run(
        CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier destination,
        RenderTargetIdentifier tempTarget,
        int sampleCount,
        float radius
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1C token=0x6000C1C RVA=0x4B18E50");
    }

    [Token(Token = "0x6000C1D")]
    [Address(RVA = "0x4B19000", Offset = "0x4B17A00", VA = "0x184B19000")]
    private void Copy(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1D token=0x6000C1D RVA=0x4B19000");
    }

    [Token(Token = "0x6000C1E")]
    [Address(RVA = "0x4B19250", Offset = "0x4B17C50", VA = "0x184B19250")]
    private void Vertical(
        CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier destination,
        int sampleCount,
        float radius
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1E token=0x6000C1E RVA=0x4B19250");
    }

    [Token(Token = "0x6000C1F")]
    [Address(RVA = "0x4B192E0", Offset = "0x4B17CE0", VA = "0x184B192E0")]
    private void Horizontal(
        CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier destination,
        int sampleCount,
        float radius
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1F token=0x6000C1F RVA=0x4B192E0");
    }

    [Token(Token = "0x6000C20")]
    [Address(RVA = "0x4B19370", Offset = "0x4B17D70", VA = "0x184B19370")]
    private void Blur(
        CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier destination,
        int sampleCount,
        float radius,
        Pass pass
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C20 token=0x6000C20 RVA=0x4B19370");
    }

    [Token(Token = "0x6000C21")]
    [Address(RVA = "0x4B19750", Offset = "0x4B18150", VA = "0x184B19750")]
    private ComputeBuffer GetWeights(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C21 token=0x6000C21 RVA=0x4B19750");
    }

    [Token(Token = "0x6000C22")]
    [Address(RVA = "0x4B19AB0", Offset = "0x4B184B0", VA = "0x184B19AB0")]
    private static float Gaussian(float x, float sigma = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C22 token=0x6000C22 RVA=0x4B19AB0");
    }

    [Token(Token = "0x6000C23")]
    [Address(RVA = "0x4B19B30", Offset = "0x4B18530", VA = "0x184B19B30")]
    static OutlineBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C23 token=0x6000C23 RVA=0x4B19B30");
    }
}
