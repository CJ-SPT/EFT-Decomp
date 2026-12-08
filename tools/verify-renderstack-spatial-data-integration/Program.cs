// Actual SpatialData -> actual FastBoundingSearch managed fallback integration.
// Geometry, engine jobs and native storage remain explicit fixtures.
using System;
using System.Collections.Generic;
using System.Linq;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.Volumes;
using Unity.Burst;
using Unity.Mathematics;
using UnityEngine;

internal static class Program
{
    private static int checks;
    private static readonly Dictionary<int, VolumeZoneGeometry.Data> Data = new();

    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition)
            throw new Exception(label);
    }

    private static float4x4 Matrix(int tag) => new() { c3 = new float4(tag, 0, 0, 1) };

    private static VolumeZoneGeometry.Data Geometry(int tag, float3 min, float3 max) =>
        new(Matrix(-tag), min, max, new float3(1), 1f, 1f, new float4(1), new float4(1), 1);

    private static RenderStackVolumeZone Zone(int tag, float3 min, float3 max)
    {
        Data[tag] = Geometry(tag, min, max);
        return new RenderStackVolumeZone
        {
            name = "zone" + tag,
            transform = new Transform
            {
                name = "transform" + tag,
                LocalToWorld = Matrix(tag),
                WorldToLocal = Matrix(-tag),
            },
        };
    }

    private static bool Inside(float3 point, FastBoundingSearch.Aabb box) =>
        point.x >= box.Min.x
        && point.x <= box.Max.x
        && point.y >= box.Min.y
        && point.y <= box.Max.y
        && point.z >= box.Min.z
        && point.z <= box.Max.z;

    private static void Search(VolumeSpatialData value, FastBoundingSearch.Aabb[] boxes, float3 point, string label)
    {
        int[] expected = Enumerable.Range(0, boxes.Length).Where(i => Inside(point, boxes[i])).ToArray();
        int count = value.Find(point);
        var hits = value.Hits;
        Check(count == expected.Length, label + " count");
        Check(Enumerable.Range(0, count).Select(i => hits[i]).SequenceEqual(expected), label + " indices");
    }

    private static void Main()
    {
        BurstCompiler.IsEnabled = false;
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
            data = Data[(int)local.c3.x];
            error = VolumeZoneGeometry.Error.None;
            return true;
        };
        try
        {
            var random = new Random(107124);
            for (int trial = 0; trial < 18; trial++)
            {
                int count = trial < 9 ? trial : random.Next(1, 130);
                var volumes = new RenderStackVolume[count];
                var boxes = new FastBoundingSearch.Aabb[count];
                var zones = new RenderStackVolumeZone[count];
                for (int i = 0; i < count; i++)
                {
                    float3 min = new(random.Next(-8, 8), random.Next(-8, 8), random.Next(-8, 8));
                    float3 max = new(min.x + random.Next(1, 6), min.y + random.Next(1, 6), min.z + random.Next(1, 6));
                    boxes[i] = new FastBoundingSearch.Aabb { Min = min, Max = max };
                    zones[i] = Zone(i + 1, min, max);
                    volumes[i] = new RenderStackVolume { Zones = new[] { zones[i] } };
                }
                var value = new VolumeSpatialData();
                value.Build(volumes, Enumerable.Range(0, count).Select(i => new VolumePropertySet.Range(i, 1)).ToArray());
                for (int query = 0; query < 21; query++)
                    Search(
                        value,
                        boxes,
                        new float3(random.Next(-10, 12), random.Next(-10, 12), random.Next(-10, 12)),
                        "random integrated query"
                    );
                Search(value, boxes, new float3(float.NaN, 0, 0), "NaN integrated query");
                Search(value, boxes, new float3(float.PositiveInfinity), "infinite integrated query");
                if (count > 0)
                {
                    boxes[0] = new FastBoundingSearch.Aabb { Min = new float3(100), Max = new float3(101) };
                    zones[0].RaiseGeometry(Geometry(99, boxes[0].Min, boxes[0].Max));
                    Search(value, boxes, new float3(100), "geometry callback reaches actual search update");
                    zones[0].BottomOpacity = new Vector4(0.5f);
                    zones[0].RaiseBlend();
                    Search(value, boxes, new float3(100.5f), "blend does not move actual search bounds");
                    BurstCompiler.IsEnabled = true;
                    bool unknown = false;
                    try
                    {
                        value.Find(new float3(100));
                    }
                    catch (NotImplementedException e)
                    {
                        unknown = e.Message.Contains("UNRECOVERED IL2CPP BODY");
                    }
                    finally
                    {
                        BurstCompiler.IsEnabled = false;
                    }
                    Check(unknown, "unrecovered Burst resolver remains explicit and is not replaced by a fixture");
                }
                value.Dispose();
                FixtureLog.Release();
            }
            Console.WriteLine("RENDERSTACK_SPATIAL_DATA_INTEGRATION_OK checks=" + checks);
        }
        finally
        {
            BurstCompiler.IsEnabled = false;
            FixtureLog.Release();
        }
    }
}
