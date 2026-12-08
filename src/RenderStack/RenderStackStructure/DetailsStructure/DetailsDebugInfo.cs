// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000302")]
internal readonly struct DetailsDebugInfo
{
    [Token(Token = "0x4001409")]
    [FieldOffset(Offset = "0x0")]
    public readonly bool Streaming;

    [Token(Token = "0x400140A")]
    [FieldOffset(Offset = "0x1")]
    public readonly bool HasStreamingRenderer;

    [Token(Token = "0x400140B")]
    [FieldOffset(Offset = "0x2")]
    public readonly bool CastShadows;

    [Token(Token = "0x400140C")]
    [FieldOffset(Offset = "0x3")]
    public readonly bool HasShadowRenderer;

    [Token(Token = "0x400140D")]
    [FieldOffset(Offset = "0x4")]
    public readonly bool HasMotion;

    [Token(Token = "0x400140E")]
    [FieldOffset(Offset = "0x8")]
    public readonly int RendererCount;

    [Token(Token = "0x400140F")]
    [FieldOffset(Offset = "0xC")]
    public readonly int DrawCount;

    [Token(Token = "0x4001410")]
    [FieldOffset(Offset = "0x10")]
    public readonly int ResidentInstances;

    [Token(Token = "0x4001411")]
    [FieldOffset(Offset = "0x18")]
    public readonly long ResidentGpuBytesUsed;

    [Token(Token = "0x4001412")]
    [FieldOffset(Offset = "0x20")]
    public readonly long ResidentGpuBytesAllocated;

    [Token(Token = "0x4001413")]
    [FieldOffset(Offset = "0x28")]
    public readonly DetailResidencyDebugInfo Residency;

    [Token(Token = "0x6001449")]
    [Address(RVA = "0x4B98620", Offset = "0x4B97020", VA = "0x184B98620")]
    public DetailsDebugInfo(
        bool streaming,
        bool hasStreamingRenderer,
        bool castShadows,
        bool hasShadowRenderer,
        bool hasMotion,
        int rendererCount,
        int drawCount,
        int residentInstances,
        long residentGpuBytesUsed,
        long residentGpuBytesAllocated,
        DetailResidencyDebugInfo residency
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001449 token=0x6001449 RVA=0x4B98620");
    }
}
