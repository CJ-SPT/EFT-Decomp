// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.FastVignetteStructure;

[Token(Token = "0x200008C")]
public class FastVignette : IImageEffect
{
    [Token(Token = "0x400042D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DataId = Shader.PropertyToID("_Data");

    [Token(Token = "0x400042E")]
    [FieldOffset(Offset = "0x10")]
    private readonly FastVignetteProfile _profile;

    [Token(Token = "0x400042F")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000430")]
    [FieldOffset(Offset = "0x20")]
    private float _timer;

    [Token(Token = "0x4000431")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4000432")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Vector2 Center__BackingField;

    [Token(Token = "0x4000433")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float Sharpness__BackingField;

    [Token(Token = "0x4000434")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private float Darkness__BackingField;

    [Token(Token = "0x4000435")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool Desaturate__BackingField;

    [Token(Token = "0x4000436")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private AnimationCurve Flicker__BackingField;

    [Token(Token = "0x1700018B")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000398")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000398 nativeRVA=0x6C3560.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6000399")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000399 nativeRVA=0x6C3570.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x1700018C")]
    public Vector2 Center
    {
        [Token(Token = "0x600039A")]
        [Address(RVA = "0xFCDC30", Offset = "0xFCC630", VA = "0x180FCDC30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600039A; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return Center__BackingField;
        }
        [Token(Token = "0x600039B")]
        [Address(RVA = "0xEBD8D0", Offset = "0xEBC2D0", VA = "0x180EBD8D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600039B; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            Center__BackingField = value;
        }
    }

    [Token(Token = "0x1700018D")]
    public float Sharpness
    {
        [Token(Token = "0x600039C")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600039C nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Sharpness__BackingField;
        }
        [Token(Token = "0x600039D")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600039D nativeRVA=0x8AF520.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Sharpness__BackingField = value;
        }
    }

    [Token(Token = "0x1700018E")]
    public float Darkness
    {
        [Token(Token = "0x600039E")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600039E nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Darkness__BackingField;
        }
        [Token(Token = "0x600039F")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600039F nativeRVA=0xE7E640.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Darkness__BackingField = value;
        }
    }

    [Token(Token = "0x1700018F")]
    public bool Desaturate
    {
        [Token(Token = "0x60003A0")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003A0 nativeRVA=0x73CB70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Desaturate__BackingField;
        }
        [Token(Token = "0x60003A1")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003A1 nativeRVA=0x73CB80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Desaturate__BackingField = value;
        }
    }

    [Token(Token = "0x17000190")]
    public AnimationCurve Flicker
    {
        [Token(Token = "0x60003A2")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003A2 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Flicker__BackingField;
        }
        [Token(Token = "0x60003A3")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003A3; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            Flicker__BackingField = value;
        }
    }

    [Token(Token = "0x60003A4")]
    [Address(RVA = "0x4A21EF0", Offset = "0x4A208F0", VA = "0x184A21EF0")]
    public FastVignette(FastVignetteProfile profile)
    {
        // Reimplemented token=0x060003A4; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        IsEnabled = profile.IsEnabled;
        _profile = profile;
        _material = new Material(_profile.Shader);
        Center = profile.Center;
        Sharpness = profile.Sharpness;
        Darkness = profile.Darkness;
        Desaturate = profile.Desaturate;
        Flicker = profile.Flicker;
    }

    [Token(Token = "0x60003A5")]
    [Address(RVA = "0x4A220D0", Offset = "0x4A20AD0", VA = "0x184A220D0", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060003A5; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x60003A6")]
    [Address(RVA = "0x4A22130", Offset = "0x4A20B30", VA = "0x184A22130", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060003A6; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        if (!IsEnabled)
        {
            return RenderResult.Skip;
        }
        _material.SetVector(DataId, new Vector4(Center.x, Center.y, Sharpness * 0.01f, Darkness * 0.02f));
        context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material, Desaturate ? 1 : 0);
        return RenderResult.Execute;
    }

    // Original initializer token=0x060003A7 nativeRVA=0x4A222E0; field initializers preserve BeforeFieldInit.
}
