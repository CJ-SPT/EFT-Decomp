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

namespace RenderStackStructure.FSR3;

[Token(Token = "0x2000385")]
public class Fsr3Upscaler : IUpscaler
{
    [Token(Token = "0x4001797")]
    [FieldOffset(Offset = "0x10")]
    private readonly Fsr3Settings _fsrSettings;

    [Token(Token = "0x4001798")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4001799")]
    [FieldOffset(Offset = "0x20")]
    private readonly Camera _camera;

    [Token(Token = "0x400179A")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _fsrBuffer;

    [Token(Token = "0x400179B")]
    [FieldOffset(Offset = "0x30")]
    private readonly JitterMath _jitterMath;

    [Token(Token = "0x400179C")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _beforeAlphaBuffer;

    [Token(Token = "0x400179D")]
    [FieldOffset(Offset = "0x40")]
    private readonly CommandBuffer _afterAlphaBuffer;

    [Token(Token = "0x400179E")]
    [FieldOffset(Offset = "0x48")]
    private readonly Mesh _quad;

    [Token(Token = "0x400179F")]
    [FieldOffset(Offset = "0x50")]
    private FSR3Wrapper _fsrWrapper;

    [Token(Token = "0x40017A0")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly DynamicRenderTarget HighResTarget__BackingField;

    [Token(Token = "0x40017A1")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly DynamicRenderTarget LowResTarget__BackingField;

    [Token(Token = "0x170008BA")]
    public DynamicRenderTarget HighResTarget
    {
        [Token(Token = "0x60017BA")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060017BA nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.HighResTarget__BackingField;
        }
    }

    [Token(Token = "0x170008BB")]
    public DynamicRenderTarget LowResTarget
    {
        [Token(Token = "0x60017BB")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060017BB nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.LowResTarget__BackingField;
        }
    }

    [Token(Token = "0x170008BC")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60017BC")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BC token=0x60017BC RVA=0xB5BC10"); }
    }

    [Token(Token = "0x170008BD")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60017BD")]
        [Address(RVA = "0x4A67430", Offset = "0x4A65E30", VA = "0x184A67430", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BD token=0x60017BD RVA=0x4A67430"); }
    }

    [Token(Token = "0x60017BE")]
    [Address(RVA = "0x4A67460", Offset = "0x4A65E60", VA = "0x184A67460")]
    public Fsr3Upscaler(Fsr3Settings fsrSettings, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BE token=0x60017BE RVA=0x4A67460");
    }

    [Token(Token = "0x60017BF")]
    [Address(RVA = "0x4A67D60", Offset = "0x4A66760", VA = "0x184A67D60", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BF token=0x60017BF RVA=0x4A67D60");
    }

    [Token(Token = "0x60017C0")]
    [Address(RVA = "0x4A67F50", Offset = "0x4A66950", VA = "0x184A67F50", Slot = "12")]
    public void NotifySizeChanged(Vector2Int newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C0 token=0x60017C0 RVA=0x4A67F50");
    }

    [Token(Token = "0x60017C1")]
    [Address(RVA = "0x4A681D0", Offset = "0x4A66BD0", VA = "0x184A681D0", Slot = "9")]
    public void PrepareRender(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C1 token=0x60017C1 RVA=0x4A681D0");
    }

    [Token(Token = "0x60017C2")]
    [Address(RVA = "0x4A682F0", Offset = "0x4A66CF0", VA = "0x184A682F0", Slot = "10")]
    public void Render(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C2 token=0x60017C2 RVA=0x4A682F0");
    }

    [Token(Token = "0x60017C3")]
    [Address(RVA = "0x4A684F0", Offset = "0x4A66EF0", VA = "0x184A684F0")]
    private Vector2Int GetLowResSize(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C3 token=0x60017C3 RVA=0x4A684F0");
    }
}
