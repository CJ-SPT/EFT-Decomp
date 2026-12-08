// Explicit Unity/runtime-instance boundaries. No engine, client, GPU or original native code executes.
using System;
using System.Collections.Generic;

internal static class Boundary
{
    internal static readonly List<string> Calls = new();
    internal static Action<string> Callback;

    internal static void Hit(string call)
    {
        Calls.Add(call);
        Callback?.Invoke(call);
    }

    internal static void Reset()
    {
        Calls.Clear();
        Callback = null;
    }
}

namespace UnityEngine
{
    public class Object
    {
        public static Func<Type, Array> Find = _ => Array.Empty<Object>();

        public static T[] FindObjectsByType<T>()
            where T : Object
        {
            Boundary.Hit("find:" + typeof(T).Name);
            return (T[])Find(typeof(T));
        }
    }

    public class Component : Object
    {
        public GameObject GameObject = new();
        public GameObject gameObject
        {
            get
            {
                Boundary.Hit("gameObject");
                return GameObject;
            }
        }
    }

    public class Behaviour : Component
    {
        public bool Enabled = true;
        public bool enabled
        {
            get
            {
                Boundary.Hit("enabled");
                return Enabled;
            }
        }
    }

    public class MonoBehaviour : Behaviour { }

    public class GameObject : Object
    {
        public bool Active = true;
        public bool activeInHierarchy
        {
            get
            {
                Boundary.Hit("activeInHierarchy");
                return Active;
            }
        }
    }

    public enum FullScreenMode
    {
        ExclusiveFullScreen = 0,
        FullScreenWindow = 1,
        MaximizedWindow = 2,
        Windowed = 3,
    }

    public struct RefreshRate
    {
        public uint numerator;
        public uint denominator;
    }
}

namespace RenderStackStructure.Core
{
    // Signature-only dependencies of unchanged IFeature declarations.
    public interface IFeatureSet { }

    public interface ICameraRegistry { }

    public interface IFeatureRenderer { }

    public sealed class FeatureContext { }

    public sealed class RenderStack
    {
        public readonly string Name;
        private Action changed;

        public RenderStack(string name)
        {
            Name = name;
        }

        public event Action CamerasChanged
        {
            add
            {
                Boundary.Hit("stack.add:" + Name);
                changed += value;
            }
            remove
            {
                Boundary.Hit("stack.remove:" + Name);
                changed -= value;
            }
        }
        public int CameraSubscribers => changed?.GetInvocationList().Length ?? 0;

        public void RaiseCamerasChanged() => changed?.Invoke();
    }

    public static class RenderStackInstance
    {
        private static RenderStack instance;
        private static Action changed;
        public static Func<Type, object> Feature = _ => null;
        public static RenderStack Instance
        {
            get
            {
                Boundary.Hit("instance");
                return instance;
            }
        }
        public static event Action Changed
        {
            add
            {
                Boundary.Hit("instance.add");
                changed += value;
            }
            remove
            {
                Boundary.Hit("instance.remove");
                changed -= value;
            }
        }

        public static T GetFeature<T>()
            where T : class, IFeature
        {
            Boundary.Hit("feature:" + typeof(T).Name);
            return (T)Feature(typeof(T));
        }

        // Controlled direct dispatch exposes observer callback failures; the real instance notification catch is outside this focused boundary.
        public static void Publish(RenderStack value)
        {
            instance = value;
        }

        public static void RaiseChanged() => changed?.Invoke();

        public static int Subscribers => changed?.GetInvocationList().Length ?? 0;

        public static void Reset()
        {
            instance = null;
            changed = null;
            Feature = _ => null;
            Boundary.Reset();
        }
    }
}
