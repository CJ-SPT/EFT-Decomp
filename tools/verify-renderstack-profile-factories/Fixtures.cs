// Explicit Unity factory/serialization and game-interface/context boundaries.
// The actual five profile/data sources execute unchanged; no Unity/native code runs.
using System;
using System.Collections.Generic;

internal static class Boundary
{
    public static readonly List<string> Calls = new();
    public static Action<UnityEngine.ScriptableObject> Constructor;
}

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    public interface ISerializationCallbackReceiver
    {
        void OnBeforeSerialize();
        void OnAfterDeserialize();
    }

    public class ScriptableObject
    {
        public ScriptableObject()
        {
            Boundary.Calls.Add("ScriptableObject.ctor");
            Boundary.Constructor?.Invoke(this);
        }

        public static T CreateInstance<T>()
            where T : ScriptableObject => (T)Activator.CreateInstance(typeof(T), nonPublic: true);
    }
}

namespace RenderStackStructure.Core
{
    public interface IFeature { }

    public interface IImageEffect { }

    public class ImageEffectContext { }
}

namespace RenderStackStructure.Data
{
    public class CameraPurpose { }
}
