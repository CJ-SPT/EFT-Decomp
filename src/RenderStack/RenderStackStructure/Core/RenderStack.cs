// RECOVERED GAME SOURCE. Original native-backed stack construction, camera registry and frame coordination.
// Evidence: evidence/renderstack-coordination-recovery.json.
// Original identities and prior reviewed leaf comments are retained.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.Volumes;
using Unity.Profiling;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C1")]
public class RenderStack : ICameraRegistry, IDisposable
{
    [Token(Token = "0x20003C2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x40018D1")]
        [FieldOffset(Offset = "0x10")]
        public CameraInfo cameraInfo;

        [Token(Token = "0x6001946")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            // Reimplemented token=0x06001946 nativeRVA=0x6C2000.
            // Evidence: evidence/renderstack-coordination-recovery.json.
        }

        [Token(Token = "0x6001947")]
        [Address(RVA = "0x4A81820", Offset = "0x4A80220", VA = "0x184A81820")]
        internal bool _003CFindDefaultSettings_003Eb__0(CameraOutputSettingsPair pair)
        {
            // Reimplemented token=0x06001947 nativeRVA=0x4A81820.
            // Evidence: evidence/renderstack-coordination-recovery.json.
            return pair.CameraType == cameraInfo.CameraType;
        }
    }

    [Token(Token = "0x40018CA")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ProfilerMarker EarlyUpdateMarker = new("[rs] EarlyUpdate");

    [Token(Token = "0x40018CB")]
    [FieldOffset(Offset = "0x8")]
    private static readonly ProfilerMarker LateUpdateMarker = new("[rs] LateUpdate");

    [Token(Token = "0x40018CC")]
    [FieldOffset(Offset = "0x10")]
    private readonly Profile _profile;

    [Token(Token = "0x40018CD")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureSet _features;

    [Token(Token = "0x40018CE")]
    [FieldOffset(Offset = "0x20")]
    private RenderStackVolumeSystem _volumeSystem;

    [Token(Token = "0x40018CF")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<CameraRenderer> _renderers = new List<CameraRenderer>();

    [Token(Token = "0x40018D0")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_CamerasChanged;

    [Token(Token = "0x1700092D")]
    public static string FeatureSetName
    {
        [Token(Token = "0x6001921")]
        [Address(RVA = "0x4A7E5A0", Offset = "0x4A7CFA0", VA = "0x184A7E5A0")]
        get
        {
            // Reimplemented token=0x06001921 nativeRVA=0x4A7E5A0.
            // Evidence: evidence/renderstack-coordination-recovery.json.
            return "_features";
        }
    }

    [Token(Token = "0x1700092E")]
    public static string RenderersName
    {
        [Token(Token = "0x6001922")]
        [Address(RVA = "0x4A7E5E0", Offset = "0x4A7CFE0", VA = "0x184A7E5E0")]
        get
        {
            // Reimplemented token=0x06001922 nativeRVA=0x4A7E5E0.
            // Evidence: evidence/renderstack-coordination-recovery.json.
            return "_renderers";
        }
    }

    [Token(Token = "0x1700092F")]
    public Profile Profile
    {
        [Token(Token = "0x6001923")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06001923 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._profile;
        }
    }

    [Token(Token = "0x17000930")]
    public IReadOnlyList<CameraRenderer> Renderers
    {
        [Token(Token = "0x6001924")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001924 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-coordination-recovery.json.
            return _renderers;
        }
    }

    [Token(Token = "0x17000931")]
    public RenderStackVolumeSystem VolumeSystem
    {
        [Token(Token = "0x6001925")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001925 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._volumeSystem;
        }
    }

    [Token(Token = "0x1400001E")]
    public event Action CamerasChanged
    {
        [Token(Token = "0x6001926")]
        [Address(RVA = "0x4A7E620", Offset = "0x4A7D020", VA = "0x184A7E620")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06001926 nativeRVA=0x4A7E620.
            // Evidence: evidence/renderstack-coordination-recovery.json.
            Action current = m_CamerasChanged;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_CamerasChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6001927")]
        [Address(RVA = "0x4A7E710", Offset = "0x4A7D110", VA = "0x184A7E710")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06001927 nativeRVA=0x4A7E710.
            // Evidence: evidence/renderstack-coordination-recovery.json.
            Action current = m_CamerasChanged;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_CamerasChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x6001928")]
    [Address(RVA = "0x4A7E800", Offset = "0x4A7D200", VA = "0x184A7E800")]
    public RenderStack(Profile profile)
        : this(profile, null)
    {
        // Reimplemented token=0x06001928 nativeRVA=0x4A7E800.
        // Evidence: evidence/renderstack-coordination-recovery.json.
    }

    [Token(Token = "0x6001929")]
    [Address(RVA = "0x4A7E810", Offset = "0x4A7D210", VA = "0x184A7E810")]
    public RenderStack(Profile profile, RenderStackVolumeSystem volumeSystem)
    {
        // Reimplemented token=0x06001929 nativeRVA=0x4A7E810.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        if (!profile)
        {
            throw new ArgumentNullException(nameof(profile));
        }
        foreach (ImageEffectProfileBase effectProfile in profile.ImageEffects)
        {
            if (!effectProfile)
            {
                throw new InvalidOperationException("Image effect profile is missing");
            }
        }
        _profile = profile;
        _volumeSystem = volumeSystem;
        if (_volumeSystem != null && _volumeSystem.Stack != null)
        {
            throw new InvalidOperationException("Volume system already belongs to a RenderStack");
        }
        Shader.SetGlobalTexture("_ScopeMask", Texture2D.blackTexture);
        _features = new FeatureSet(_profile.Features);
        _features.Initialize(this);
        if (_volumeSystem != null)
        {
            _volumeSystem.Disposed += OnVolumeSystemDisposed;
        }
        _volumeSystem?.Attach(this);
        SubscribeCameraEvents();
    }

    [Token(Token = "0x600192A")]
    [Address(RVA = "0x4A7EF70", Offset = "0x4A7D970", VA = "0x184A7EF70", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x0600192A nativeRVA=0x4A7EF70.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        UnsubscribeCameraEvents();
        m_CamerasChanged = null;
        while (_renderers.Count > 0)
        {
            UnregisterCamera(_renderers[_renderers.Count - 1].CameraType);
        }
        RenderStackVolumeSystem volumeSystem = _volumeSystem;
        _volumeSystem = null;
        if (volumeSystem != null)
        {
            volumeSystem.Disposed -= OnVolumeSystemDisposed;
            volumeSystem.Dispose();
        }
        _features.Dispose();
    }

    [Token(Token = "0x600192B")]
    public T GetFeature<T>()
        where T : class, IFeature
    {
        // Reimplemented token=0x0600192B nativeRVA=0x2C75BE0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        return _features.Get<T>();
    }

    [Token(Token = "0x600192C")]
    [Address(RVA = "0x4A7F2A0", Offset = "0x4A7DCA0", VA = "0x184A7F2A0")]
    public CameraRenderer FindRenderer(RenderStackStructure.Data.CameraType cameraType)
    {
        // Reimplemented token=0x0600192C nativeRVA=0x4A7F2A0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        foreach (CameraRenderer renderer in _renderers)
        {
            if (renderer.CameraType == cameraType)
            {
                return renderer;
            }
        }
        return null;
    }

    [Token(Token = "0x600192D")]
    public TImageEffect GetImageEffect<TImageEffect>(RenderStackStructure.Data.CameraType cameraType)
        where TImageEffect : class, IImageEffect
    {
        // Reimplemented token=0x0600192D nativeRVA=0x11A220.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        return FindRenderer(cameraType)?.GetImageEffect<TImageEffect>();
    }

    [Token(Token = "0x600192E")]
    [Address(RVA = "0x4A7F530", Offset = "0x4A7DF30", VA = "0x184A7F530")]
    public IImageEffect GetImageEffect(RenderStackStructure.Data.CameraType cameraType, Type imageEffectType)
    {
        // Reimplemented token=0x0600192E nativeRVA=0x4A7F530.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        return FindRenderer(cameraType)?.GetImageEffect(imageEffectType);
    }

    [Token(Token = "0x600192F")]
    [Address(RVA = "0x4A7F570", Offset = "0x4A7DF70", VA = "0x184A7F570")]
    public bool TryGetCameraType(Camera camera, out RenderStackStructure.Data.CameraType cameraType)
    {
        // Reimplemented token=0x0600192F nativeRVA=0x4A7F570.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        cameraType = null;
        if (!camera)
        {
            return false;
        }
        CameraRenderer renderer = FindRenderer(camera);
        if (renderer == null)
        {
            return false;
        }
        cameraType = renderer.CameraType;
        return true;
    }

    [Token(Token = "0x6001930")]
    [Address(RVA = "0x4A7F730", Offset = "0x4A7E130", VA = "0x184A7F730", Slot = "4")]
    public void RegisterCamera(CameraInfo cameraInfo)
    {
        // Reimplemented token=0x06001930 nativeRVA=0x4A7F730.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        if (FindRenderer(cameraInfo.CameraType) != null)
        {
            throw new InvalidOperationException(string.Format("Camera type {0} is already registered", cameraInfo.CameraType));
        }
        CameraOutputSettings settings = FindDefaultSettings(cameraInfo);
        FeatureContext context = new FeatureContext(cameraInfo, _profile.RenderOrder, settings, cameraInfo.Presenter);
        ImageEffects effects = new ImageEffects(context, _profile.ImgEffectsPoint);
        CameraRenderer renderer = new CameraRenderer(context, effects, cameraInfo.Presenter);
        renderer.SetAntialiasing(_profile.Antialiasing);
        renderer.SetUpscaler(_profile.Upscaler);
        RegisterFeatureRenderers(context, renderer);
        RegisterImageEffects(effects.Context, renderer);
        _renderers.Add(renderer);
        m_CamerasChanged?.Invoke();
    }

    [Token(Token = "0x6001931")]
    [Address(RVA = "0x4A7FB20", Offset = "0x4A7E520", VA = "0x184A7FB20")]
    public bool UnregisterCamera(RenderStackStructure.Data.CameraType cameraType)
    {
        // Reimplemented token=0x06001931 nativeRVA=0x4A7FB20.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        CameraRenderer renderer = FindRenderer(cameraType);
        if (renderer == null)
        {
            return false;
        }
        renderer.Dispose();
        _renderers.Remove(renderer);
        m_CamerasChanged?.Invoke();
        return true;
    }

    [Token(Token = "0x6001932")]
    [Address(RVA = "0x4A7FBC0", Offset = "0x4A7E5C0", VA = "0x184A7FBC0")]
    public void ApplySettings(RenderStackStructure.Data.CameraType cameraType, CameraOutputSettings settings)
    {
        // Reimplemented token=0x06001932 nativeRVA=0x4A7FBC0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        FindRenderer(cameraType)?.ApplySettings(settings);
    }

    [Token(Token = "0x6001933")]
    [Address(RVA = "0x4A7FD50", Offset = "0x4A7E750", VA = "0x184A7FD50")]
    public void SetAntialiasing(AntialiasingSettings settings)
    {
        // Reimplemented token=0x06001933 nativeRVA=0x4A7FD50.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        foreach (CameraRenderer renderer in _renderers)
        {
            renderer.SetAntialiasing(settings.CameraPurpose.IsValid(renderer.CameraType) ? settings : null);
        }
    }

    [Token(Token = "0x6001934")]
    [Address(RVA = "0x4A7FF70", Offset = "0x4A7E970", VA = "0x184A7FF70")]
    public void SetAntialiasingForTargetCamera(RenderStackStructure.Data.CameraType cameraType, AntialiasingSettings settings)
    {
        // Reimplemented token=0x06001934 nativeRVA=0x4A7FF70.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        FindRenderer(cameraType)?.SetAntialiasing(settings);
    }

    [Token(Token = "0x6001935")]
    [Address(RVA = "0x4A7FFA0", Offset = "0x4A7E9A0", VA = "0x184A7FFA0")]
    public void SetUpscaler(UpscalerSettings settings)
    {
        // Reimplemented token=0x06001935 nativeRVA=0x4A7FFA0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        foreach (CameraRenderer renderer in _renderers)
        {
            renderer.SetUpscaler(settings.CameraPurpose.IsValid(renderer.CameraType) ? settings : null);
        }
    }

    [Token(Token = "0x6001936")]
    [Address(RVA = "0x4A801C0", Offset = "0x4A7EBC0", VA = "0x184A801C0")]
    public void SetUpscalerForTargetCamera(RenderStackStructure.Data.CameraType cameraType, UpscalerSettings settings)
    {
        // Reimplemented token=0x06001936 nativeRVA=0x4A801C0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        FindRenderer(cameraType)?.SetUpscaler(settings);
    }

    [Token(Token = "0x6001937")]
    [Address(RVA = "0x4A801F0", Offset = "0x4A7EBF0", VA = "0x184A801F0")]
    public void SetTemporalShaderKeywordsForTargetCamera(RenderStackStructure.Data.CameraType cameraType, bool taaEnabled, bool dlssEnabled)
    {
        // Reimplemented token=0x06001937 nativeRVA=0x4A801F0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        FindRenderer(cameraType)?.SetTemporalShaderKeywords(taaEnabled, dlssEnabled);
    }

    [Token(Token = "0x6001938")]
    [Address(RVA = "0x4A80270", Offset = "0x4A7EC70", VA = "0x184A80270")]
    private void RegisterFeatureRenderers(FeatureContext context, CameraRenderer cameraRenderer)
    {
        // Reimplemented token=0x06001938 nativeRVA=0x4A80270.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        foreach (IFeatureRenderer renderer in _features.CreateRenderers(context))
        {
            cameraRenderer.AddFeatureRenderer(renderer);
        }
    }

    [Token(Token = "0x6001939")]
    [Address(RVA = "0x4A805E0", Offset = "0x4A7EFE0", VA = "0x184A805E0")]
    private void RegisterImageEffects(ImageEffectContext context, CameraRenderer cameraRenderer)
    {
        // Reimplemented token=0x06001939 nativeRVA=0x4A805E0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        foreach (ImageEffectProfileBase effectProfile in _profile.ImageEffects)
        {
            if (effectProfile.CameraPurpose.IsValid(cameraRenderer.CameraType))
            {
                cameraRenderer.AddImageEffect(effectProfile.Create(context));
            }
        }
    }

    [Token(Token = "0x600193A")]
    [Address(RVA = "0x4A80890", Offset = "0x4A7F290", VA = "0x184A80890")]
    public void EarlyUpdate()
    {
        // Reimplemented token=0x0600193A nativeRVA=0x4A80890.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        using (EarlyUpdateMarker.Auto())
        {
            _features.EarlyUpdate();
        }
    }

    [Token(Token = "0x600193B")]
    [Address(RVA = "0x4A809A0", Offset = "0x4A7F3A0", VA = "0x184A809A0")]
    public void LateUpdate()
    {
        // Reimplemented token=0x0600193B nativeRVA=0x4A809A0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        using (LateUpdateMarker.Auto())
        {
            _volumeSystem?.Update();
            _features.LateUpdate();
        }
    }

    [Token(Token = "0x600193C")]
    [Address(RVA = "0x4A80AC0", Offset = "0x4A7F4C0", VA = "0x184A80AC0")]
    private void OnVolumeSystemDisposed()
    {
        // Reimplemented token=0x0600193C nativeRVA=0x4A80AC0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        _volumeSystem.Disposed -= OnVolumeSystemDisposed;
        _volumeSystem = null;
    }

    [Token(Token = "0x600193D")]
    [Address(RVA = "0x4A80BB0", Offset = "0x4A7F5B0", VA = "0x184A80BB0")]
    internal void FlushObjects()
    {
        // Reimplemented token=0x0600193D nativeRVA=0x4A80BB0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        _features.FlushObjects();
    }

    [Token(Token = "0x600193E")]
    [Address(RVA = "0x4A80BD0", Offset = "0x4A7F5D0", VA = "0x184A80BD0")]
    internal void SubscribeCameraEvents()
    {
        // Reimplemented token=0x0600193E nativeRVA=0x4A80BD0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        UnsubscribeCameraEvents();
        Camera.onPreCull += OnCameraPreCull;
        Camera.onPreRender += OnCameraPreRender;
        Camera.onPostRender += OnCameraPostRender;
    }

    [Token(Token = "0x600193F")]
    [Address(RVA = "0x4A80FC0", Offset = "0x4A7F9C0", VA = "0x184A80FC0")]
    internal void UnsubscribeCameraEvents()
    {
        // Reimplemented token=0x0600193F nativeRVA=0x4A80FC0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        Camera.onPreCull -= OnCameraPreCull;
        Camera.onPreRender -= OnCameraPreRender;
        Camera.onPostRender -= OnCameraPostRender;
    }

    [Token(Token = "0x6001940")]
    [Address(RVA = "0x4A813B0", Offset = "0x4A7FDB0", VA = "0x184A813B0")]
    private void OnCameraPreCull(Camera camera)
    {
        // Reimplemented token=0x06001940 nativeRVA=0x4A813B0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        FindRenderer(camera)?.Cull();
    }

    [Token(Token = "0x6001941")]
    [Address(RVA = "0x4A813E0", Offset = "0x4A7FDE0", VA = "0x184A813E0")]
    private void OnCameraPreRender(Camera camera)
    {
        // Reimplemented token=0x06001941 nativeRVA=0x4A813E0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        FindRenderer(camera)?.Render();
    }

    [Token(Token = "0x6001942")]
    [Address(RVA = "0x4A81410", Offset = "0x4A7FE10", VA = "0x184A81410")]
    private void OnCameraPostRender(Camera camera)
    {
        // Reimplemented token=0x06001942 nativeRVA=0x4A81410.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        FindRenderer(camera)?.PostRender();
    }

    [Token(Token = "0x6001943")]
    [Address(RVA = "0x4A81510", Offset = "0x4A7FF10", VA = "0x184A81510")]
    private CameraRenderer FindRenderer(Camera camera)
    {
        // Reimplemented token=0x06001943 nativeRVA=0x4A81510.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        for (int i = 0; i < _renderers.Count; i++)
        {
            if (ReferenceEquals(_renderers[i].Camera, camera))
            {
                return _renderers[i];
            }
        }
        return null;
    }

    [Token(Token = "0x6001944")]
    [Address(RVA = "0x4A815E0", Offset = "0x4A7FFE0", VA = "0x184A815E0")]
    private CameraOutputSettings FindDefaultSettings(CameraInfo cameraInfo)
    {
        // Reimplemented token=0x06001944 nativeRVA=0x4A815E0.
        // Evidence: evidence/renderstack-coordination-recovery.json.
        var state = new _003C_003Ec__DisplayClass47_0 { cameraInfo = cameraInfo };
        CameraOutputSettingsPair pair = _profile.OutputSettings.FirstOrDefault(state._003CFindDefaultSettings_003Eb__0);
        return pair != null ? pair.Settings : new CameraOutputSettings(state.cameraInfo.Camera);
    }

    // Original initializer token=0x06001945 nativeRVA=0x4A81770; field initializers preserve BeforeFieldInit.
}
