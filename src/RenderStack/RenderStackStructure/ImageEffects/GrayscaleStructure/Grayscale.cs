// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.GrayscaleStructure;

[Token(Token = "0x2000078")]
public class Grayscale : IImageEffect
{
    [Token(Token = "0x4000389")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int EffectAmountId = Shader.PropertyToID("_EffectAmount");

    [Token(Token = "0x400038A")]
    [FieldOffset(Offset = "0x10")]
    private readonly GrayscaleProfile _profile;

    [Token(Token = "0x400038B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000150")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000318")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000318 nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6000319")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000319 nativeRVA=0x9624D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x600031A")]
    [Address(RVA = "0x4A1B040", Offset = "0x4A19A40", VA = "0x184A1B040")]
    public Grayscale(GrayscaleProfile profile)
    {
        // Reimplemented token=0x0600031A; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        IsEnabled = profile.IsEnabled;
        _profile = profile;
    }

    [Token(Token = "0x600031B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x0600031B; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
    }

    [Token(Token = "0x600031C")]
    [Address(RVA = "0x4A1B0B0", Offset = "0x4A19AB0", VA = "0x184A1B0B0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x0600031C; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        float amount = _profile.EffectAmount;
        if (amount <= 0f || !_profile.Material)
        {
            return RenderResult.Skip;
        }
        _profile.Material.SetFloat(EffectAmountId, amount);
        context.CommandBuffer.Blit(context.Source, context.Destination, _profile.Material);
        return RenderResult.Execute;
    }

    // Original initializer token=0x0600031D nativeRVA=0x4A1B2E0; field initializers preserve BeforeFieldInit.
}
