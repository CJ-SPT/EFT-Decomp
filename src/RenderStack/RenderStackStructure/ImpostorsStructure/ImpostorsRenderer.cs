// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImpostorsStructure;

[Token(Token = "0x20001D4")]
internal sealed class ImpostorsRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000E00")]
    [FieldOffset(Offset = "0x10")]
    private readonly Impostors _feature;

    [Token(Token = "0x4000E01")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4000E02")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _draw;

    [Token(Token = "0x4000E03")]
    [FieldOffset(Offset = "0x28")]
    private readonly TemporalNoise _noise;

    [Token(Token = "0x4000E04")]
    [FieldOffset(Offset = "0x30")]
    private readonly RenderTargetIdentifier[] _targets;

    [Token(Token = "0x4000E05")]
    [FieldOffset(Offset = "0x38")]
    private RenderTargetIdentifier _recordedTarget;

    [Token(Token = "0x4000E06")]
    [FieldOffset(Offset = "0x60")]
    private int _recordedVersion;

    [Token(Token = "0x4000E07")]
    [FieldOffset(Offset = "0x64")]
    private bool _recorded;

    [Token(Token = "0x17000584")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000D1B")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D1B token=0x6000D1B RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17000585")]
    private bool CanRender
    {
        [Token(Token = "0x6000D1C")]
        [Address(RVA = "0x4B2A6D0", Offset = "0x4B290D0", VA = "0x184B2A6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D1C token=0x6000D1C RVA=0x4B2A6D0"); }
    }

    [Token(Token = "0x6000D1D")]
    [Address(RVA = "0x4B2A750", Offset = "0x4B29150", VA = "0x184B2A750")]
    public ImpostorsRenderer(Impostors feature, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D1D token=0x6000D1D RVA=0x4B2A750");
    }

    [Token(Token = "0x6000D1E")]
    [Address(RVA = "0x4B2ABB0", Offset = "0x4B295B0", VA = "0x184B2ABB0", Slot = "5")]
    public void Cull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D1E token=0x6000D1E RVA=0x4B2ABB0");
    }

    [Token(Token = "0x6000D1F")]
    [Address(RVA = "0x4B2AC00", Offset = "0x4B29600", VA = "0x184B2AC00", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D1F token=0x6000D1F RVA=0x4B2AC00");
    }

    [Token(Token = "0x6000D20")]
    [Address(RVA = "0x4B2AF70", Offset = "0x4B29970", VA = "0x184B2AF70", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D20 token=0x6000D20 RVA=0x4B2AF70");
    }

    [Token(Token = "0x6000D21")]
    [Address(RVA = "0x4B2AF80", Offset = "0x4B29980", VA = "0x184B2AF80", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D21 token=0x6000D21 RVA=0x4B2AF80");
    }

    [Token(Token = "0x6000D22")]
    [Address(RVA = "0x4B2AFD0", Offset = "0x4B299D0", VA = "0x184B2AFD0")]
    private void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D22 token=0x6000D22 RVA=0x4B2AFD0");
    }

    [Token(Token = "0x6000D23")]
    [Address(RVA = "0x4B2B130", Offset = "0x4B29B30", VA = "0x184B2B130")]
    private void Discard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D23 token=0x6000D23 RVA=0x4B2B130");
    }

    [Token(Token = "0x6000D24")]
    [Address(RVA = "0x4B2B1C0", Offset = "0x4B29BC0", VA = "0x184B2B1C0")]
    private bool IsRecorded(RenderTargetIdentifier target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D24 token=0x6000D24 RVA=0x4B2B1C0");
    }

    [Token(Token = "0x6000D25")]
    [Address(RVA = "0x4B2B280", Offset = "0x4B29C80", VA = "0x184B2B280")]
    private void Record(RenderTargetIdentifier target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D25 token=0x6000D25 RVA=0x4B2B280");
    }
}
