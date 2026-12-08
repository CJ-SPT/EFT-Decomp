// Explicit engine/profile dependency boundaries for unchanged selected game sources.
// No Unity/client/native code executes; serialized data is supplied by the verifier.
using System;
using System.Collections.Generic;

internal static class Boundary
{
    public static readonly List<string> Calls = new();
    public static Action<UnityEngine.ScriptableObject> Constructor;

    public static void Reset()
    {
        Calls.Clear();
        Constructor = null;
    }
}

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName { get; set; }
    }

    public class Object
    {
        public bool Destroyed;

        public static implicit operator bool(Object value) => !ReferenceEquals(value, null) && !value.Destroyed;
    }

    public class ScriptableObject : Object
    {
        public ScriptableObject()
        {
            Boundary.Calls.Add("ScriptableObject.ctor");
            Boundary.Constructor?.Invoke(this);
        }
    }
}

namespace RenderStackStructure
{
    public abstract class AntialiasingSettings : UnityEngine.ScriptableObject { }

    public abstract class UpscalerSettings : UnityEngine.ScriptableObject { }
}

namespace RenderStackStructure.Core
{
    public class RenderOrderProfile : UnityEngine.ScriptableObject { }

    public class InjectionPoint : UnityEngine.ScriptableObject { }

    public interface IImageEffect { }

    public class ImageEffectContext { }
}

namespace RenderStackStructure.Data
{
    public abstract class FeatureProfileBase : UnityEngine.ScriptableObject { }

    public class CameraType : UnityEngine.ScriptableObject { }

    public class CameraPurpose { }

    public class CameraOutputSettings { }
}
