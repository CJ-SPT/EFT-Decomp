// Explicit external boundaries: feature/camera filtering, context, scriptable
// factory and registry arguments. No original engine/client/native code runs.
using System;
using System.Collections.Generic;
using RenderStackStructure.Data;

internal sealed record Invocation(string Op, object[] Args);

internal static class Boundary
{
    internal static readonly List<Invocation> Calls = new();
    internal static Action<Invocation> Hook;

    internal static void Record(string operation, params object[] args)
    {
        Invocation call = new(operation, args);
        Calls.Add(call);
        Hook?.Invoke(call);
    }

    internal static void Reset()
    {
        Calls.Clear();
        Hook = null;
    }
}

namespace UnityEngine
{
    public class ScriptableObject
    {
        public ScriptableObject()
        {
            Boundary.Record("ScriptableObject.ctor", this);
        }

        public static Func<Type, ScriptableObject> Factory = type => (ScriptableObject)Activator.CreateInstance(type, nonPublic: true);

        public static T CreateInstance<T>()
            where T : ScriptableObject
        {
            Boundary.Record("ScriptableObject.CreateInstance", typeof(T));
            return (T)Factory(typeof(T));
        }
    }

    public enum DepthTextureMode
    {
        None = 0,
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }
}

namespace RenderStackStructure.Data
{
    public class CameraType { }

    public class CameraInfo { }

    public class CameraPurpose
    {
        public string Name;
        public bool Valid = true;
        public Func<CameraType, bool> Predicate;

        public bool IsValid(CameraType type)
        {
            Boundary.Record("Purpose.IsValid", this, type);
            return Predicate?.Invoke(type) ?? Valid;
        }
    }
}

namespace RenderStackStructure.Core
{
    public class FeatureContext
    {
        public CameraType Type;
        public CameraType CameraType
        {
            get
            {
                Boundary.Record("Context.CameraType", this);
                return Type;
            }
        }
    }

    // Only the nongeneric host contract is used by the recovered FeatureSet.
    public interface IRenderStackObjectHost : IFeature
    {
        void Collect();
        void Flush();
    }
}
