// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.AmbientLightStructure;

[Token(Token = "0x2000370")]
public class AmbientLightRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001702")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _srcBlendID;

    [Token(Token = "0x4001703")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _dstBlendID;

    [Token(Token = "0x4001704")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _ambientBlur;

    [Token(Token = "0x4001705")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _reflectionIntensityID;

    [Token(Token = "0x4001706")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _reflectionBottomShade;

    [Token(Token = "0x4001707")]
    [FieldOffset(Offset = "0x10")]
    private readonly AmbientLight _ambientLight;

    [Token(Token = "0x4001708")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4001709")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x400170A")]
    [FieldOffset(Offset = "0x28")]
    private readonly Mesh _quadMesh;

    [Token(Token = "0x400170B")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _screenAmbientMaterial;

    [Token(Token = "0x400170C")]
    [FieldOffset(Offset = "0x38")]
    private readonly MaterialPropertyBlock _screenAmbientBlock;

    [Token(Token = "0x400170D")]
    [FieldOffset(Offset = "0x40")]
    private RenderTargetIdentifier _recordedTarget;

    [Token(Token = "0x400170E")]
    [FieldOffset(Offset = "0x68")]
    private bool _recordedHdr;

    [Token(Token = "0x400170F")]
    [FieldOffset(Offset = "0x69")]
    private bool _recorded;

    [Token(Token = "0x17000884")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001737")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001737 token=0x6001737 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6001738")]
    [Address(RVA = "0x4A5C1F0", Offset = "0x4A5ABF0", VA = "0x184A5C1F0")]
    public AmbientLightRenderer(AmbientLight ambientLight, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001738 token=0x6001738 RVA=0x4A5C1F0");
    }

    [Token(Token = "0x6001739")]
    [Address(RVA = "0x4A5C710", Offset = "0x4A5B110", VA = "0x184A5C710", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001739 token=0x6001739 RVA=0x4A5C710");
    }

    [Token(Token = "0x600173A")]
    [Address(RVA = "0x4A5C7C0", Offset = "0x4A5B1C0", VA = "0x184A5C7C0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173A token=0x600173A RVA=0x4A5C7C0");
    }

    [Token(Token = "0x600173B")]
    [Address(RVA = "0x4A5C9B0", Offset = "0x4A5B3B0", VA = "0x184A5C9B0", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173B token=0x600173B RVA=0x4A5C9B0");
    }

    [Token(Token = "0x600173C")]
    [Address(RVA = "0x4A5C9C0", Offset = "0x4A5B3C0", VA = "0x184A5C9C0")]
    private bool IsRecorded(RenderTargetIdentifier target, bool hdr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173C token=0x600173C RVA=0x4A5C9C0");
    }

    [Token(Token = "0x600173D")]
    [Address(RVA = "0x4A5CA70", Offset = "0x4A5B470", VA = "0x184A5CA70")]
    private void Record(RenderTargetIdentifier activeTarget, bool hdr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173D token=0x600173D RVA=0x4A5CA70");
    }

    [Token(Token = "0x600173E")]
    [Address(RVA = "0x4A5CF80", Offset = "0x4A5B980", VA = "0x184A5CF80")]
    private void UpdateReflectionIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173E token=0x600173E RVA=0x4A5CF80");
    }

    [Token(Token = "0x600173F")]
    [Address(RVA = "0x4A5D140", Offset = "0x4A5BB40", VA = "0x184A5D140")]
    static AmbientLightRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600173F token=0x600173F RVA=0x4A5D140");
    }
}
