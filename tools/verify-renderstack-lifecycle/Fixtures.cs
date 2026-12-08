// Explicit engine, scene, volume and root-stack recording boundaries. No native execution.
using System;
using System.Collections.Generic;
using RenderStackStructure.Data;
using RenderStackStructure.Volumes;

internal static class Boundary
{
    internal static readonly List<string> Calls = new();
    internal static Action<string> Hook;
    internal static RenderStackVolume[] Scene = Array.Empty<RenderStackVolume>();
    internal static RenderStackStructure.Core.RenderStack LastConstructed;

    internal static void Hit(string operation)
    {
        Calls.Add(operation);
        Hook?.Invoke(operation);
    }

    internal static void Reset()
    {
        Calls.Clear();
        Hook = null;
        Scene = Array.Empty<RenderStackVolume>();
        LastConstructed = null;
        UnityEngine.Debug.Errors.Clear();
    }
}

namespace UnityEngine
{
    public class Object
    {
        public bool Alive = true;

        public static implicit operator bool(Object value) => value is not null && value.Alive;

        public static T[] FindObjectsByType<T>(FindObjectsInactive inactive, FindObjectsSortMode sort)
            where T : Object
        {
            Boundary.Hit("scene.find:" + inactive + ":" + sort);
            return (T[])(object)Boundary.Scene;
        }
    }

    public class MonoBehaviour : Object { }

    public class ScriptableObject : Object { }

    public class Camera : Object
    {
        public int pixelWidth;
        public int pixelHeight;
    }

    public struct Vector2Int
    {
        public int x,
            y;

        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

    public enum FindObjectsInactive
    {
        Exclude = 0,
        Include = 1,
    }

    public enum FindObjectsSortMode
    {
        None = 0,
        InstanceID = 1,
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName;
    }

    public static class Debug
    {
        public static readonly List<Exception> Errors = new();

        public static void LogException(Exception error)
        {
            Errors.Add(error);
            Boundary.Hit("debug.exception");
        }
    }
}

namespace RenderStackStructure
{
    public interface IUpscaler { }

    public class AntialiasingSettings { }

    public class UpscalerSettings { }
}

namespace RenderStackStructure.Data
{
    public class Profile : UnityEngine.ScriptableObject { }
}

namespace RenderStackStructure.Volumes
{
    public class RenderStackVolume : UnityEngine.MonoBehaviour
    {
        public string Name;

        public RenderStackVolume(string name)
        {
            Name = name;
        }

        public void Register(RenderStackVolumeSystem system)
        {
            LastSystem = system;
            Boundary.Hit("volume.register:" + Name);
        }

        public RenderStackVolumeSystem LastSystem;
    }

    public class RenderStackVolumeSystem
    {
        public void Update() => Boundary.Hit("volume.update");
    }
}

namespace RenderStackStructure.Core
{
    public interface IFeature { }

    public interface IImageEffect { }

    public class CameraRenderer { }

    public sealed class RenderStack
    {
        public readonly Profile Profile;
        public RenderStackVolumeSystem VolumeSystem;
        public CameraRenderer Renderer;
        public object Feature;
        public IImageEffect Effect;
        public bool UnregisterResult;
        public CameraType LastType;
        public CameraInfo LastCameraInfo;
        public Type LastEffectType;
        public AntialiasingSettings LastAntialiasing;
        public UpscalerSettings LastUpscaler;
        public bool LastTaa,
            LastDlss;
        public int Disposals;

        public RenderStack(Profile profile, RenderStackVolumeSystem system)
        {
            Boundary.LastConstructed = this;
            Profile = profile;
            VolumeSystem = system;
            Boundary.Hit("stack.ctor");
        }

        public void Dispose()
        {
            Disposals++;
            Boundary.Hit("stack.dispose");
        }

        internal void SubscribeCameraEvents() => Boundary.Hit("stack.subscribe");

        internal void UnsubscribeCameraEvents() => Boundary.Hit("stack.unsubscribe");

        public void EarlyUpdate() => Boundary.Hit("stack.early");

        public void LateUpdate() => Boundary.Hit("stack.late");

        public CameraRenderer FindRenderer(CameraType type)
        {
            LastType = type;
            Boundary.Hit("stack.find");
            return Renderer;
        }

        public void RegisterCamera(CameraInfo info)
        {
            LastCameraInfo = info;
            Boundary.Hit("stack.register");
        }

        public bool UnregisterCamera(CameraType type)
        {
            LastType = type;
            Boundary.Hit("stack.unregister");
            return UnregisterResult;
        }

        public T GetFeature<T>()
            where T : class, IFeature
        {
            Boundary.Hit("stack.feature");
            return Feature as T;
        }

        public T GetImageEffect<T>(CameraType type)
            where T : class, IImageEffect
        {
            LastType = type;
            Boundary.Hit("stack.effect.generic");
            return (T)Effect;
        }

        public IImageEffect GetImageEffect(CameraType type, Type effectType)
        {
            LastType = type;
            LastEffectType = effectType;
            Boundary.Hit("stack.effect");
            return Effect;
        }

        public void SetAntialiasing(AntialiasingSettings settings)
        {
            LastAntialiasing = settings;
            Boundary.Hit("stack.aa");
        }

        public void SetUpscaler(UpscalerSettings settings)
        {
            LastUpscaler = settings;
            Boundary.Hit("stack.up");
        }

        public void SetAntialiasingForTargetCamera(CameraType type, AntialiasingSettings settings)
        {
            LastType = type;
            LastAntialiasing = settings;
            Boundary.Hit("stack.aa.target");
        }

        public void SetUpscalerForTargetCamera(CameraType type, UpscalerSettings settings)
        {
            LastType = type;
            LastUpscaler = settings;
            Boundary.Hit("stack.up.target");
        }

        public void SetTemporalShaderKeywordsForTargetCamera(CameraType type, bool taa, bool dlss)
        {
            LastType = type;
            LastTaa = taa;
            LastDlss = dlss;
            Boundary.Hit("stack.temporal");
        }
    }
}
