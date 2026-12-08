using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.Volumes;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

internal static class Program
{
    private static int checks;
    private static readonly Dictionary<int, (VolumeZoneGeometry.Data Data, VolumeZoneGeometry.Error Error)> Responses = new();
    private static readonly List<(float4x4 Local, float4x4 Inverse, float Blend, float4 Bottom, float4 Top)> GeometryInputs = new();

    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition)
            throw new Exception(label);
    }

    private static void Bits(float actual, float expected, string label)
    {
        Check(BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected), label);
    }

    private static void Vec(float3 actual, float3 expected, string label)
    {
        Bits(actual.x, expected.x, label + " x");
        Bits(actual.y, expected.y, label + " y");
        Bits(actual.z, expected.z, label + " z");
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (TargetInvocationException e) when (e.InnerException is T)
        {
            checks++;
            return (T)e.InnerException;
        }
        catch (T e)
        {
            checks++;
            return e;
        }
        throw new Exception(label);
    }

    private static object Get(object value, string field) =>
        value.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value);

    private static void Set(object value, string field, object data) =>
        value.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(value, data);

    private static object Call(string name, object instance, params object[] args)
    {
        try
        {
            return typeof(VolumeSpatialData)
                .GetMethod(name, BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(instance, args);
        }
        catch (TargetInvocationException e)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static float4x4 Matrix(float tag) =>
        new()
        {
            c0 = new float4(1f),
            c1 = new float4(2f),
            c2 = new float4(3f),
            c3 = new float4(tag, tag + 1, tag + 2, tag + 3),
        };

    private static VolumeZoneGeometry.Data Data(int tag, float3 min, float3 max, byte opaque = 1) =>
        new(Matrix(-tag), min, max, new float3(tag, tag + 1, tag + 2), tag * 7, tag * 0.25f, new float4(tag), new float4(tag + 1), opaque);

    private static RenderStackVolumeZone Zone(int tag)
    {
        var zone = new RenderStackVolumeZone
        {
            name = "zone" + tag,
            transform = new Transform
            {
                name = "transform" + tag,
                LocalToWorld = Matrix(tag),
                WorldToLocal = Matrix(-tag),
            },
            BlendDistance = tag * 0.1f,
        };
        Responses[tag] = (Data(tag, new float3(tag * 10), new float3(tag * 10 + 5)), VolumeZoneGeometry.Error.None);
        return zone;
    }

    private static RenderStackVolume Volume(params RenderStackVolumeZone[] zones) => new() { Zones = zones, Priority = 73 };

    private static VolumePropertySet.Range[] Ranges(int count) =>
        Enumerable.Range(0, count).Select(i => new VolumePropertySet.Range(i * 5 - 1, i + 2)).ToArray();

    private static void Reset()
    {
        Fixture.Reset();
        Responses.Clear();
        GeometryInputs.Clear();
        VolumeZoneGeometry.Create = (
            float4x4 local,
            float4x4 inverse,
            float blend,
            float4 bottom,
            float4 top,
            out VolumeZoneGeometry.Data data,
            out VolumeZoneGeometry.Error error
        ) =>
        {
            GeometryInputs.Add((local, inverse, blend, bottom, top));
            var result = Responses[(int)local.c3.x];
            data = result.Data;
            error = result.Error;
            return error == VolumeZoneGeometry.Error.None;
        };
    }

    private static void BuildAndUpdates()
    {
        Reset();
        var first = Zone(1);
        var second = Zone(2);
        var ignored = Zone(3);
        first.BottomOpacity = new Vector4(0.25f, 0.5f, 0.75f, 1f);
        second.TopOpacity = new Vector4(0.75f);
        var global = Volume(ignored);
        global.Local = () => false;
        var local = Volume(first, second);
        var value = new VolumeSpatialData();
        Check(value.Version == 0 && value.ZoneCount == 0, "constructor state");
        Check(!value.Contains(first), "empty lookup");
        Throws<ArgumentNullException>(() => value.Contains(null), "null lookup delegates to Dictionary");
        Throws<NullReferenceException>(
            () =>
            {
                var unused = value.Hits;
            },
            "hits require search allocation"
        );
        value.Build(new[] { global, local }, Ranges(2));
        Check(value.Version == 1 && value.ZoneCount == 2 && (bool)Get(value, "_valid"), "successful build commits valid/version");
        Check(!value.Contains(ignored) && value.Contains(first) && value.Contains(second), "only local zones registered");
        Check(first.BlendSubscriptions == 1 && first.GeometrySubscriptions == 1 && second.BlendSubscriptions == 1, "events wired once");
        var volumes = value.Volumes;
        var zones = value.Zones;
        Check(volumes.Length == 2 && zones.Length == 2, "exact array lengths");
        Check(
            volumes[0].PropertyStart == -1
                && volumes[0].PropertyCount == 2
                && volumes[0].ZoneStart == 0
                && volumes[0].ZoneCount == 0
                && volumes[0].Priority == 73,
            "global volume record retains range/priority"
        );
        Check(
            volumes[1].PropertyStart == 4 && volumes[1].PropertyCount == 3 && volumes[1].ZoneStart == 0 && volumes[1].ZoneCount == 2,
            "local volume zone range"
        );
        Check(
            zones[0].VolumeIndex == 1 && zones[0].ZoneIndex == 0 && zones[1].VolumeIndex == 1 && zones[1].ZoneIndex == 1,
            "zone source indices preserved"
        );
        Bits(zones[0].WorldToLocal.c3.x, -1f, "geometry inverse data copied");
        Vec(zones[1].Scale, new float3(2, 3, 4), "geometry scale copied");
        Bits(zones[1].WorldVolume, 14f, "geometry volume copied");
        Bits(zones[1].InvBlendDistanceSq, 0.5f, "geometry inverse blend copied");
        Check(GeometryInputs.Count == 2, "one geometry call per local zone");
        Bits(GeometryInputs[0].Local.c3.x, 1f, "local matrix forwarded");
        Bits(GeometryInputs[0].Inverse.c3.x, -1f, "inverse forwarded");
        Bits(GeometryInputs[0].Blend, 0.1f, "blend forwarded");
        Bits(GeometryInputs[0].Bottom.z, 0.75f, "bottom forwarded");
        Bits(GeometryInputs[1].Top.w, 0.75f, "top forwarded");
        int scheduled = Fixture.Calls.IndexOf("job.schedule:64"),
            completed = Fixture.Calls.IndexOf("job.complete"),
            error = Fixture.Calls.IndexOf("job.run:FindErrorJob"),
            bounds = Fixture.Calls.IndexOf("job.run:BuildBoundsJob"),
            published = Fixture.Calls.IndexOf("search.setAll:2");
        Check(
            scheduled >= 0 && scheduled < completed && completed < error && error < bounds && bounds < published,
            "schedule/complete/error/bounds/publication ordering"
        );
        Check(
            Fixture.Calls.IndexOf("transform.local:transform1") < Fixture.Calls.IndexOf("transform.inverse:transform1"),
            "matrix property evaluation order"
        );
        Check(value.Find(new float3(12)) == 1 && value.Hits[0] == 1, "spatial search receives aggregate local bounds");
        Check(value.Find(new float3(-100)) == 0, "empty global volume does not match");
        var old = zones[0];
        uint version = value.Version;
        first.BottomOpacity = new Vector4(0.33f);
        first.TopOpacity = new Vector4(1);
        first.BlendDistance = 99;
        first.RaiseBlend();
        Check(value.Version == version + 1, "blend update increments version");
        var changed = value.Zones[0];
        Bits(changed.BottomOpacity.x, 0.33f, "blend copies bottom");
        Check(changed.AllOpaque == 0, "blend recomputes opaque flag");
        Bits(changed.WorldVolume, old.WorldVolume, "blend retains volume");
        Bits(changed.WorldToLocal.c3.x, old.WorldToLocal.c3.x, "blend retains geometry");
        var blend = (NativeArray<float>)Get(value, "_blendDistances");
        Bits(blend[0], 0.1f, "blend callback does not rewrite geometric blend distance");
        var moved = Data(9, new float3(-10), new float3(-5), 37);
        version = value.Version;
        first.RaiseGeometry(moved);
        Check(value.Version == version + 1, "geometry update increments version");
        changed = value.Zones[0];
        Check(
            changed.VolumeIndex == 1 && changed.ZoneIndex == 0 && changed.AllOpaque == 37,
            "geometry callback preserves indices and trusts supplied opaque byte"
        );
        Bits(changed.BottomOpacity.x, 9f, "geometry uses supplied bottom");
        Bits(changed.TopOpacity.w, 10f, "geometry uses supplied top");
        Bits(blend[0], 99f, "geometry updates blend distance");
        Vec(value.ZoneBounds[0].Min, new float3(-10), "zone AABB updated");
        Check(value.Find(new float3(-7)) == 1, "geometry callback updates parent search bounds");
        version = value.Version;
        Fixture.Fail = x => x == "search.set:1";
        var partial = Data(11, new float3(-20), new float3(-15));
        Throws<ApplicationException>(() => first.RaiseGeometry(partial), "search update failure");
        Fixture.Fail = null;
        Check(value.Version == version, "failed search update does not commit version");
        Bits(value.Zones[0].WorldVolume, 77f, "failed search update retains earlier zone write");
        Vec(value.ZoneBounds[0].Min, new float3(-20), "failed search update retains zone bounds");
        var volumeBounds = (NativeArray<FastBoundingSearch.Aabb>)Get(value, "_volumeBounds");
        Vec(volumeBounds[1].Min, new float3(-20), "volume aggregate written before search failure");
        value.Invalidate();
        version = value.Version;
        first.RaiseBlend();
        first.RaiseGeometry(moved);
        Check(value.Version == version, "invalid state ignores callbacks");
        Call("UpdateBlend", value, (object)null);
        Call("UpdateZone", value, null, moved);
        Check(value.Contains(first), "invalidation retains lookup");
        Responses[1] = (moved, VolumeZoneGeometry.Error.None);
        value.Rebuild();
        Check(value.Version == version + 1 && !(bool)Get(value, "_valid"), "Rebuild increments version without restoring valid flag");
        Set(value, "_valid", true);
        Set(value, "Version__BackingField", uint.MaxValue);
        first.RaiseBlend();
        Check(value.Version == 0, "version increment wraps uint");
        value.Dispose();
        Check(
            value.ZoneCount == 0 && !value.Contains(first) && first.BlendSubscriptions == 0 && second.GeometrySubscriptions == 0,
            "dispose clears lookup and handlers"
        );
        Check(!value.Volumes.IsCreated && !value.Zones.IsCreated && !value.ZoneBounds.IsCreated, "dispose clears created arrays");
        Check(
            ((Transform[])Get(value, "_transformBuffer")).Length == 0 && Get(value, "_volumeSearch") == null,
            "dispose releases search and transform buffer"
        );
        value.Dispose();
        Check(value.ZoneCount == 0, "repeated dispose safe");
    }

    private sealed class ThrowingVolumes : IReadOnlyList<RenderStackVolume>
    {
        internal bool Disposed;
        public int Count => 1;
        public RenderStackVolume this[int index] => throw new ApplicationException("index");

        public IEnumerator<RenderStackVolume> GetEnumerator() => new Enumerator(this);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private sealed class Enumerator : IEnumerator<RenderStackVolume>
        {
            private readonly ThrowingVolumes owner;

            internal Enumerator(ThrowingVolumes value)
            {
                owner = value;
            }

            public RenderStackVolume Current => throw new ApplicationException("current");
            object IEnumerator.Current => Current;

            public bool MoveNext() => throw new ApplicationException("enumeration");

            public void Reset() => throw new NotSupportedException();

            public void Dispose()
            {
                owner.Disposed = true;
            }
        }
    }

    private static void FailuresAndResize()
    {
        Reset();
        var value = new VolumeSpatialData();
        var first = Zone(1);
        value.Build(new[] { Volume(first) }, Ranges(1));
        uint version = value.Version;
        var throwing = new ThrowingVolumes();
        Throws<ApplicationException>(() => value.Build(throwing, Ranges(1)), "enumeration failure");
        Check(
            throwing.Disposed
                && value.ZoneCount == 0
                && first.BlendSubscriptions == 0
                && value.Version == version
                && !(bool)Get(value, "_valid"),
            "failed enumeration disposes enumerator after clearing old state"
        );
        var duplicate = Volume(first, first);
        Throws<ArgumentException>(() => value.Build(new[] { duplicate }, Ranges(1)), "duplicate zone failure");
        Check(
            value.ZoneCount == 2 && value.Contains(first) && first.BlendSubscriptions == 1 && value.Version == version,
            "duplicate failure retains list insertion before dictionary failure"
        );
        value.Dispose();
        Check(first.BlendSubscriptions == 0 && first.GeometrySubscriptions == 0, "cleanup removes partial duplicate subscriptions");
        first = Zone(1);
        var second = Zone(2);
        Responses[1] = (default, VolumeZoneGeometry.Error.ShearedTransform);
        Responses[2] = (default, VolumeZoneGeometry.Error.DegenerateTransform);
        value = new VolumeSpatialData();
        var error = Throws<InvalidOperationException>(() => value.Build(new[] { Volume(first, second) }, Ranges(1)), "invalid geometry");
        Check(
            error.Message == "Volume zone zone1 has a sheared transform" && value.Version == 0 && !(bool)Get(value, "_valid"),
            "lowest zone error chosen and build stays invalid"
        );
        Check(value.ZoneCount == 2 && first.BlendSubscriptions == 1, "failed preparation retains registered zones for cleanup");
        value.Dispose();
        Responses[1] = (Data(1, new float3(1), new float3(2)), VolumeZoneGeometry.Error.None);
        Responses[2] = (Data(2, new float3(3), new float3(4)), VolumeZoneGeometry.Error.None);
        first = Zone(1);
        value = new VolumeSpatialData();
        value.Build(new[] { Volume(first) }, Ranges(1));
        object buffer = value.Volumes.StorageIdentity,
            zoneBuffer = value.Zones.StorageIdentity,
            search = Get(value, "_volumeSearch");
        Fixture.Calls.Clear();
        value.Build(new[] { Volume(first) }, Ranges(1));
        Check(
            ReferenceEquals(value.Volumes.StorageIdentity, buffer) && ReferenceEquals(value.Zones.StorageIdentity, zoneBuffer),
            "same lengths retain native buffer allocations"
        );
        Check(
            !Fixture.Calls.Any(x => x.StartsWith("allocate:")) && ReferenceEquals(Get(value, "_volumeSearch"), search),
            "same size rebuild reuses arrays and search"
        );
        var many = Enumerable.Range(1, 65).Select(Zone).ToArray();
        Fixture.Calls.Clear();
        value.Build(new[] { Volume(many) }, Ranges(1));
        Check(
            Fixture.Calls.Contains("transforms.dispose") && Fixture.Calls.Contains("transforms.create:65"),
            "transform capacity grows with disposal"
        );
        Check(value.ZoneCount == 65 && value.Zones.Length == 65, "zone buffers grow exactly");
        Check(((Transform[])Get(value, "_transformBuffer")).Length == 65, "transform buffer exact count");
        Fixture.Calls.Clear();
        value.Build(new[] { Volume(first) }, Ranges(1));
        Check(
            !Fixture.Calls.Contains("transforms.dispose") && !Fixture.Calls.Any(x => x.StartsWith("transforms.create:")),
            "transform native capacity retained on shrink"
        );
        Check(
            ((Transform[])Get(value, "_transformBuffer")).Length == 1 && ((List<RenderStackVolumeZone>)Get(value, "_zones")).Capacity >= 65,
            "managed buffer shrinks while list capacity remains"
        );
        Fixture.Fail = x => x == "search.dispose";
        Throws<ApplicationException>(value.Dispose, "search disposal failure");
        Fixture.Fail = null;
        Check(
            !(bool)Get(value, "_valid") && value.ZoneCount == 0 && value.Volumes.IsCreated && Get(value, "_volumeSearch") != null,
            "dispose failure preserves later resources"
        );
        value.Dispose();
        value = new VolumeSpatialData();
        first = Zone(1);
        first.Destroyed = true;
        value.Build(new[] { Volume(first) }, Ranges(1));
        value.Dispose();
        Check(
            first.BlendSubscriptions == 1 && first.GeometrySubscriptions == 1,
            "destroyed engine objects are skipped during event cleanup"
        );
        value = new VolumeSpatialData();
        Fixture.Calls.Clear();
        value.Build(Array.Empty<RenderStackVolume>(), Array.Empty<VolumePropertySet.Range>());
        Check(
            value.Version == 1
                && value.ZoneCount == 0
                && Fixture.Calls.Contains("transforms.create:1")
                && !Fixture.Calls.Any(x => x.StartsWith("job.schedule:")),
            "empty build allocates minimum transform capacity and skips preparation schedule"
        );
        Check(
            Fixture.Calls.Contains("job.run:BuildBoundsJob") && Fixture.Calls.Contains("search.setAll:0"),
            "empty build still publishes empty volume bounds"
        );
        value.Dispose();
        value = new VolumeSpatialData();
        Throws<NullReferenceException>(() => value.Find(new float3()), "find before Build");
        Throws<NullReferenceException>(value.Rebuild, "rebuild before Build");
        Check(value.Version == 0, "failed initial rebuild leaves version");
        Throws<NullReferenceException>(() => value.Build(null, null), "null volume list");
        Check(!(bool)Get(value, "_valid"), "null build starts invalid");
        value.Dispose();
    }

    private delegate void Resize<T>(ref NativeArray<T> data, int count)
        where T : struct;

    private static void GenericResize<T>(T marker)
        where T : struct
    {
        var method = typeof(VolumeSpatialData)
            .GetMethod("Resize", BindingFlags.NonPublic | BindingFlags.Static)
            .MakeGenericMethod(typeof(T));
        var resize = method.CreateDelegate<Resize<T>>();
        NativeArray<T> data = default;
        Fixture.Calls.Clear();
        resize(ref data, 2);
        data[0] = marker;
        object storage = data.StorageIdentity;
        resize(ref data, 2);
        Check(ReferenceEquals(data.StorageIdentity, storage) && Equals(data[0], marker), "generic equal resize retains data");
        Check(Fixture.Calls.Count(x => x.StartsWith("allocate:")) == 1, "single equal-size allocation");
        Fixture.Fail = x => x.StartsWith("allocate:");
        Throws<ApplicationException>(() => resize(ref data, 3), "generic resize allocation failure");
        Fixture.Fail = null;
        Check(
            !data.IsCreated && Fixture.Calls.Last().StartsWith("allocate:") && Fixture.Calls[^2] == "dispose:" + typeof(T).Name,
            "dispose precedes failed replacement allocation"
        );
        resize(ref data, 0);
        Check(data.IsCreated && data.Length == 0, "created zero-length array retained");
        storage = data.StorageIdentity;
        resize(ref data, 0);
        Check(ReferenceEquals(data.StorageIdentity, storage), "zero length resize does not replace created buffer");
        data.Dispose();
        Check(Fixture.Calls.Any(x => x.EndsWith(":Persistent:UninitializedMemory")), "persistent uninitialized allocation options");
    }

    private static object Job(string name, params (string Name, object Value)[] fields)
    {
        Type type = typeof(VolumeSpatialData).GetNestedType(name, BindingFlags.NonPublic);
        object job = Activator.CreateInstance(type);
        foreach (var field in fields)
            type.GetField(field.Name).SetValue(job, field.Value);
        return job;
    }

    private static void Execute(object job, params object[] args)
    {
        try
        {
            job.GetType().GetMethod("Execute").Invoke(job, args);
        }
        catch (TargetInvocationException e)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
        }
    }

    private static void BoundsAndJobs()
    {
        Reset();
        var nan = BitConverter.Int32BitsToSingle(unchecked((int)0x7FC12345));
        var negativeZero = BitConverter.Int32BitsToSingle(int.MinValue);
        var zones = new NativeArray<FastBoundingSearch.Aabb>(
            new[]
            {
                new FastBoundingSearch.Aabb { Min = new float3(3, 4, 5), Max = new float3(7, 8, 9) },
                new FastBoundingSearch.Aabb { Min = new float3(nan, 2, -1), Max = new float3(nan, 20, 30) },
                new FastBoundingSearch.Aabb { Min = new float3(-2, 0, 0), Max = new float3(10, 21, 31) },
            }
        );
        var volume = new VolumeSpatialData.VolumeData { ZoneStart = 0, ZoneCount = 3 };
        var bounds = (FastBoundingSearch.Aabb)Call("GetBounds", null, volume, zones);
        Vec(bounds.Min, new float3(-2, 0, -1), "componentwise union ignores NaN candidates");
        Vec(bounds.Max, new float3(10, 21, 31), "componentwise maximum union");
        foreach (
            var range in new[]
            {
                new VolumeSpatialData.VolumeData(),
                new VolumeSpatialData.VolumeData { ZoneStart = 2, ZoneCount = -1 },
                new VolumeSpatialData.VolumeData { ZoneStart = int.MaxValue, ZoneCount = 1 },
            }
        )
        {
            var empty = (FastBoundingSearch.Aabb)Call("GetBounds", null, range, zones);
            Vec(empty.Min, new float3(float.PositiveInfinity), "empty/wrapped bounds minimum");
            Vec(empty.Max, new float3(float.NegativeInfinity), "empty/wrapped bounds maximum");
        }
        var zeros = new NativeArray<FastBoundingSearch.Aabb>(
            new[]
            {
                new FastBoundingSearch.Aabb { Min = new float3(0), Max = new float3(0) },
                new FastBoundingSearch.Aabb { Min = new float3(negativeZero), Max = new float3(negativeZero) },
            }
        );
        var zeroBounds = (FastBoundingSearch.Aabb)Call("GetBounds", null, new VolumeSpatialData.VolumeData { ZoneCount = 2 }, zeros);
        Bits(zeroBounds.Min.x, negativeZero, "min tie preserves last negative zero");
        Bits(zeroBounds.Max.x, negativeZero, "max tie preserves last negative zero");
        var allNan = new NativeArray<FastBoundingSearch.Aabb>(
            new[]
            {
                new FastBoundingSearch.Aabb { Min = new float3(nan), Max = new float3(nan) },
            }
        );
        var skipped = (FastBoundingSearch.Aabb)Call("GetBounds", null, new VolumeSpatialData.VolumeData { ZoneCount = 1 }, allNan);
        Vec(skipped.Min, new float3(float.PositiveInfinity), "all-NaN minimum remains sentinel");
        Vec(skipped.Max, new float3(float.NegativeInfinity), "all-NaN maximum remains sentinel");
        var volumes = new NativeArray<VolumeSpatialData.VolumeData>(
            new[]
            {
                volume,
                new VolumeSpatialData.VolumeData { ZoneStart = 1, ZoneCount = 1 },
                new VolumeSpatialData.VolumeData(),
            }
        );
        var output = new NativeArray<FastBoundingSearch.Aabb>(new FastBoundingSearch.Aabb[3]);
        Execute(Job("BuildBoundsJob", ("Volumes", volumes), ("Zones", zones), ("Bounds", output)));
        Vec(output[0].Min, bounds.Min, "bounds job uses full source union");
        Vec(output[2].Max, new float3(float.NegativeInfinity), "bounds job writes empty volume sentinel");
        var errors = new NativeArray<byte>(new byte[] { 0, 0, 2, 1 });
        var result = new NativeArray<int>(new[] { 99 });
        Execute(Job("FindErrorJob", ("Errors", errors), ("Result", result)));
        Check(result[0] == 2, "first nonzero error index");
        errors[2] = 0;
        errors[3] = 0;
        Execute(Job("FindErrorJob", ("Errors", errors), ("Result", result)));
        Check(result[0] == -1, "error job resets previous result");
        Execute(Job("FindErrorJob", ("Errors", default(NativeArray<byte>)), ("Result", result)));
        Check(result[0] == -1, "empty error job still resets result");
        var zone = Zone(7);
        var old = new VolumeSpatialData.ZoneData
        {
            VolumeIndex = 41,
            ZoneIndex = -3,
            WorldVolume = 999,
            BottomOpacity = new float4(0.25f),
            TopOpacity = new float4(0.75f),
        };
        var zd = new NativeArray<VolumeSpatialData.ZoneData>(new[] { old });
        var blend = new NativeArray<float>(new[] { float.NaN });
        var zb = new NativeArray<FastBoundingSearch.Aabb>(new[] { bounds });
        var ze = new NativeArray<byte>(new byte[] { 77 });
        object prepare = Job("PrepareZonesJob", ("Zones", zd), ("BlendDistances", blend), ("Bounds", zb), ("Errors", ze));
        Fixture.TraceBuffers = true;
        Fixture.Calls.Clear();
        Execute(prepare, 0, new TransformAccess { Transform = zone.transform });
        Fixture.TraceBuffers = false;
        Check(
            zd[0].VolumeIndex == 41 && zd[0].ZoneIndex == -3 && zd[0].WorldVolume == 49 && ze[0] == 0,
            "prepare success preserves caller indices and replaces data"
        );
        Check(
            float.IsNaN(GeometryInputs.Last().Blend) && GeometryInputs.Last().Bottom.x == 0.25f && GeometryInputs.Last().Top.z == 0.75f,
            "prepare forwards exact blend and existing opacities"
        );
        int zw = Fixture.Calls.IndexOf("write:ZoneData:0"),
            bw = Fixture.Calls.IndexOf("write:Aabb:0"),
            ew = Fixture.Calls.IndexOf("write:Byte:0");
        Check(zw >= 0 && zw < bw && bw < ew, "prepare writes zone then bounds then success error");
        old = zd[0];
        bounds = zb[0];
        Responses[7] = (default, VolumeZoneGeometry.Error.DegenerateTransform);
        Execute(prepare, 0, new TransformAccess { Transform = zone.transform });
        Check(zd[0].WorldVolume == old.WorldVolume && ze[0] == 1, "prepare failure preserves prior zone data and writes error");
        Vec(zb[0].Min, bounds.Min, "prepare failure preserves previous AABB");
        var copied = (VolumeSpatialData.ZoneData)Call("CreateZone", null, 13, -7, Data(9, new float3(nan), new float3(negativeZero), 255));
        Check(
            copied.VolumeIndex == 13 && copied.ZoneIndex == -7 && copied.AllOpaque == 255,
            "CreateZone retains signed indices and opaque byte"
        );
        Bits(copied.WorldToLocal.c3.x, -9, "CreateZone inverse bits");
        Bits(copied.BottomOpacity.x, 9, "CreateZone bottom");
        Check(
            Unsafe.SizeOf<VolumeSpatialData.VolumeData>() == 20
                && Unsafe.SizeOf<VolumeSpatialData.ZoneData>() == 128
                && Unsafe.SizeOf<NativeArray<byte>>() == 16,
            "selected struct storage widths"
        );
        zones.Dispose();
        zeros.Dispose();
        allNan.Dispose();
        volumes.Dispose();
        output.Dispose();
        errors.Dispose();
        result.Dispose();
        zd.Dispose();
        blend.Dispose();
        zb.Dispose();
        ze.Dispose();
    }

    private static void Main()
    {
        BuildAndUpdates();
        FailuresAndResize();
        BoundsAndJobs();
        GenericResize((byte)7);
        GenericResize(7);
        GenericResize(0.75f);
        GenericResize(new FastBoundingSearch.Aabb());
        GenericResize(new VolumeSpatialData.VolumeData());
        GenericResize(new VolumeSpatialData.ZoneData());
        GenericResize(new DateTime(2026, 12, 8));
        Console.WriteLine("RENDERSTACK_SPATIAL_DATA_OK checks=" + checks);
    }
}
