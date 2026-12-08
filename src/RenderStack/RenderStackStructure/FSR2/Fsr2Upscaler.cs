// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.TAA;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.FSR2;

[Token(Token = "0x2000388")]
public class Fsr2Upscaler : IUpscaler
{
    [Token(Token = "0x40017DD")]
    [FieldOffset(Offset = "0x10")]
    private readonly Fsr2Settings _fsrSettings;

    [Token(Token = "0x40017DE")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x40017DF")]
    [FieldOffset(Offset = "0x20")]
    private readonly Camera _camera;

    [Token(Token = "0x40017E0")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _fsrBuffer;

    [Token(Token = "0x40017E1")]
    [FieldOffset(Offset = "0x30")]
    private readonly JitterMath _jitterMath;

    [Token(Token = "0x40017E2")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _beforeAlphaBuffer;

    [Token(Token = "0x40017E3")]
    [FieldOffset(Offset = "0x40")]
    private readonly CommandBuffer _afterAlphaBuffer;

    [Token(Token = "0x40017E4")]
    [FieldOffset(Offset = "0x48")]
    private readonly Mesh _quad;

    [Token(Token = "0x40017E5")]
    [FieldOffset(Offset = "0x50")]
    private FSR2Wrapper _fsrWrapper;

    [Token(Token = "0x40017E6")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly DynamicRenderTarget HighResTarget__BackingField;

    [Token(Token = "0x40017E7")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly DynamicRenderTarget LowResTarget__BackingField;

    [Token(Token = "0x170008CC")]
    public DynamicRenderTarget HighResTarget
    {
        [Token(Token = "0x60017DF")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060017DF nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.HighResTarget__BackingField;
        }
    }

    [Token(Token = "0x170008CD")]
    public DynamicRenderTarget LowResTarget
    {
        [Token(Token = "0x60017E0")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060017E0 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.LowResTarget__BackingField;
        }
    }

    [Token(Token = "0x170008CE")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60017E1")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E1 token=0x60017E1 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x170008CF")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60017E2")]
        [Address(RVA = "0x4A67430", Offset = "0x4A65E30", VA = "0x184A67430", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E2 token=0x60017E2 RVA=0x4A67430"); }
    }

    [Token(Token = "0x60017E3")]
    [Address(RVA = "0x4A6E270", Offset = "0x4A6CC70", VA = "0x184A6E270")]
    public Fsr2Upscaler(Fsr2Settings fsrSettings, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E3 token=0x60017E3 RVA=0x4A6E270");
    }

    [Token(Token = "0x60017E4")]
    [Address(RVA = "0x4A6EB70", Offset = "0x4A6D570", VA = "0x184A6EB70", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E4 token=0x60017E4 RVA=0x4A6EB70");
    }

    [Token(Token = "0x60017E5")]
    [Address(RVA = "0x4A6ED60", Offset = "0x4A6D760", VA = "0x184A6ED60", Slot = "12")]
    public void NotifySizeChanged(Vector2Int newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E5 token=0x60017E5 RVA=0x4A6ED60");
    }

    [Token(Token = "0x60017E6")]
    [Address(RVA = "0x4A681D0", Offset = "0x4A66BD0", VA = "0x184A681D0", Slot = "9")]
    public void PrepareRender(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E6 token=0x60017E6 RVA=0x4A681D0");
    }

    [Token(Token = "0x60017E7")]
    [Address(RVA = "0x4A6EFE0", Offset = "0x4A6D9E0", VA = "0x184A6EFE0", Slot = "10")]
    public void Render(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E7 token=0x60017E7 RVA=0x4A6EFE0");
    }

    [Token(Token = "0x60017E8")]
    [Address(RVA = "0x4A684F0", Offset = "0x4A66EF0", VA = "0x184A684F0")]
    private Vector2Int GetLowResSize(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E8 token=0x60017E8 RVA=0x4A684F0");
    }
}
