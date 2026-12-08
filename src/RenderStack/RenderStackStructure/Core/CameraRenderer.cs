// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.
// Evidence: evidence/renderstack-camera-renderer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using Unity.Profiling;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003CA")]
public class CameraRenderer
{
    [Token(Token = "0x20003CB")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40018F8")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<float>.Normalizer _003C0_003E__NormalizeFov;
    }

    [Token(Token = "0x40018EE")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ProfilerMarker CullMarker = new("[rs] CameraRenderer.Cull");

    [Token(Token = "0x40018EF")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _context;

    [Token(Token = "0x40018F0")]
    [FieldOffset(Offset = "0x18")]
    private readonly ImageEffects _imageEffects;

    [Token(Token = "0x40018F1")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<IFeatureRenderer> _renderers = new();

    [Token(Token = "0x40018F2")]
    [FieldOffset(Offset = "0x28")]
    private readonly IPresenter _presenter;

    [Token(Token = "0x40018F3")]
    [FieldOffset(Offset = "0x30")]
    private readonly CameraScope _scope;

    [Token(Token = "0x40018F4")]
    [FieldOffset(Offset = "0x38")]
    private IAntialiasing _antialiasing;

    [Token(Token = "0x40018F5")]
    [FieldOffset(Offset = "0x40")]
    private IUpscaler _upscaler;

    [Token(Token = "0x40018F6")]
    [FieldOffset(Offset = "0x48")]
    private Vector2Int _outputSize;

    [Token(Token = "0x40018F7")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly VolumeValue<float> Fov__BackingField;

    [Token(Token = "0x1700093B")]
    public Camera Camera
    {
        [Token(Token = "0x6001981")]
        [Address(RVA = "0x19FEF00", Offset = "0x19FD900", VA = "0x1819FEF00")]
        get
        {
            // Reimplemented token=0x06001981 nativeRVA=0x19FEF00.
            // Evidence: evidence/renderstack-camera-renderer-native.json.
            return _context.Camera;
        }
    }

    [Token(Token = "0x1700093C")]
    public RenderStackStructure.Data.CameraType CameraType
    {
        [Token(Token = "0x6001982")]
        [Address(RVA = "0x1B0CEC0", Offset = "0x1B0B8C0", VA = "0x181B0CEC0")]
        get
        {
            // Reimplemented token=0x06001982 nativeRVA=0x1B0CEC0.
            // Evidence: evidence/renderstack-camera-renderer-native.json.
            return _context.CameraType;
        }
    }

    [Token(Token = "0x1700093D")]
    public CameraConstantBuffer CameraData
    {
        [Token(Token = "0x6001983")]
        [Address(RVA = "0xD5D320", Offset = "0xD5BD20", VA = "0x180D5D320")]
        get
        {
            // Reimplemented token=0x06001983 nativeRVA=0xD5D320.
            // Evidence: evidence/renderstack-camera-renderer-native.json.
            return _context.CameraData;
        }
    }

    [Token(Token = "0x1700093E")]
    public VolumeValue<float> Fov
    {
        [Token(Token = "0x6001984")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001984 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Fov__BackingField;
        }
    }

    [Token(Token = "0x1700093F")]
    public static string FeatureRenderersName
    {
        [Token(Token = "0x6001985")]
        [Address(RVA = "0x4A84150", Offset = "0x4A82B50", VA = "0x184A84150")]
        get
        {
            // Reimplemented token=0x06001985 nativeRVA=0x4A84150.
            // Evidence: evidence/renderstack-camera-renderer-native.json.
            return "_renderers";
        }
    }

    [Token(Token = "0x17000940")]
    public static string ImageEffectsName
    {
        [Token(Token = "0x6001986")]
        [Address(RVA = "0x4A84190", Offset = "0x4A82B90", VA = "0x184A84190")]
        get
        {
            // Reimplemented token=0x06001986 nativeRVA=0x4A84190.
            // Evidence: evidence/renderstack-camera-renderer-native.json.
            return "_imageEffects";
        }
    }

    [Token(Token = "0x6001987")]
    [Address(RVA = "0x4A841D0", Offset = "0x4A82BD0", VA = "0x184A841D0")]
    public CameraRenderer(FeatureContext context, ImageEffects imageEffects, IPresenter presenter)
    {
        // Reimplemented token=0x06001987 nativeRVA=0x4A841D0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _context = context;
        _imageEffects = imageEffects;
        _presenter = presenter;
        _scope = new CameraScope(Camera);
        _outputSize = presenter.ScreenSize;
        float fov = Camera.fieldOfView;
        VolumeValue<float>.Normalizer normalize = _003C_003EO._003C0_003E__NormalizeFov;
        if (normalize == null)
        {
            normalize = new VolumeValue<float>.Normalizer(NormalizeFov);
            _003C_003EO._003C0_003E__NormalizeFov = normalize;
        }
        Fov__BackingField = new VolumeValue<float>(fov, normalize);
        Fov.CurrentChanged += ApplyFov;
    }

    [Token(Token = "0x6001988")]
    [Address(RVA = "0x4A847D0", Offset = "0x4A831D0", VA = "0x184A847D0")]
    public void ApplySettings(CameraOutputSettings settings)
    {
        // Reimplemented token=0x06001988 nativeRVA=0x4A847D0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _context.ApplySettings(settings);
        Fov.Baseline = settings.FOV;
        ApplyFov();
    }

    [Token(Token = "0x6001989")]
    [Address(RVA = "0x4A84950", Offset = "0x4A83350", VA = "0x184A84950")]
    public void Dispose()
    {
        // Reimplemented token=0x06001989 nativeRVA=0x4A84950.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        if (Camera && Fov.Current != Fov.Baseline)
        {
            Camera.fieldOfView = Fov.Baseline;
        }
        Fov.Dispose();
        foreach (IFeatureRenderer renderer in _renderers)
        {
            renderer.Dispose();
        }
        _renderers.Clear();
        _antialiasing?.Dispose();
        _upscaler?.Dispose();
        RestoreProjection();
        _scope.Dispose();
        _imageEffects.Dispose();
        _context.Dispose();
        _presenter.Dispose();
    }

    [Token(Token = "0x600198A")]
    [Address(RVA = "0x4A84FC0", Offset = "0x4A839C0", VA = "0x184A84FC0")]
    public void SetAntialiasing(AntialiasingSettings antialiasingSettings)
    {
        // Reimplemented token=0x0600198A nativeRVA=0x4A84FC0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _antialiasing?.Dispose();
        _antialiasing =
            antialiasingSettings && antialiasingSettings.CameraPurpose.IsValid(CameraType)
                ? antialiasingSettings.Create(_context)
                : new EmptyAntialiasing();
    }

    [Token(Token = "0x600198B")]
    [Address(RVA = "0x4A851F0", Offset = "0x4A83BF0", VA = "0x184A851F0")]
    public void SetTemporalShaderKeywords(bool taaEnabled, bool dlssEnabled)
    {
        // Reimplemented token=0x0600198B nativeRVA=0x4A851F0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _scope.SetTemporalKeywords(taaEnabled, dlssEnabled);
    }

    [Token(Token = "0x600198C")]
    [Address(RVA = "0x4A85240", Offset = "0x4A83C40", VA = "0x184A85240")]
    public void SetUpscaler(UpscalerSettings upscalerSettings)
    {
        // Reimplemented token=0x0600198C nativeRVA=0x4A85240.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _upscaler?.Dispose();
        _upscaler = CreateUpscaler(upscalerSettings);
        _context.SetUpscaler(_upscaler);
        _presenter.SetUpscaler(_upscaler);
        NotifySizeChanged();
    }

    [Token(Token = "0x600198D")]
    [Address(RVA = "0x4A856D0", Offset = "0x4A840D0", VA = "0x184A856D0")]
    public void AddFeatureRenderer(IFeatureRenderer featureRenderer)
    {
        // Reimplemented token=0x0600198D nativeRVA=0x4A856D0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _renderers.Add(featureRenderer);
    }

    [Token(Token = "0x600198E")]
    [Address(RVA = "0x4A85770", Offset = "0x4A84170", VA = "0x184A85770")]
    public void AddImageEffect(IImageEffect imageEffect)
    {
        // Reimplemented token=0x0600198E nativeRVA=0x4A85770.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _imageEffects.Add(imageEffect);
    }

    [Token(Token = "0x600198F")]
    public T GetImageEffect<T>()
        where T : class, IImageEffect
    {
        // Reimplemented token=0x0600198F nativeRVA=0x2A8FDC0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        return (T)_imageEffects.Get(typeof(T));
    }

    [Token(Token = "0x6001990")]
    [Address(RVA = "0x4A85840", Offset = "0x4A84240", VA = "0x184A85840")]
    public IImageEffect GetImageEffect(Type imageEffectType)
    {
        // Reimplemented token=0x06001990 nativeRVA=0x4A85840.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        return _imageEffects.Get(imageEffectType);
    }

    [Token(Token = "0x6001991")]
    public T GetFeatureRenderer<T>()
        where T : class, IFeatureRenderer
    {
        // Reimplemented token=0x06001991 nativeRVA=0x2A8FC30.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        foreach (IFeatureRenderer renderer in _renderers)
        {
            if (renderer is T result)
            {
                return result;
            }
        }
        return null;
    }

    [Token(Token = "0x6001992")]
    [Address(RVA = "0x4A85860", Offset = "0x4A84260", VA = "0x184A85860")]
    public void Cull()
    {
        // Reimplemented token=0x06001992 nativeRVA=0x4A85860.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        Camera.ResetProjectionMatrix();
        foreach (IFeatureRenderer renderer in _renderers)
        {
            renderer.Cull();
        }
    }

    [Token(Token = "0x6001993")]
    [Address(RVA = "0x4A85B00", Offset = "0x4A84500", VA = "0x184A85B00")]
    public void Render()
    {
        // Reimplemented token=0x06001993 nativeRVA=0x4A85B00.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        if (OutputSizeChanged())
        {
            NotifySizeChanged();
        }
        SetCameraDepthTextureMode();
        _presenter.Render();
        _context.PrepareRender();
        CaptureNonJitteredProjection();
        _antialiasing.PrepareRender(_context);
        _upscaler.PrepareRender(_context);
        _context.CameraData.Update(Camera, _context.GetInputSize());
        foreach (IFeatureRenderer renderer in _renderers)
        {
            renderer.Render();
        }
        _antialiasing.Render(_context);
        _upscaler.Render(_context);
        _imageEffects.Render();
    }

    [Token(Token = "0x6001994")]
    [Address(RVA = "0x4A86390", Offset = "0x4A84D90", VA = "0x184A86390")]
    public void PostRender()
    {
        // Reimplemented token=0x06001994 nativeRVA=0x4A86390.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        Camera.ResetProjectionMatrix();
        _presenter.PostRender();
    }

    [Token(Token = "0x6001995")]
    [Address(RVA = "0x4A86480", Offset = "0x4A84E80", VA = "0x184A86480")]
    private static void NormalizeFov(ref float value)
    {
        // Reimplemented token=0x06001995 nativeRVA=0x4A86480.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        value =
            value < 1f ? 1f
            : value > 179f ? 179f
            : value;
    }

    [Token(Token = "0x6001996")]
    [Address(RVA = "0x4A864B0", Offset = "0x4A84EB0", VA = "0x184A864B0")]
    private void ApplyFov()
    {
        // Reimplemented token=0x06001996 nativeRVA=0x4A864B0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        if (Camera)
        {
            Camera.fieldOfView = Fov.Current;
        }
    }

    [Token(Token = "0x6001997")]
    [Address(RVA = "0x4A865D0", Offset = "0x4A84FD0", VA = "0x184A865D0")]
    private IUpscaler CreateUpscaler(UpscalerSettings upscalerSettings)
    {
        // Reimplemented token=0x06001997 nativeRVA=0x4A865D0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        if (upscalerSettings && upscalerSettings.CameraPurpose.IsValid(CameraType) && upscalerSettings.IsSupported())
        {
            return upscalerSettings.Create(_context);
        }
        return new EmptyUpscaler();
    }

    [Token(Token = "0x6001998")]
    [Address(RVA = "0x4A86720", Offset = "0x4A85120", VA = "0x184A86720")]
    private void SetCameraDepthTextureMode()
    {
        // Reimplemented token=0x06001998 nativeRVA=0x4A86720.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        Camera.depthTextureMode = _antialiasing.DepthTextureMode | _upscaler.DepthTextureMode;
        foreach (IFeatureRenderer renderer in _renderers)
        {
            Camera camera = Camera;
            camera.depthTextureMode |= renderer.DepthTextureMode;
        }
    }

    [Token(Token = "0x6001999")]
    [Address(RVA = "0x4A86AE0", Offset = "0x4A854E0", VA = "0x184A86AE0")]
    private void NotifySizeChanged()
    {
        // Reimplemented token=0x06001999 nativeRVA=0x4A86AE0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        foreach (IFeatureRenderer renderer in _renderers)
        {
            renderer.NotifySizeChanged();
        }
        _imageEffects.NotifySizeChanged();
    }

    [Token(Token = "0x600199A")]
    [Address(RVA = "0x4A86DB0", Offset = "0x4A857B0", VA = "0x184A86DB0")]
    private bool OutputSizeChanged()
    {
        // Reimplemented token=0x0600199A nativeRVA=0x4A86DB0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        Vector2Int size = _context.ScreenSize;
        if (size == Vector2Int.zero)
        {
            return false;
        }
        bool changed = _outputSize != size;
        _outputSize = size;
        return changed;
    }

    [Token(Token = "0x600199B")]
    [Address(RVA = "0x4A86EA0", Offset = "0x4A858A0", VA = "0x184A86EA0")]
    private void RestoreProjection()
    {
        // Reimplemented token=0x0600199B nativeRVA=0x4A86EA0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        Camera camera = Camera;
        if (camera)
        {
            camera.ResetProjectionMatrix();
            camera.nonJitteredProjectionMatrix = camera.projectionMatrix;
            camera.useJitteredProjectionMatrixForTransparentRendering = false;
        }
    }

    [Token(Token = "0x600199C")]
    [Address(RVA = "0x4A870F0", Offset = "0x4A85AF0", VA = "0x184A870F0")]
    private void CaptureNonJitteredProjection()
    {
        // Reimplemented token=0x0600199C nativeRVA=0x4A870F0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        Camera camera = Camera;
        camera.nonJitteredProjectionMatrix = camera.projectionMatrix;
        camera.useJitteredProjectionMatrixForTransparentRendering = false;
    }

    // Original generated initializer token=0x0600199D nativeRVA=0x4A87290; field initializer preserves BeforeFieldInit.
}
