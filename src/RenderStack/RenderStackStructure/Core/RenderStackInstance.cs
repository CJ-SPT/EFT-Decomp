// REIMPLEMENTED GAME SOURCE. Native-backed lifecycle and forwarding behavior.
// Evidence: evidence/renderstack-lifecycle-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.Volumes;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C4")]
public static class RenderStackInstance
{
    [Token(Token = "0x40018D5")]
    [FieldOffset(Offset = "0x0")]
    private static RenderStack _instance;

    [Token(Token = "0x40018D6")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static Action m_Changed;

    [Token(Token = "0x17000932")]
    public static RenderStack Instance
    {
        [Token(Token = "0x6001951")]
        [Address(RVA = "0x4A81C60", Offset = "0x4A80660", VA = "0x184A81C60")]
        get
        {
            // Reimplemented token=0x06001951; native variants in evidence/renderstack-lifecycle-native.json.
            // Evidence: evidence/renderstack-lifecycle-recovery.json.
            return _instance;
        }
    }

    [Token(Token = "0x17000933")]
    public static bool IsInitialized
    {
        [Token(Token = "0x6001954")]
        [Address(RVA = "0x4A81EC0", Offset = "0x4A808C0", VA = "0x184A81EC0")]
        get
        {
            // Reimplemented token=0x06001954; native variants in evidence/renderstack-lifecycle-native.json.
            // Evidence: evidence/renderstack-lifecycle-recovery.json.
            return _instance != null;
        }
    }

    [Token(Token = "0x17000934")]
    public static RenderStackVolumeSystem VolumeSystem
    {
        [Token(Token = "0x6001955")]
        [Address(RVA = "0x4A81F00", Offset = "0x4A80900", VA = "0x184A81F00")]
        get
        {
            // Reimplemented token=0x06001955; native variants in evidence/renderstack-lifecycle-native.json.
            // Evidence: evidence/renderstack-lifecycle-recovery.json.
            return _instance?.VolumeSystem;
        }
    }

    [Token(Token = "0x1400001F")]
    public static event Action Changed
    {
        [Token(Token = "0x6001952")]
        [Address(RVA = "0x4A81CA0", Offset = "0x4A806A0", VA = "0x184A81CA0")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06001952; native variants in evidence/renderstack-lifecycle-native.json.
            // Evidence: evidence/renderstack-lifecycle-recovery.json.
            Action current = m_Changed;
            Action previous;
            do
            {
                previous = current;
                Action combined = (Action)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_Changed, combined, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6001953")]
        [Address(RVA = "0x4A81DB0", Offset = "0x4A807B0", VA = "0x184A81DB0")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06001953; native variants in evidence/renderstack-lifecycle-native.json.
            // Evidence: evidence/renderstack-lifecycle-recovery.json.
            Action current = m_Changed;
            Action previous;
            do
            {
                previous = current;
                Action removed = (Action)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_Changed, removed, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x6001956")]
    [Address(RVA = "0x4A81F50", Offset = "0x4A80950", VA = "0x184A81F50")]
    public static CameraRenderer FindRenderer(CameraType cameraType)
    {
        // Reimplemented token=0x06001956; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        return _instance?.FindRenderer(cameraType);
    }

    [Token(Token = "0x6001957")]
    [Address(RVA = "0x4A81FB0", Offset = "0x4A809B0", VA = "0x184A81FB0")]
    public static void Initialize(Profile profile, RenderStackVolumeSystem volumeSystem)
    {
        // Reimplemented token=0x06001957; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        if (_instance != null)
        {
            throw new InvalidOperationException("RenderStackInstance is already initialized");
        }
        if (!profile)
        {
            throw new ArgumentNullException(nameof(profile));
        }
        if (volumeSystem == null)
        {
            throw new ArgumentNullException(nameof(volumeSystem));
        }
        RenderStackVolume[] volumes = UnityEngine.Object.FindObjectsByType<RenderStackVolume>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.InstanceID
        );
        RenderStack instance = new RenderStack(profile, volumeSystem);
        try
        {
            foreach (RenderStackVolume volume in volumes)
            {
                volume.Register(volumeSystem);
            }
            volumeSystem.Update();
        }
        catch
        {
            instance.Dispose();
            throw;
        }
        _instance = instance;
        NotifyChanged();
    }

    [Token(Token = "0x6001958")]
    [Address(RVA = "0x4A82310", Offset = "0x4A80D10", VA = "0x184A82310")]
    public static void Dispose()
    {
        // Reimplemented token=0x06001958; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        RenderStack current = _instance;
        if (current == null)
        {
            return;
        }
        _instance = null;
        try
        {
            NotifyChanged();
        }
        finally
        {
            current.Dispose();
        }
    }

    [Token(Token = "0x6001959")]
    [Address(RVA = "0x4A82480", Offset = "0x4A80E80", VA = "0x184A82480")]
    public static RenderStack RecordState()
    {
        // Reimplemented token=0x06001959; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        RenderStack current = _instance;
        _instance = null;
        current?.UnsubscribeCameraEvents();
        return current;
    }

    [Token(Token = "0x600195A")]
    [Address(RVA = "0x4A82530", Offset = "0x4A80F30", VA = "0x184A82530")]
    public static void RestoreState(RenderStack renderStack)
    {
        // Reimplemented token=0x0600195A; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _instance = renderStack;
        renderStack?.SubscribeCameraEvents();
    }

    [Token(Token = "0x600195B")]
    [Address(RVA = "0x4A825E0", Offset = "0x4A80FE0", VA = "0x184A825E0")]
    public static void SetAntialiasing(AntialiasingSettings settings)
    {
        // Reimplemented token=0x0600195B; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _instance?.SetAntialiasing(settings);
    }

    [Token(Token = "0x600195C")]
    [Address(RVA = "0x4A82660", Offset = "0x4A81060", VA = "0x184A82660")]
    public static void SetAntialiasingForTargetCamera(CameraType cameraType, AntialiasingSettings settings)
    {
        // Reimplemented token=0x0600195C; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _instance?.SetAntialiasingForTargetCamera(cameraType, settings);
    }

    [Token(Token = "0x600195D")]
    [Address(RVA = "0x4A82700", Offset = "0x4A81100", VA = "0x184A82700")]
    public static void SetUpscaler(UpscalerSettings settings)
    {
        // Reimplemented token=0x0600195D; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _instance?.SetUpscaler(settings);
    }

    [Token(Token = "0x600195E")]
    [Address(RVA = "0x4A82780", Offset = "0x4A81180", VA = "0x184A82780")]
    public static void SetUpscalerForTargetCamera(CameraType cameraType, UpscalerSettings settings)
    {
        // Reimplemented token=0x0600195E; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _instance?.SetUpscalerForTargetCamera(cameraType, settings);
    }

    [Token(Token = "0x600195F")]
    [Address(RVA = "0x4A82820", Offset = "0x4A81220", VA = "0x184A82820")]
    public static void SetTemporalShaderKeywordsForTargetCamera(CameraType cameraType, bool taaEnabled, bool dlssEnabled)
    {
        // Reimplemented token=0x0600195F; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _instance?.SetTemporalShaderKeywordsForTargetCamera(cameraType, taaEnabled, dlssEnabled);
    }

    [Token(Token = "0x6001960")]
    [Address(RVA = "0x1DDBB40", Offset = "0x1DDA540", VA = "0x181DDBB40")]
    public static void EarlyUpdate()
    {
        // Reimplemented token=0x06001960; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _instance?.EarlyUpdate();
    }

    [Token(Token = "0x6001961")]
    [Address(RVA = "0x4A82900", Offset = "0x4A81300", VA = "0x184A82900")]
    public static void LateUpdate()
    {
        // Reimplemented token=0x06001961; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        _instance?.LateUpdate();
    }

    [Token(Token = "0x6001962")]
    public static T GetFeature<T>()
        where T : class, IFeature
    {
        // Reimplemented token=0x06001962; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        return _instance?.GetFeature<T>();
    }

    [Token(Token = "0x6001963")]
    [Address(RVA = "0x4A82970", Offset = "0x4A81370", VA = "0x184A82970")]
    public static void RegisterCamera(CameraInfo cameraInfo)
    {
        // Reimplemented token=0x06001963; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        RenderStack current = _instance;
        if (current != null)
        {
            current.RegisterCamera(cameraInfo);
            NotifyChanged();
        }
    }

    [Token(Token = "0x6001964")]
    [Address(RVA = "0x4A829F0", Offset = "0x4A813F0", VA = "0x184A829F0")]
    public static void UnregisterCamera(CameraType cameraType)
    {
        // Reimplemented token=0x06001964; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        if (_instance?.UnregisterCamera(cameraType) == true)
        {
            NotifyChanged();
        }
    }

    [Token(Token = "0x6001965")]
    public static TImageEffect GetImageEffect<TImageEffect>(CameraType cameraType)
        where TImageEffect : class, IImageEffect
    {
        // Reimplemented token=0x06001965; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        return _instance?.GetImageEffect<TImageEffect>(cameraType);
    }

    [Token(Token = "0x6001966")]
    [Address(RVA = "0x4A82A80", Offset = "0x4A81480", VA = "0x184A82A80")]
    public static IImageEffect GetImageEffect(CameraType cameraType, Type imageEffectType)
    {
        // Reimplemented token=0x06001966; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        return _instance?.GetImageEffect(cameraType, imageEffectType);
    }

    [Token(Token = "0x6001967")]
    [Address(RVA = "0x4A82B30", Offset = "0x4A81530", VA = "0x184A82B30")]
    private static void NotifyChanged()
    {
        // Reimplemented token=0x06001967; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
        try
        {
            m_Changed?.Invoke();
        }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
    }
}
