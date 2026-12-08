// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.HueFocusStructure;

[Token(Token = "0x2000072")]
public class HueFocus : IImageEffect
{
    [Token(Token = "0x4000358")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int RangeId = Shader.PropertyToID("_Range");

    [Token(Token = "0x4000359")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ParamsId = Shader.PropertyToID("_Params");

    [Token(Token = "0x400035A")]
    [FieldOffset(Offset = "0x10")]
    private readonly HueFocusProfile _profile;

    [Token(Token = "0x400035B")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400035C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000137")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002E8")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060002E8 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60002E9")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060002E9 nativeRVA=0x6C3760.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60002EA")]
    [Address(RVA = "0x4A19B80", Offset = "0x4A18580", VA = "0x184A19B80")]
    public HueFocus(HueFocusProfile profile)
    {
        // Reimplemented token=0x060002EA; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        IsEnabled = profile.IsEnabled;
        _profile = profile;
        _material = new Material(_profile.Shader);
    }

    [Token(Token = "0x60002EB")]
    [Address(RVA = "0x4A19CD0", Offset = "0x4A186D0", VA = "0x184A19CD0", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060002EB; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x60002EC")]
    [Address(RVA = "0x4A19D30", Offset = "0x4A18730", VA = "0x184A19D30", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060002EC; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        if (!IsEnabled)
        {
            return RenderResult.Skip;
        }
        float hue = _profile.Hue / 360f;
        float range = _profile.Range / 180f;
        _material.SetVector(RangeId, new Vector4(hue - range, hue + range, 0f, 0f));
        _material.SetVector(ParamsId, new Vector4(hue, _profile.Boost + 1f, _profile.Amount, 0f));
        context.CommandBuffer.Blit(context.Source, context.Destination, _material);
        return RenderResult.Execute;
    }

    // Original initializer token=0x060002ED nativeRVA=0x4A19F70; field initializers preserve BeforeFieldInit.
}
