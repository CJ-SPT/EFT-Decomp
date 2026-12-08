// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FastBloomStructure;

[Token(Token = "0x2000091")]
public class FastBloom : IImageEffect
{
    [Token(Token = "0x4000459")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ParameterId;

    [Token(Token = "0x400045A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int BloomId;

    [Token(Token = "0x400045B")]
    [FieldOffset(Offset = "0x10")]
    private readonly FastBloomProfile _profile;

    [Token(Token = "0x400045C")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400045D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x400045E")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x400045F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float Threshold__BackingField;

    [Token(Token = "0x4000460")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float BlurSize__BackingField;

    [Token(Token = "0x4000461")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int BlurIterations__BackingField;

    [Token(Token = "0x170001A1")]
    public bool IsEnabled
    {
        [Token(Token = "0x60003C6")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003C6 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60003C7")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003C7 nativeRVA=0x6C3760.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x170001A2")]
    public float Intensity
    {
        [Token(Token = "0x60003C8")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003C8 nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x60003C9")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003C9 nativeRVA=0x8CD380.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x170001A3")]
    public float Threshold
    {
        [Token(Token = "0x60003CA")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003CA nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Threshold__BackingField;
        }
        [Token(Token = "0x60003CB")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003CB nativeRVA=0x8BCB60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Threshold__BackingField = value;
        }
    }

    [Token(Token = "0x170001A4")]
    public float BlurSize
    {
        [Token(Token = "0x60003CC")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003CC nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlurSize__BackingField;
        }
        [Token(Token = "0x60003CD")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003CD nativeRVA=0x8E9210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BlurSize__BackingField = value;
        }
    }

    [Token(Token = "0x170001A5")]
    public int BlurIterations
    {
        [Token(Token = "0x60003CE")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003CE nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlurIterations__BackingField;
        }
        [Token(Token = "0x60003CF")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003CF nativeRVA=0x7C6400.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BlurIterations__BackingField = value;
        }
    }

    [Token(Token = "0x60003D0")]
    [Address(RVA = "0x4A23780", Offset = "0x4A22180", VA = "0x184A23780")]
    public FastBloom(FastBloomProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D0 token=0x60003D0 RVA=0x4A23780");
    }

    [Token(Token = "0x60003D1")]
    [Address(RVA = "0x4A238F0", Offset = "0x4A222F0", VA = "0x184A238F0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D1 token=0x60003D1 RVA=0x4A238F0");
    }

    [Token(Token = "0x60003D2")]
    [Address(RVA = "0x4A23950", Offset = "0x4A22350", VA = "0x184A23950", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D2 token=0x60003D2 RVA=0x4A23950");
    }

    [Token(Token = "0x60003D3")]
    [Address(RVA = "0x4A24600", Offset = "0x4A23000", VA = "0x184A24600")]
    static FastBloom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D3 token=0x60003D3 RVA=0x4A24600");
    }
}
