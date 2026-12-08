// Scene, lifecycle, engine and volume-system boundaries only. Actual game sources are unchanged.
using System;
using System.Collections.Generic;

internal static class IntegrationBoundary
{
    internal static Func<Type, Array> Find = type => Array.CreateInstance(type, 0);
}

namespace UnityEngine
{
    public partial class Object
    {
        public static T[] FindObjectsByType<T>()
            where T : Object
        {
            Boundary.Hit("scene.find:" + typeof(T).Name);
            return (T[])IntegrationBoundary.Find(typeof(T));
        }

        public static T[] FindObjectsByType<T>(FindObjectsInactive inactive, FindObjectsSortMode sort)
            where T : Object
        {
            Boundary.Hit("scene.find:" + typeof(T).Name + ":" + inactive + ":" + sort);
            return (T[])IntegrationBoundary.Find(typeof(T));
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

    public enum FullScreenMode
    {
        ExclusiveFullScreen = 0,
        FullScreenWindow = 1,
        MaximizedWindow = 2,
        Windowed = 3,
    }

    public struct RefreshRate
    {
        public uint numerator,
            denominator;
    }

    public partial class Component
    {
        public GameObject gameObject = new();
    }

    public class MonoBehaviour : Component
    {
        public bool enabled = true;
    }

    public sealed partial class Camera
    {
        public int pixelWidth = 640,
            pixelHeight = 480;
    }

    public class GameObject : Object
    {
        public bool activeInHierarchy = true;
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

namespace RenderStackStructure.Volumes
{
    public class RenderStackVolume : UnityEngine.MonoBehaviour
    {
        public readonly string Name;
        public RenderStackVolumeSystem LastSystem;

        public RenderStackVolume(string name)
        {
            Name = name;
        }

        public void Register(RenderStackVolumeSystem system)
        {
            Boundary.Hit("volume.register:" + Name);
            LastSystem = system;
        }
    }
}
