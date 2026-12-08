// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace MaskAndShadowStructure;

[Token(Token = "0x2000018")]
public class MaskAndShadowRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000098")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MnSMaskTextureId;

    [Token(Token = "0x4000099")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int MnSBluredAlphaId;

    [Token(Token = "0x400009A")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int MnSShadowShiftId;

    [Token(Token = "0x400009B")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int MnSShadowStrengthId;

    [Token(Token = "0x400009C")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int MnSBackgroundId;

    [Token(Token = "0x400009D")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int MnSBlurOffsetsId;

    [Token(Token = "0x400009E")]
    [FieldOffset(Offset = "0x10")]
    private readonly MaskAndShadowProfile _profile;

    [Token(Token = "0x400009F")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x40000A0")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _material;

    [Token(Token = "0x40000A1")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _grabAlphaBuffer;

    [Token(Token = "0x40000A2")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _backgroundBuffer;

    [Token(Token = "0x17000021")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600005F")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6000060")]
    [Address(RVA = "0x49F6200", Offset = "0x49F4C00", VA = "0x1849F6200")]
    public MaskAndShadowRenderer(MaskAndShadowProfile profile, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x49F6200");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x49F6580", Offset = "0x49F4F80", VA = "0x1849F6580", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x49F6580");
    }

    [Token(Token = "0x6000062")]
    [Address(RVA = "0x49F6640", Offset = "0x49F5040", VA = "0x1849F6640", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=0x49F6640");
    }

    [Token(Token = "0x6000063")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=0x6C2000");
    }

    [Token(Token = "0x6000064")]
    [Address(RVA = "0x49F7130", Offset = "0x49F5B30", VA = "0x1849F7130")]
    private int BlurTex(CommandBuffer buffer, Material mat, int blurTex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000064 token=0x6000064 RVA=0x49F7130");
    }

    [Token(Token = "0x6000065")]
    [Address(RVA = "0x49F7CA0", Offset = "0x49F66A0", VA = "0x1849F7CA0")]
    static MaskAndShadowRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=0x49F7CA0");
    }
}
