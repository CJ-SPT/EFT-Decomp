// RECOVERED GAME SOURCE. Native-backed resampling command/resource behavior with retained reviewed leaves.
// Evidence: evidence/renderstack-resampling-recovery.json.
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
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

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
        get
        {
            // Reimplemented token=0x06001782; native variants in evidence/renderstack-resampling-native.json.
            // Evidence: evidence/renderstack-resampling-recovery.json.
            return DepthTextureMode.None;
        }
    }

    [Token(Token = "0x1700089F")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001783")]
        [Address(RVA = "0xD5D320", Offset = "0xD5BD20", VA = "0x180D5D320", Slot = "7")]
        get
        {
            // Reimplemented token=0x06001783; native variants in evidence/renderstack-resampling-native.json.
            // Evidence: evidence/renderstack-resampling-recovery.json.
            return _superSamplingSettings.InjectionPoint;
        }
    }

    [Token(Token = "0x6001784")]
    [Address(RVA = "0x4A5FC30", Offset = "0x4A5E630", VA = "0x184A5FC30")]
    public SuperSamplingUpscaler(SuperSamplingSettings superSamplingSettings, FeatureContext featureContext)
    {
        // Reimplemented token=0x06001784; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        _superSamplingSettings = superSamplingSettings;
        _currentSuperSamplingMode = _superSamplingSettings.SuperSamplingMode;
        _featureContext = featureContext;
        _camera = featureContext.Camera;
        _material = new Material(superSamplingSettings.BicubicSamplingShader);
        _superSamplingBuffer = new CommandBuffer { name = "SuperSampling" };
        Vector2Int size = GetNewSize(_superSamplingSettings.SuperSamplingMode, featureContext);
        LowResTarget__BackingField = new DynamicRenderTarget("SuperSampling Source Target", featureContext.TargetFormat, size);
        HighResTarget__BackingField = new DynamicRenderTarget(
            "SuperSampling Destination Target",
            featureContext.TargetFormat,
            featureContext.ScreenSize
        );
        _featureContext.AddCommandBuffer(superSamplingSettings.InjectionPoint, _superSamplingBuffer);
        _previousSize = size;
        UpdateResampledBuffers();
    }

    [Token(Token = "0x6001785")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void PrepareRender(FeatureContext featureContext)
    {
        // Reimplemented token=0x06001785; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
    }

    [Token(Token = "0x6001786")]
    [Address(RVA = "0x4A600F0", Offset = "0x4A5EAF0", VA = "0x184A600F0", Slot = "10")]
    public void Render(FeatureContext featureContext)
    {
        // Reimplemented token=0x06001786; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        _superSamplingBuffer.Clear();
        _currentSuperSamplingMode = _superSamplingSettings.SuperSamplingMode;
        Vector2Int size = GetNewSize(_currentSuperSamplingMode, featureContext);
        if (IsNeedToRecreate(size))
        {
            LowResTarget.ReCreate(size);
            UpdateResampledBuffers();
            _previousSize = size;
        }
        UpscalerInput.Capture(_superSamplingBuffer, _camera, LowResTarget);
        Resample(LowResTarget, HighResTarget, _material);
    }

    [Token(Token = "0x6001787")]
    [Address(RVA = "0x4A60360", Offset = "0x4A5ED60", VA = "0x184A60360", Slot = "11")]
    public void Dispose()
    {
        // Reimplemented token=0x06001787; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        _featureContext.RemoveCommandBuffer(_superSamplingSettings.InjectionPoint, _superSamplingBuffer);
        LowResTarget?.Release();
        HighResTarget?.Release();
        _superSamplingBuffer?.Dispose();
        RemoveResampledBuffers();
        RenderStackStructure.Utils.RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x6001788")]
    [Address(RVA = "0x4A604A0", Offset = "0x4A5EEA0", VA = "0x184A604A0", Slot = "12")]
    public void NotifySizeChanged(Vector2Int newSize)
    {
        // Reimplemented token=0x06001788; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        _currentSuperSamplingMode = _superSamplingSettings.SuperSamplingMode;
        Vector2Int size = GetNewSize(_currentSuperSamplingMode, _featureContext);
        LowResTarget.ReCreate(size);
        HighResTarget.ReCreate(newSize);
        _previousSize = size;
        UpdateResampledBuffers();
    }

    [Token(Token = "0x6001789")]
    [Address(RVA = "0x4A60540", Offset = "0x4A5EF40", VA = "0x184A60540")]
    private void Resample(DynamicRenderTarget source, DynamicRenderTarget destination, Material material)
    {
        // Reimplemented token=0x06001789; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        switch (_currentSuperSamplingMode)
        {
            case ESuperSamplingMode.DownX05:
            case ESuperSamplingMode.DownX075:
                Downscale(source, destination, material);
                break;
            case ESuperSamplingMode.SuperX2:
            case ESuperSamplingMode.SuperX4:
                Upscale(source, destination, material);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    [Token(Token = "0x600178A")]
    [Address(RVA = "0x4A605C0", Offset = "0x4A5EFC0", VA = "0x184A605C0")]
    private void Upscale(DynamicRenderTarget source, DynamicRenderTarget destination, Material material)
    {
        // Reimplemented token=0x0600178A; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        if (_cmdBufAfterForwardOpaque != null)
        {
            _cmdBufAfterForwardOpaque.Clear();
            _cmdBufAfterForwardOpaque.SetRenderTarget(destination);
            _cmdBufAfterForwardOpaque.SetGlobalTexture(MainTexId, BuiltinRenderTextureType.CameraTarget);
            _cmdBufAfterForwardOpaque.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, null);
        }
        if (_cmdBufAfterForwardAlpha != null)
        {
            _cmdBufAfterForwardAlpha.Clear();
            _cmdBufAfterForwardAlpha.SetRenderTarget(destination);
            _cmdBufAfterForwardAlpha.SetGlobalTexture(MainTexId, BuiltinRenderTextureType.CameraTarget);
            _cmdBufAfterForwardAlpha.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, null);
        }
        if (_superSamplingBuffer != null)
        {
            _superSamplingBuffer.SetRenderTarget(destination);
            _superSamplingBuffer.SetGlobalTexture(MainTexId, source);
            _superSamplingBuffer.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, null);
        }
    }

    [Token(Token = "0x600178B")]
    [Address(RVA = "0x4A60CC0", Offset = "0x4A5F6C0", VA = "0x184A60CC0")]
    private void Downscale(DynamicRenderTarget source, DynamicRenderTarget destination, Material material)
    {
        // Reimplemented token=0x0600178B; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        if (_superSamplingBuffer != null)
        {
            _superSamplingBuffer.SetRenderTarget(destination);
            _superSamplingBuffer.SetGlobalTexture(MainTexId, source);
            _superSamplingBuffer.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, null);
        }
    }

    [Token(Token = "0x600178C")]
    [Address(RVA = "0x4A60F10", Offset = "0x4A5F910", VA = "0x184A60F10")]
    private bool IsNeedToRecreate(Vector2Int size)
    {
        // Reimplemented token=0x0600178C; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        return size != _previousSize;
    }

    [Token(Token = "0x600178D")]
    [Address(RVA = "0x4A60F30", Offset = "0x4A5F930", VA = "0x184A60F30")]
    private void UpdateResampledBuffers()
    {
        // Reimplemented token=0x0600178D; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        if (_currentSuperSamplingMode == ESuperSamplingMode.SuperX2 || _currentSuperSamplingMode == ESuperSamplingMode.SuperX4)
        {
            AddResampledBuffers();
        }
        else
        {
            RemoveResampledBuffers();
        }
    }

    [Token(Token = "0x600178E")]
    [Address(RVA = "0x4A60F50", Offset = "0x4A5F950", VA = "0x184A60F50")]
    private void AddResampledBuffers()
    {
        // Reimplemented token=0x0600178E; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        if (!_camera)
        {
            return;
        }
        if (_cmdBufAfterForwardOpaque == null)
        {
            _cmdBufAfterForwardOpaque = new CommandBuffer { name = "[rs] SuperSampling AfterForwardOpaque" };
        }
        _camera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, _cmdBufAfterForwardOpaque);
        _camera.AddCommandBuffer(CameraEvent.AfterForwardOpaque, _cmdBufAfterForwardOpaque);
        if (_cmdBufAfterForwardAlpha == null)
        {
            _cmdBufAfterForwardAlpha = new CommandBuffer { name = "[rs] SuperSampling AfterForwardAlpha" };
        }
        _camera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, _cmdBufAfterForwardAlpha);
        _camera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, _cmdBufAfterForwardAlpha);
    }

    [Token(Token = "0x600178F")]
    [Address(RVA = "0x4A61270", Offset = "0x4A5FC70", VA = "0x184A61270")]
    private void RemoveResampledBuffers()
    {
        // Reimplemented token=0x0600178F; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        if (_camera)
        {
            if (_cmdBufAfterForwardOpaque != null)
            {
                _camera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, _cmdBufAfterForwardOpaque);
            }
            if (_cmdBufAfterForwardAlpha != null)
            {
                _camera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, _cmdBufAfterForwardAlpha);
            }
        }
        _cmdBufAfterForwardOpaque?.Dispose();
        _cmdBufAfterForwardAlpha?.Dispose();
        _cmdBufAfterForwardOpaque = null;
        _cmdBufAfterForwardAlpha = null;
    }

    [Token(Token = "0x6001790")]
    [Address(RVA = "0x4A61460", Offset = "0x4A5FE60", VA = "0x184A61460")]
    private Vector2Int GetNewSize(ESuperSamplingMode mode, FeatureContext featureContext)
    {
        // Reimplemented token=0x06001790; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        float scale = SuperSamplingHelper.GetResampledScale(mode);
        return SuperSamplingHelper.GetResampledSize(scale, featureContext.ScreenSize);
    }

    // Original initializer token=0x06001791 nativeRVA=0x4A615D0; field initializers preserve BeforeFieldInit.
}
