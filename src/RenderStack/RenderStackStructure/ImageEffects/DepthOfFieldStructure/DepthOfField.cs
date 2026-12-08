// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.DepthOfFieldStructure;

[Token(Token = "0x20000A1")]
public class DepthOfField : IImageEffect
{
    [Token(Token = "0x20000A2")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000504")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<DepthOfFieldSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40004F2")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _dofHdrMaterial;

    [Token(Token = "0x40004F3")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _dx11BokehMaterial;

    [Token(Token = "0x40004F4")]
    [FieldOffset(Offset = "0x20")]
    private readonly MaterialPropertyBlock _bokehProperties;

    [Token(Token = "0x40004F5")]
    [FieldOffset(Offset = "0x28")]
    private readonly DepthOfFieldProfile.Settings _settings;

    [Token(Token = "0x40004F6")]
    [FieldOffset(Offset = "0x68")]
    private readonly VolumeValue<DepthOfFieldSettings> _value;

    [Token(Token = "0x40004F7")]
    [FieldOffset(Offset = "0x70")]
    private ComputeBuffer _cbDrawArgs;

    [Token(Token = "0x40004F8")]
    [FieldOffset(Offset = "0x78")]
    private ComputeBuffer _cbPoints;

    [Token(Token = "0x40004F9")]
    [FieldOffset(Offset = "0x80")]
    private float _internalBlurWidth;

    [Token(Token = "0x40004FA")]
    [FieldOffset(Offset = "0x84")]
    private bool _visualizeFocus;

    [Token(Token = "0x40004FB")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Transform FocalTransform__BackingField;

    [Token(Token = "0x40004FC")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private bool HighResolution__BackingField;

    [Token(Token = "0x40004FD")]
    [FieldOffset(Offset = "0x94")]
    [CompilerGenerated]
    private EBlurType BlurType__BackingField;

    [Token(Token = "0x40004FE")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private EBlurSampleCount BlurSampleCount__BackingField;

    [Token(Token = "0x40004FF")]
    [FieldOffset(Offset = "0x9C")]
    [CompilerGenerated]
    private float Dx11BokehThreshold__BackingField;

    [Token(Token = "0x4000500")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private float Dx11SpawnHeuristic__BackingField;

    [Token(Token = "0x4000501")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Texture2D Dx11BokehTexture__BackingField;

    [Token(Token = "0x4000502")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private float Dx11BokehScale__BackingField;

    [Token(Token = "0x4000503")]
    [FieldOffset(Offset = "0xB4")]
    [CompilerGenerated]
    private float Dx11BokehIntensity__BackingField;

    [Token(Token = "0x170001EE")]
    public VolumeValue<DepthOfFieldSettings> VolumeValue
    {
        [Token(Token = "0x6000468")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06000468 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x170001EF")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000469")]
        [Address(RVA = "0x4A99050", Offset = "0x4A97A50", VA = "0x184A99050", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000469 token=0x6000469 RVA=0x4A99050"); }
        [Token(Token = "0x600046A")]
        [Address(RVA = "0x4A990A0", Offset = "0x4A97AA0", VA = "0x184A990A0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600046A token=0x600046A RVA=0x4A990A0"); }
    }

    [Token(Token = "0x170001F0")]
    public Transform FocalTransform
    {
        [Token(Token = "0x600046B")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600046B nativeRVA=0x7229D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.FocalTransform__BackingField;
        }
        [Token(Token = "0x600046C")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600046C token=0x600046C RVA=0x7229E0"); }
    }

    [Token(Token = "0x170001F1")]
    public bool HighResolution
    {
        [Token(Token = "0x600046D")]
        [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600046D nativeRVA=0xD53260.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.HighResolution__BackingField;
        }
        [Token(Token = "0x600046E")]
        [Address(RVA = "0xDC1FC0", Offset = "0xDC09C0", VA = "0x180DC1FC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600046E nativeRVA=0xDC1FC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.HighResolution__BackingField = value;
        }
    }

    [Token(Token = "0x170001F2")]
    public EBlurType BlurType
    {
        [Token(Token = "0x600046F")]
        [Address(RVA = "0x13E9B80", Offset = "0x13E8580", VA = "0x1813E9B80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600046F nativeRVA=0x13E9B80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlurType__BackingField;
        }
        [Token(Token = "0x6000470")]
        [Address(RVA = "0x13EA870", Offset = "0x13E9270", VA = "0x1813EA870")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000470 nativeRVA=0x13EA870.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BlurType__BackingField = value;
        }
    }

    [Token(Token = "0x170001F3")]
    public EBlurSampleCount BlurSampleCount
    {
        [Token(Token = "0x6000471")]
        [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000471 nativeRVA=0xA3E400.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlurSampleCount__BackingField;
        }
        [Token(Token = "0x6000472")]
        [Address(RVA = "0xA3E410", Offset = "0xA3CE10", VA = "0x180A3E410")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000472 nativeRVA=0xA3E410.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BlurSampleCount__BackingField = value;
        }
    }

    [Token(Token = "0x170001F4")]
    public float Dx11BokehThreshold
    {
        [Token(Token = "0x6000473")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000473 nativeRVA=0x8813E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Dx11BokehThreshold__BackingField;
        }
        [Token(Token = "0x6000474")]
        [Address(RVA = "0x1B8D020", Offset = "0x1B8BA20", VA = "0x181B8D020")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000474 nativeRVA=0x1B8D020.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Dx11BokehThreshold__BackingField = value;
        }
    }

    [Token(Token = "0x170001F5")]
    public float Dx11SpawnHeuristic
    {
        [Token(Token = "0x6000475")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000475 nativeRVA=0x87D2B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Dx11SpawnHeuristic__BackingField;
        }
        [Token(Token = "0x6000476")]
        [Address(RVA = "0xA8CCE0", Offset = "0xA8B6E0", VA = "0x180A8CCE0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000476 nativeRVA=0xA8CCE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Dx11SpawnHeuristic__BackingField = value;
        }
    }

    [Token(Token = "0x170001F6")]
    public Texture2D Dx11BokehTexture
    {
        [Token(Token = "0x6000477")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000477 nativeRVA=0x702D20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Dx11BokehTexture__BackingField;
        }
        [Token(Token = "0x6000478")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000478 token=0x6000478 RVA=0x722B60"); }
    }

    [Token(Token = "0x170001F7")]
    public float Dx11BokehScale
    {
        [Token(Token = "0x6000479")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000479 nativeRVA=0x71BCF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Dx11BokehScale__BackingField;
        }
        [Token(Token = "0x600047A")]
        [Address(RVA = "0x194A660", Offset = "0x1949060", VA = "0x18194A660")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600047A nativeRVA=0x194A660.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Dx11BokehScale__BackingField = value;
        }
    }

    [Token(Token = "0x170001F8")]
    public float Dx11BokehIntensity
    {
        [Token(Token = "0x600047B")]
        [Address(RVA = "0x8B3470", Offset = "0x8B1E70", VA = "0x1808B3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600047B nativeRVA=0x8B3470.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Dx11BokehIntensity__BackingField;
        }
        [Token(Token = "0x600047C")]
        [Address(RVA = "0x8B3480", Offset = "0x8B1E80", VA = "0x1808B3480")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600047C nativeRVA=0x8B3480.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Dx11BokehIntensity__BackingField = value;
        }
    }

    [Token(Token = "0x600047D")]
    [Address(RVA = "0x4A99140", Offset = "0x4A97B40", VA = "0x184A99140")]
    public DepthOfField(ImageEffectContext context, DepthOfFieldProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047D token=0x600047D RVA=0x4A99140");
    }

    [Token(Token = "0x600047E")]
    [Address(RVA = "0x4A99850", Offset = "0x4A98250", VA = "0x184A99850", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047E token=0x600047E RVA=0x4A99850");
    }

    [Token(Token = "0x600047F")]
    [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
    public void SetFocalTransform(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047F token=0x600047F RVA=0x7229E0");
    }

    [Token(Token = "0x6000480")]
    [Address(RVA = "0x23B8350", Offset = "0x23B6D50", VA = "0x1823B8350")]
    public void SetVisualizeFocusMode(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000480 token=0x6000480 RVA=0x23B8350");
    }

    [Token(Token = "0x6000481")]
    [Address(RVA = "0x4A999A0", Offset = "0x4A983A0", VA = "0x184A999A0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000481 token=0x6000481 RVA=0x4A999A0");
    }

    [Token(Token = "0x6000482")]
    [Address(RVA = "0x4A99AC0", Offset = "0x4A984C0", VA = "0x184A99AC0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000482 token=0x6000482 RVA=0x4A99AC0");
    }

    [Token(Token = "0x6000483")]
    [Address(RVA = "0x4A99DB0", Offset = "0x4A987B0", VA = "0x184A99DB0")]
    private DepthOfFieldSettings CreateVolumeSettings(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000483 token=0x6000483 RVA=0x4A99DB0");
    }

    [Token(Token = "0x6000484")]
    [Address(RVA = "0x4A99E10", Offset = "0x4A98810", VA = "0x184A99E10")]
    private void ApplyProfileQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000484 token=0x6000484 RVA=0x4A99E10");
    }

    [Token(Token = "0x6000485")]
    [Address(RVA = "0x4A99EE0", Offset = "0x4A988E0", VA = "0x184A99EE0")]
    private void CreateComputeResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000485 token=0x6000485 RVA=0x4A99EE0");
    }

    [Token(Token = "0x6000486")]
    [Address(RVA = "0x4A9A0D0", Offset = "0x4A98AD0", VA = "0x184A9A0D0")]
    private void ReleaseComputeResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000486 token=0x6000486 RVA=0x4A9A0D0");
    }

    [Token(Token = "0x6000487")]
    [Address(RVA = "0x4A9A1C0", Offset = "0x4A98BC0", VA = "0x184A9A1C0")]
    private void ResetGlobalTextures(CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000487 token=0x6000487 RVA=0x4A9A1C0");
    }

    [Token(Token = "0x6000488")]
    [Address(RVA = "0x4A9A530", Offset = "0x4A98F30", VA = "0x184A9A530")]
    private float GetFocalDistance01(float worldDistance, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000488 token=0x6000488 RVA=0x4A9A530");
    }

    [Token(Token = "0x6000489")]
    [Address(RVA = "0x4A9A840", Offset = "0x4A99240", VA = "0x184A9A840")]
    private void RecordFocusParameters(CommandBuffer commandBuffer, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000489 token=0x6000489 RVA=0x4A9A840");
    }

    [Token(Token = "0x600048A")]
    [Address(RVA = "0x4A9AC20", Offset = "0x4A99620", VA = "0x184A9AC20")]
    private void WriteCoc(CommandBuffer commandBuffer, RenderTexture source, bool dilateForeground)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048A token=0x600048A RVA=0x4A9AC20");
    }

    [Token(Token = "0x600048B")]
    [Address(RVA = "0x4A9B420", Offset = "0x4A99E20", VA = "0x184A9B420")]
    private void RecordDiscBlur(CommandBuffer commandBuffer, RenderTexture source, RenderTargetIdentifier destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048B token=0x600048B RVA=0x4A9B420");
    }

    [Token(Token = "0x600048C")]
    [Address(RVA = "0x4A9BCE0", Offset = "0x4A9A6E0", VA = "0x184A9BCE0")]
    private void RecordDx11(CommandBuffer commandBuffer, RenderTexture source, RenderTargetIdentifier destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048C token=0x600048C RVA=0x4A9BCE0");
    }

    [Token(Token = "0x600048D")]
    [Address(RVA = "0x4A9BD30", Offset = "0x4A9A730", VA = "0x184A9BD30")]
    private void RecordHighResolutionDx11(CommandBuffer commandBuffer, RenderTexture source, RenderTargetIdentifier destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048D token=0x600048D RVA=0x4A9BD30");
    }

    [Token(Token = "0x600048E")]
    [Address(RVA = "0x4A9CD70", Offset = "0x4A9B770", VA = "0x184A9CD70")]
    private void RecordLowResolutionDx11(CommandBuffer commandBuffer, RenderTexture source, RenderTargetIdentifier destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048E token=0x600048E RVA=0x4A9CD70");
    }

    [Token(Token = "0x600048F")]
    [Address(RVA = "0x4A9E380", Offset = "0x4A9CD80", VA = "0x184A9E380")]
    private void SetBokehParameters(
        CommandBuffer commandBuffer,
        RenderTargetIdentifier blurredColor,
        RenderTargetIdentifier foregroundCocMask
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048F token=0x600048F RVA=0x4A9E380");
    }

    [Token(Token = "0x6000490")]
    [Address(RVA = "0x4A9E730", Offset = "0x4A9D130", VA = "0x184A9E730")]
    private void RecordBokehDraw(CommandBuffer commandBuffer, int pass, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000490 token=0x6000490 RVA=0x4A9E730");
    }
}
