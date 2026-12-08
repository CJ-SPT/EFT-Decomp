// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TextureMaskStructure;

[Token(Token = "0x200004E")]
public class TextureMask : IImageEffect
{
    [Token(Token = "0x400020E")]
    private const string StretchKeyword = "_STRETCH";

    [Token(Token = "0x400020F")]
    private const string MaskKeyword = "_MASK";

    [Token(Token = "0x4000210")]
    private const string OverlayKeyword = "_OVERLAY";

    [Token(Token = "0x4000211")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _color = Shader.PropertyToID("_Color");

    [Token(Token = "0x4000212")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _mask = Shader.PropertyToID("_Mask");

    [Token(Token = "0x4000213")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _invMaskSize = Shader.PropertyToID("_InvMaskSize");

    [Token(Token = "0x4000214")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _invAspect = Shader.PropertyToID("_InvAspect");

    [Token(Token = "0x4000215")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _overlay = Shader.PropertyToID("_OverlayMask");

    [Token(Token = "0x4000216")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _invOverlaySize = Shader.PropertyToID("_InvOverlaySize");

    [Token(Token = "0x4000217")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _cameraAspect = Shader.PropertyToID("_CameraAspect");

    [Token(Token = "0x4000218")]
    [FieldOffset(Offset = "0x10")]
    private readonly Camera _camera;

    [Token(Token = "0x4000219")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<ITextureMaskHolder> _textureMaskHolders = new HashSet<ITextureMaskHolder>();

    [Token(Token = "0x400021A")]
    [FieldOffset(Offset = "0x20")]
    private readonly TextureMaskProfile _profile;

    [Token(Token = "0x400021B")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _material;

    [Token(Token = "0x400021C")]
    [FieldOffset(Offset = "0x30")]
    private bool _hasOverlay;

    [Token(Token = "0x400021D")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Texture Mask__BackingField;

    [Token(Token = "0x400021E")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float Size__BackingField;

    [Token(Token = "0x170000A3")]
    public bool IsEnabled
    {
        [Token(Token = "0x600019E")]
        [Address(RVA = "0x4A0B670", Offset = "0x4A0A070", VA = "0x184A0B670", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600019E; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            return _textureMaskHolders.Count > 0 || _hasOverlay;
        }
        [Token(Token = "0x600019F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        set
        {
            // Reimplemented token=0x0600019F; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
        }
    }

    [Token(Token = "0x170000A4")]
    public Texture Mask
    {
        [Token(Token = "0x60001A0")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060001A0 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Mask__BackingField;
        }
        [Token(Token = "0x60001A1")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060001A1; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            Mask__BackingField = value;
        }
    }

    [Token(Token = "0x170000A5")]
    public float Size
    {
        [Token(Token = "0x60001A2")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060001A2 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Size__BackingField;
        }
        [Token(Token = "0x60001A3")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060001A3 nativeRVA=0x715F50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Size__BackingField = value;
        }
    }

    [Token(Token = "0x60001A4")]
    [Address(RVA = "0x4A0B6D0", Offset = "0x4A0A0D0", VA = "0x184A0B6D0")]
    public TextureMask(ImageEffectContext context, TextureMaskProfile profile)
    {
        // Reimplemented token=0x060001A4; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        _profile = profile;
        _material = new Material(_profile.Shader);
        _camera = context.Camera;
        ApplySettings();
    }

    [Token(Token = "0x60001A5")]
    [Address(RVA = "0x4A0B910", Offset = "0x4A0A310", VA = "0x184A0B910", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060001A5; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x60001A6")]
    [Address(RVA = "0x4A0B970", Offset = "0x4A0A370", VA = "0x184A0B970")]
    public void TryToEnable(ITextureMaskHolder textureMaskHolder, bool on)
    {
        // Reimplemented token=0x060001A6; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        if (on)
        {
            _textureMaskHolders.Add(textureMaskHolder);
        }
        else
        {
            _textureMaskHolders.Remove(textureMaskHolder);
        }
        _material.ToggleKeyword(_textureMaskHolders.Count > 0, MaskKeyword);
    }

    [Token(Token = "0x60001A7")]
    [Address(RVA = "0x4A0BAA0", Offset = "0x4A0A4A0", VA = "0x184A0BAA0")]
    public void SetOverlay(Texture mask, float size)
    {
        // Reimplemented token=0x060001A7; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        _hasOverlay = mask && size > 0f && !float.IsInfinity(size);
        _material.SetTexture(_overlay, _hasOverlay ? mask : null);
        _material.SetFloat(_invOverlaySize, _hasOverlay ? 1f / size : 1f);
        _material.ToggleKeyword(_hasOverlay, OverlayKeyword);
    }

    [Token(Token = "0x60001A8")]
    [Address(RVA = "0x4A0BCD0", Offset = "0x4A0A6D0", VA = "0x184A0BCD0")]
    public void ApplySettings()
    {
        // Reimplemented token=0x060001A8; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        _material.SetColor(_color, _profile.Color);
        _material.SetTexture(_mask, Mask);
        _material.SetFloat(_invMaskSize, Mask ? 1f / Size : 1f);
        _material.SetFloat(_invAspect, Mask ? (float)Mask.height / Mask.width : 1f);
        _material.SetFloat(_cameraAspect, _camera.aspect);
        _material.ToggleKeyword(_profile.Stretch, StretchKeyword);
    }

    [Token(Token = "0x60001A9")]
    [Address(RVA = "0x4A0C1B0", Offset = "0x4A0ABB0", VA = "0x184A0C1B0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060001A9; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        context.CommandBuffer.Blit(context.Source, context.Destination, _material);
        return RenderResult.Execute;
    }

    // Original initializer token=0x060001AA nativeRVA=0x4A0C270; field initializers preserve BeforeFieldInit.
}
