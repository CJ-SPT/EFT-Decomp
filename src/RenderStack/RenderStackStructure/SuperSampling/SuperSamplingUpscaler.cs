// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.SuperSampling;

[Token(Token = "0x2000381")]
public class SuperSamplingUpscaler : IUpscaler
{
    [Token(Token = "0x4001744")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MainTexId;

    [Token(Token = "0x4001745")]
    [FieldOffset(Offset = "0x10")]
    private readonly SuperSamplingSettings _superSamplingSettings;

    [Token(Token = "0x4001746")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4001747")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _superSamplingBuffer;

    [Token(Token = "0x4001748")]
    [FieldOffset(Offset = "0x28")]
    private readonly Camera _camera;

    [Token(Token = "0x4001749")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x400174A")]
    [FieldOffset(Offset = "0x38")]
    private CommandBuffer _cmdBufAfterForwardAlpha;

    [Token(Token = "0x400174B")]
    [FieldOffset(Offset = "0x40")]
    private CommandBuffer _cmdBufAfterForwardOpaque;

    [Token(Token = "0x400174C")]
    [FieldOffset(Offset = "0x48")]
    private ESuperSamplingMode _currentSuperSamplingMode;

    [Token(Token = "0x400174D")]
    [FieldOffset(Offset = "0x4C")]
    private Vector2Int _previousSize;

    [Token(Token = "0x400174E")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly DynamicRenderTarget HighResTarget__BackingField;

    [Token(Token = "0x400174F")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly DynamicRenderTarget LowResTarget__BackingField;

    [Token(Token = "0x1700089C")]
    public DynamicRenderTarget HighResTarget
    {
        [Token(Token = "0x6001780")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001780 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.HighResTarget__BackingField;
        }
    }

    [Token(Token = "0x1700089D")]
    public DynamicRenderTarget LowResTarget
    {
        [Token(Token = "0x6001781")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001781 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.LowResTarget__BackingField;
        }
    }

    [Token(Token = "0x1700089E")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001782")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001782 token=0x6001782 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x1700089F")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001783")]
        [Address(RVA = "0xD5D320", Offset = "0xD5BD20", VA = "0x180D5D320", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001783 token=0x6001783 RVA=0xD5D320"); }
    }

    [Token(Token = "0x6001784")]
    [Address(RVA = "0x4A5FC30", Offset = "0x4A5E630", VA = "0x184A5FC30")]
    public SuperSamplingUpscaler(SuperSamplingSettings superSamplingSettings, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001784 token=0x6001784 RVA=0x4A5FC30");
    }

    [Token(Token = "0x6001785")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void PrepareRender(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001785 token=0x6001785 RVA=0x6C2000");
    }

    [Token(Token = "0x6001786")]
    [Address(RVA = "0x4A600F0", Offset = "0x4A5EAF0", VA = "0x184A600F0", Slot = "10")]
    public void Render(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001786 token=0x6001786 RVA=0x4A600F0");
    }

    [Token(Token = "0x6001787")]
    [Address(RVA = "0x4A60360", Offset = "0x4A5ED60", VA = "0x184A60360", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001787 token=0x6001787 RVA=0x4A60360");
    }

    [Token(Token = "0x6001788")]
    [Address(RVA = "0x4A604A0", Offset = "0x4A5EEA0", VA = "0x184A604A0", Slot = "12")]
    public void NotifySizeChanged(Vector2Int newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001788 token=0x6001788 RVA=0x4A604A0");
    }

    [Token(Token = "0x6001789")]
    [Address(RVA = "0x4A60540", Offset = "0x4A5EF40", VA = "0x184A60540")]
    private void Resample(DynamicRenderTarget source, DynamicRenderTarget destination, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001789 token=0x6001789 RVA=0x4A60540");
    }

    [Token(Token = "0x600178A")]
    [Address(RVA = "0x4A605C0", Offset = "0x4A5EFC0", VA = "0x184A605C0")]
    private void Upscale(DynamicRenderTarget source, DynamicRenderTarget destination, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178A token=0x600178A RVA=0x4A605C0");
    }

    [Token(Token = "0x600178B")]
    [Address(RVA = "0x4A60CC0", Offset = "0x4A5F6C0", VA = "0x184A60CC0")]
    private void Downscale(DynamicRenderTarget source, DynamicRenderTarget destination, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178B token=0x600178B RVA=0x4A60CC0");
    }

    [Token(Token = "0x600178C")]
    [Address(RVA = "0x4A60F10", Offset = "0x4A5F910", VA = "0x184A60F10")]
    private bool IsNeedToRecreate(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178C token=0x600178C RVA=0x4A60F10");
    }

    [Token(Token = "0x600178D")]
    [Address(RVA = "0x4A60F30", Offset = "0x4A5F930", VA = "0x184A60F30")]
    private void UpdateResampledBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178D token=0x600178D RVA=0x4A60F30");
    }

    [Token(Token = "0x600178E")]
    [Address(RVA = "0x4A60F50", Offset = "0x4A5F950", VA = "0x184A60F50")]
    private void AddResampledBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178E token=0x600178E RVA=0x4A60F50");
    }

    [Token(Token = "0x600178F")]
    [Address(RVA = "0x4A61270", Offset = "0x4A5FC70", VA = "0x184A61270")]
    private void RemoveResampledBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178F token=0x600178F RVA=0x4A61270");
    }

    [Token(Token = "0x6001790")]
    [Address(RVA = "0x4A61460", Offset = "0x4A5FE60", VA = "0x184A61460")]
    private Vector2Int GetNewSize(ESuperSamplingMode mode, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001790 token=0x6001790 RVA=0x4A61460");
    }

    [Token(Token = "0x6001791")]
    [Address(RVA = "0x4A615D0", Offset = "0x4A5FFD0", VA = "0x184A615D0")]
    static SuperSamplingUpscaler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001791 token=0x6001791 RVA=0x4A615D0");
    }
}
