// Explicit external engine, base volume and geometry boundaries; no original dependency implementation is claimed.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public sealed class ExecuteAlways : Attribute { }

    public sealed class DisallowMultipleComponent : Attribute { }

    public sealed class AddComponentMenu : Attribute
    {
        public AddComponentMenu(string menuName) { }
    }

    public sealed class SerializeField : Attribute { }

    public sealed class MinAttribute : Attribute
    {
        public MinAttribute(float min) { }
    }

    public sealed class RangeAttribute : Attribute
    {
        public RangeAttribute(float min, float max) { }
    }

    public class Object
    {
        public bool NativeAlive = true;
        public Func<string> NameRead;
        public string name
        {
            get
            {
                Probe.Log.Add("name");
                return NameRead?.Invoke() ?? "fixture";
            }
        }

        public static implicit operator bool(Object value) => value is not null && value.NativeAlive;
    }

    public class GameObject : Object
    {
        public RenderStackStructure.Volumes.RenderStackVolume Volume;
        public Func<RenderStackStructure.Volumes.RenderStackVolume> Lookup;

        public bool TryGetComponent<T>(out T component)
            where T : class
        {
            Probe.Log.Add("lookup");
            component = (Lookup is null ? Volume : Lookup()) as T;
            return component is not null;
        }
    }

    public class Component : Object
    {
        public GameObject GameObject = new();
        public Transform Transform;
        public Func<Transform> TransformRead;
        public Func<GameObject> GameObjectRead;
        public Array Children = Array.Empty<RenderStackStructure.Volumes.RenderStackVolumeZone>();
        public GameObject gameObject
        {
            get
            {
                Probe.Log.Add("gameObject");
                return GameObjectRead?.Invoke() ?? GameObject;
            }
        }
        public Transform transform
        {
            get
            {
                Probe.Log.Add("transform");
                return TransformRead is null ? Transform : TransformRead();
            }
        }

        public T[] GetComponentsInChildren<T>()
        {
            Probe.Log.Add("children");
            return (T[])Children;
        }
    }

    public class Behaviour : Component
    {
        public bool Active = true;
        public Func<bool> ActiveRead;
        public bool isActiveAndEnabled
        {
            get
            {
                Probe.Log.Add("active");
                return ActiveRead?.Invoke() ?? Active;
            }
        }
    }

    public class MonoBehaviour : Behaviour
    {
        public static Action<MonoBehaviour> Constructed;

        public MonoBehaviour()
        {
            Constructed?.Invoke(this);
        }
    }

    public class Transform : Component
    {
        public Transform Parent;
        public Func<Transform> ParentRead;
        public Func<Matrix4x4> LocalRead;
        public Func<Matrix4x4> WorldRead;
        public Matrix4x4 Local = new(11);
        public Matrix4x4 World = new(22);
        public Transform parent
        {
            get
            {
                Probe.Log.Add("parent");
                return ParentRead?.Invoke() ?? Parent;
            }
        }
        public Matrix4x4 localToWorldMatrix
        {
            get
            {
                Probe.Log.Add("local");
                return LocalRead?.Invoke() ?? Local;
            }
        }
        public Matrix4x4 worldToLocalMatrix
        {
            get
            {
                Probe.Log.Add("world");
                return WorldRead?.Invoke() ?? World;
            }
        }
    }

    public readonly struct Matrix4x4
    {
        public readonly int Marker;

        public Matrix4x4(int marker)
        {
            Marker = marker;
        }
    }

    public struct Vector4
    {
        public float x,
            y,
            z,
            w;

        public Vector4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static Vector4 one => new(1, 1, 1, 1);
        public float this[int index]
        {
            get =>
                index switch
                {
                    0 => x,
                    1 => y,
                    2 => z,
                    3 => w,
                    _ => throw new IndexOutOfRangeException(),
                };
            set
            {
                switch (index)
                {
                    case 0:
                        x = value;
                        break;
                    case 1:
                        y = value;
                        break;
                    case 2:
                        z = value;
                        break;
                    case 3:
                        w = value;
                        break;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }
        }
    }

    public static class Mathf
    {
        public static float Clamp01(float value) =>
            value < 0 ? 0
            : value > 1 ? 1
            : value;

        public static float Max(float a, float b) => a > b ? a : b;
    }
}

namespace Unity.Mathematics
{
    public readonly struct float4x4
    {
        public readonly int Marker;

        private float4x4(int marker)
        {
            Marker = marker;
        }

        public static implicit operator float4x4(UnityEngine.Matrix4x4 value) => new(value.Marker);
    }

    public readonly struct float4
    {
        public readonly float x,
            y,
            z,
            w;

        public float4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static implicit operator float4(UnityEngine.Vector4 value) => new(value.x, value.y, value.z, value.w);
    }
}

namespace RenderStackStructure.Volumes
{
    public class RenderStackVolume : UnityEngine.MonoBehaviour
    {
        public static new Action<RenderStackVolume> Constructed;
        public bool Local = true;
        public Func<bool> LocalRead;
        public virtual bool IsLocal
        {
            get
            {
                Probe.Log.Add("localVolume");
                return LocalRead?.Invoke() ?? Local;
            }
        }
        public virtual bool IsGlobal => false;
        public readonly List<RenderStackVolumeZone> Zones = new();
        public Action<RenderStackVolumeZone> Added;
        public Action<RenderStackVolumeZone> Removed;

        public RenderStackVolume()
        {
            Constructed?.Invoke(this);
        }

        internal void Add(RenderStackVolumeZone zone)
        {
            Probe.Log.Add("add");
            Zones.Add(zone);
            Added?.Invoke(zone);
        }

        internal void Remove(RenderStackVolumeZone zone)
        {
            Probe.Log.Add("remove");
            Zones.Remove(zone);
            Removed?.Invoke(zone);
        }
    }

    public static class VolumeZoneGeometry
    {
        public enum Error
        {
            None,
            Invalid,
        }

        public readonly record struct Data(int Serial, float Distance, Unity.Mathematics.float4 Bottom, Unity.Mathematics.float4 Top);

        public static bool Success = true;
        public static int Serial;
        public static Action Creating;
        public static Func<Error, string> MessageRead;
        public static Unity.Mathematics.float4x4 LastLocal,
            LastWorld;

        public static bool TryCreate(
            Unity.Mathematics.float4x4 localToWorld,
            Unity.Mathematics.float4x4 worldToLocal,
            float blendDistance,
            Unity.Mathematics.float4 bottomOpacity,
            Unity.Mathematics.float4 topOpacity,
            out Data data,
            out Error error
        )
        {
            Probe.Log.Add("create");
            LastLocal = localToWorld;
            LastWorld = worldToLocal;
            Creating?.Invoke();
            data = new(++Serial, blendDistance, bottomOpacity, topOpacity);
            error = Success ? Error.None : Error.Invalid;
            return Success;
        }

        public static string Message(Error error)
        {
            Probe.Log.Add("message");
            return MessageRead?.Invoke(error) ?? "invalid geometry";
        }

        public static void Reset()
        {
            Success = true;
            Serial = 0;
            Creating = null;
            MessageRead = null;
        }
    }
}

internal static class Probe
{
    internal static readonly List<string> Log = new();
}
