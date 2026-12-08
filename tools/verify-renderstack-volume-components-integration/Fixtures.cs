// Remaining property, scene-discovery, registry and system boundaries. All four volume sources compile unchanged.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public partial class Object
    {
        public static Array Found = Array.Empty<RenderStackStructure.Volumes.RenderStackVolume>();

        public static T[] FindObjectsByType<T>(FindObjectsInactive inactive, FindObjectsSortMode sort) => (T[])Found;
    }

    public sealed class SerializeReference : Attribute { }

    public sealed class DefaultExecutionOrder : Attribute
    {
        public DefaultExecutionOrder(int order) { }
    }

    public enum FindObjectsInactive
    {
        Exclude,
        Include,
    }

    public enum FindObjectsSortMode
    {
        None,
        InstanceID,
    }
}

namespace UnityEngine.Animations
{
    public sealed class NotKeyableAttribute : Attribute { }
}

namespace RenderStackStructure.Core
{
    public static class RenderStackInstance
    {
        public static RenderStackStructure.Volumes.RenderStackVolumeSystem VolumeSystem;
    }
}

namespace RenderStackStructure.Volumes
{
    public abstract class RenderStackVolumeProperty
    {
        public abstract bool Lerp(RenderStackVolumeProperty start, RenderStackVolumeProperty end, float t);
    }

    public sealed class RenderStackVolumeSystem
    {
        public readonly List<RenderStackVolume> Volumes = new();
        public Action<RenderStackVolume> Adding,
            Removing;

        public void Add(RenderStackVolume volume)
        {
            Probe.Log.Add("systemAdd");
            Adding?.Invoke(volume);
            Volumes.Add(volume);
        }

        public void Remove(RenderStackVolume volume)
        {
            Probe.Log.Add("systemRemove");
            Removing?.Invoke(volume);
            Volumes.Remove(volume);
        }
    }
}
