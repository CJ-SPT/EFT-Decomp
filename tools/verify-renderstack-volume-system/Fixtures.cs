// Recording boundaries for orchestration checks. These fixtures do not recover
// Unity, profiler, RenderStack core, or the separate property/spatial/query algorithms.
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

namespace Unity.Mathematics
{
    public struct float3
    {
        public float x,
            y,
            z;

        public float3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static float3 operator -(float3 a, float3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
    }

    public static class math
    {
        public static float lengthsq(float3 p) => (p.x * p.x + p.y * p.y) + p.z * p.z;
    }
}

namespace UnityEngine
{
    public class Object
    {
        public bool Destroyed;
        public string name = "fixture";

        public static implicit operator bool(Object value) => value is not null && !value.Destroyed;

        public static bool operator ==(Object a, Object b)
        {
            if (a is null && b is null)
                return true;
            if (a is null)
                return b.Destroyed;
            if (b is null)
                return a.Destroyed;
            return ReferenceEquals(a, b);
        }

        public static bool operator !=(Object a, Object b) => !(a == b);

        public override bool Equals(object other) => this == other as Object;

        public override int GetHashCode() => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this);
    }

    public struct Vector3
    {
        public float x,
            y,
            z;

        public static implicit operator Unity.Mathematics.float3(Vector3 v) => new(v.x, v.y, v.z);
    }

    public sealed class Transform : Object
    {
        public Vector3 Position;
        public Vector3 position
        {
            get
            {
                Boundary.Hit("source.position");
                return Position;
            }
        }
    }
}

namespace Unity.Profiling
{
    public readonly struct ProfilerMarker
    {
        private readonly string name;

        public ProfilerMarker(string name)
        {
            this.name = name;
            Boundary.Hit("marker:" + name);
        }

        public AutoScope Auto()
        {
            Boundary.Hit("begin:" + name);
            return new AutoScope(name);
        }

        public readonly struct AutoScope : IDisposable
        {
            private readonly string name;

            public AutoScope(string name)
            {
                this.name = name;
            }

            public void Dispose() => Boundary.Hit("end:" + name);
        }
    }
}

namespace RenderStackStructure.Core
{
    public sealed class RenderStack
    {
        public RenderStackStructure.Volumes.RenderStackVolumeSystem Volumes;
        private Action cameras;
        public event Action CamerasChanged
        {
            add
            {
                Boundary.Hit("cameras.add");
                cameras += value;
            }
            remove
            {
                Boundary.Hit("cameras.remove");
                cameras -= value;
            }
        }

        public void ChangeCameras() => cameras?.Invoke();
    }
}

namespace RenderStackStructure.Volumes
{
    public class RenderStackVolume : UnityEngine.Object
    {
        public bool Global;
        public bool Local = true;
        public int Priority;
        public RenderStackVolumeSystem System;
        public virtual bool IsGlobal
        {
            get
            {
                Boundary.Hit("volume.global:" + name);
                return Global;
            }
        }
        public virtual bool IsLocal
        {
            get
            {
                Boundary.Hit("volume.local:" + name);
                return Local;
            }
        }
        public readonly List<RenderStackVolumeZone> Zones = new();
        private Action configuration,
            values;
        public event Action ConfigurationChanged
        {
            add
            {
                Boundary.Hit("config.add:" + name);
                configuration += value;
            }
            remove
            {
                Boundary.Hit("config.remove:" + name);
                configuration -= value;
            }
        }
        public event Action ValuesChanged
        {
            add
            {
                Boundary.Hit("values.add:" + name);
                values += value;
            }
            remove
            {
                Boundary.Hit("values.remove:" + name);
                values -= value;
            }
        }

        public void ChangeConfiguration() => configuration?.Invoke();

        public void ChangeValues() => values?.Invoke();

        public void Unregister()
        {
            Boundary.Hit("unregister:" + name);
            if (System != null)
            {
                System.Remove(this);
                System = null;
            }
        }
    }

    public sealed class RenderStackPlayerVolume : RenderStackVolume { }

    public sealed class RenderStackVolumeZone
    {
        public string Name = "zone";
        public RenderStackVolume Found;
        public RenderStackVolume Bound;

        public RenderStackVolume FindVolume()
        {
            Boundary.Hit("zone.find:" + Name);
            return Found;
        }

        public void BindTo(RenderStackVolume volume)
        {
            Boundary.Hit("zone.bind:" + Name);
            Bound = volume;
        }
    }

    public struct FixtureArray
    {
        public bool IsCreated;
        public int Length;
    }

    public sealed class VolumeSpatialData
    {
        public FixtureArray Volumes;
        public int ZoneCount;
        public uint Version;
        public int HitCount = 3;
        public bool Valid = true;

        public VolumeSpatialData() => Boundary.Hit("spatial.ctor");

        public void Invalidate()
        {
            Boundary.Hit("spatial.invalidate");
            Valid = false;
        }

        public void Build(IReadOnlyList<RenderStackVolume> volumes, VolumePropertySet.Range[] ranges)
        {
            Boundary.Hit("spatial.build");
            Volumes.IsCreated = true;
            Version++;
        }

        public void Rebuild()
        {
            Boundary.Hit("spatial.rebuild");
            Version++;
        }

        public int Find(Unity.Mathematics.float3 position)
        {
            Boundary.Hit("spatial.find");
            return HitCount;
        }

        public void Dispose() => Boundary.Hit("spatial.dispose");
    }

    public sealed class VolumeBlendQuery
    {
        public readonly object Blends = new();
        public bool PlayersChanged;
        public bool LastQueryZones;
        public int LastHitCount;
        public Unity.Mathematics.float3 LastPosition;

        public void Prepare(int volumeCount, int stateCount, int propertyCount, bool resetZones) =>
            Boundary.Hit($"query.prepare:{volumeCount}:{stateCount}:{propertyCount}:{resetZones}");

        public bool SetPlayers(IReadOnlyList<VolumePropertySet.PlayerRange> players)
        {
            Boundary.Hit("query.players");
            return PlayersChanged;
        }

        public void Resolve(
            VolumeSpatialData spatial,
            VolumePropertySet properties,
            Unity.Mathematics.float3 position,
            int hitCount,
            bool queryZones
        )
        {
            Boundary.Hit("query.resolve");
            LastPosition = position;
            LastHitCount = hitCount;
            LastQueryZones = queryZones;
        }

        public void Dispose() => Boundary.Hit("query.dispose");
    }

    public sealed class VolumePropertySet
    {
        public struct Range { }

        public struct PlayerRange { }

        private static int counter;
        public readonly int Id = ++counter;
        public bool IsEmpty;
        public bool Changed;
        public int StateCount = 2;
        public FixtureArray Data = new() { Length = 4 };
        public Range[] Ranges = Array.Empty<Range>();
        public IReadOnlyList<PlayerRange> Players = Array.Empty<PlayerRange>();

        public VolumePropertySet() => Boundary.Hit("properties.ctor");

        public void Build(IReadOnlyList<RenderStackVolume> volumes, Core.RenderStack stack) => Boundary.Hit("properties.build");

        public void SetVolumes(
            RenderStackVolume global,
            IReadOnlyList<RenderStackPlayerVolume> players,
            Core.RenderStack stack,
            Dictionary<Type, Type> errors
        ) => Boundary.Hit("properties.volumes");

        public void Bind(Core.RenderStack stack) => Boundary.Hit("properties.bind");

        public bool BaselineChanged()
        {
            Boundary.Hit("properties.baseline");
            return Changed;
        }

        public void Blend(object blends) => Boundary.Hit("properties.blend");

        public void Evaluate() => Boundary.Hit("properties.evaluate");

        public void Apply() => Boundary.Hit("properties.apply");

        public void Dispose() => Boundary.Hit("properties.dispose:" + Id);
    }
}
