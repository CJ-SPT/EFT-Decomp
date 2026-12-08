using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.Volumes;
using Unity.Collections;
using Unity.Mathematics;

internal static class Program
{
    private static int _checks;
    private const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
    private static readonly Type QueryType = typeof(VolumeBlendQuery);
    private static readonly Type JobType = QueryType.GetNestedType("ResolveJob", Hidden);
    private static readonly Type ActiveType = QueryType.GetNestedType("ActiveVolumeData", Hidden);

    private static void Check(bool condition, string name)
    {
        _checks++;
        if (!condition)
        {
            throw new InvalidOperationException(name);
        }
    }

    private static void Equal(float actual, float expected, string name, float tolerance = 0)
    {
        Check(
            float.IsNaN(expected) ? float.IsNaN(actual)
                : tolerance == 0 ? BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected)
                : MathF.Abs(actual - expected) <= tolerance,
            name
        );
    }

    private static object Get(object owner, string field) => owner.GetType().GetField(field, Hidden).GetValue(owner);

    private static void Set(object owner, string field, object value) => owner.GetType().GetField(field, Hidden).SetValue(owner, value);

    private static object Call(object owner, string method, params object[] args) =>
        owner.GetType().GetMethod(method, Hidden).Invoke(owner, args);

    private static object Static(string method, params object[] args) => QueryType.GetMethod(method, Hidden).Invoke(null, args);

    private static int Property(object owner, string name) => (int)owner.GetType().GetProperty(name).GetValue(owner);

    private static object Slot(object array, int index) => array.GetType().GetProperty("Item").GetValue(array, new object[] { index });

    private static bool Created(object value) => (bool)value.GetType().GetProperty("IsCreated").GetValue(value);

    private static object Active(int index, int priority, float world)
    {
        object item = Activator.CreateInstance(ActiveType);
        Set(item, "Index", index);
        Set(item, "Priority", priority);
        Set(item, "WorldVolume", world);
        return item;
    }

    private static object Native(Type itemType, Array values) =>
        Activator.CreateInstance(typeof(NativeArray<>).MakeGenericType(itemType), new object[] { values });

    private static VolumeBlendQuery Query(int volumes, int states, int properties)
    {
        var query = new VolumeBlendQuery();
        query.Prepare(volumes, states, properties, true);
        query.SetPlayers(Array.Empty<VolumePropertySet.PlayerRange>());
        return query;
    }

    private static VolumeSpatialData Spatial(VolumeSpatialData.VolumeData[] volumes, VolumeSpatialData.ZoneData[] zones, int[] hits = null)
    {
        return new VolumeSpatialData
        {
            Volumes = new NativeArray<VolumeSpatialData.VolumeData>(volumes),
            Zones = new NativeArray<VolumeSpatialData.ZoneData>(zones),
            Hits = new NativeArray<int>(hits ?? Enumerable.Range(0, volumes.Length).ToArray()),
            ZoneBounds = new NativeArray<FastBoundingSearch.Aabb>(
                zones
                    .Select(_ => new FastBoundingSearch.Aabb { Min = new float3(-100, -100, -100), Max = new float3(100, 100, 100) })
                    .ToArray()
            ),
        };
    }

    private static VolumeSpatialData.ZoneData Zone(int volume, int zone, float world, float opacity = 1)
    {
        return new VolumeSpatialData.ZoneData
        {
            WorldToLocal = float4x4.identity,
            BottomOpacity = new float4(opacity, opacity, opacity, opacity),
            TopOpacity = new float4(opacity, opacity, opacity, opacity),
            Scale = new float3(1, 1, 1),
            WorldVolume = world,
            InvBlendDistanceSq = 0,
            VolumeIndex = volume,
            ZoneIndex = zone,
        };
    }

    private static void CompareAndGeometry()
    {
        Type comparerType = JobType.GetNestedType("ActiveVolumeComparer", Hidden);
        object comparer = Activator.CreateInstance(comparerType);
        foreach (int lp in new[] { int.MinValue, -1, 0, 1, int.MaxValue })
        foreach (int rp in new[] { int.MinValue, -1, 0, 1, int.MaxValue })
        foreach (float lw in new[] { float.NegativeInfinity, -1f, -0f, 0f, 1f, float.PositiveInfinity, float.NaN })
        foreach (float rw in new[] { float.NegativeInfinity, -1f, -0f, 0f, 1f, float.PositiveInfinity, float.NaN })
        {
            object left = Active(-7, lp, lw),
                right = Active(3, rp, rw);
            int expected =
                lp != rp
                    ? lp > rp
                        ? -1
                        : 1
                    : lw == rw
                        ? -1
                        : lw < rw
                            ? -1
                            : 1;
            Check((int)Static("CompareActiveVolumes", left, right) == expected, "priority/size/index ordering including unordered floats");
            Check((int)Call(comparer, "Compare", left, right) == expected, "sort comparer matches shared compare");
        }
        Check((int)Static("CompareActiveVolumes", Active(1, 1, 1), Active(1, 1, 1)) == 0, "fully equal comparison");
        Check((int)Static("CompareActiveVolumes", Active(7, 1, 1), Active(3, 1, 1)) == 1, "index ascending tie-break");

        object job = Activator.CreateInstance(JobType);
        Set(job, "Position", new float3(0, 0, 0));
        var unit = new FastBoundingSearch.Aabb { Min = new float3(0, 0, 0), Max = new float3(1, 1, 1) };
        Check((bool)Call(job, "Contains", unit), "minimum corner included");
        Set(job, "Position", new float3(1, 1, 1));
        Check((bool)Call(job, "Contains", unit), "maximum corner included");
        foreach (float invalid in new[] { 1.001f, float.NaN, float.PositiveInfinity })
        {
            for (int axis = 0; axis < 3; axis++)
            {
                Set(job, "Position", new float3(axis == 0 ? invalid : 0.5f, axis == 1 ? invalid : 0.5f, axis == 2 ? invalid : 0.5f));
                Check(!(bool)Call(job, "Contains", unit), "outside/unordered bounds reject each axis");
            }
        }
        Set(job, "Position", new float3(0, 0, 0));
        unit.Min.x = float.NaN;
        Check(!(bool)Call(job, "Contains", unit), "unordered bound rejects");

        Equal((float)Static("EdgeOpacity", new float3(0.5f, -0.5f, 0), new float3(1, 1, 1), 0f), 1, "hard edge includes boundary");
        Equal(
            (float)Static("EdgeOpacity", new float3(0.5001f, 0, 0), new float3(1, 1, 1), -1f),
            -1,
            "nonpositive blend distance rejects outside"
        );
        Equal(
            (float)Static("EdgeOpacity", new float3(1.5f, 0, 0), new float3(1, 1, 1), 1f),
            0,
            "blend outer boundary remains eligible with zero opacity"
        );
        Equal(
            (float)Static("EdgeOpacity", new float3(1.5001f, 0, 0), new float3(1, 1, 1), 1f),
            -1,
            "beyond blend returns negative sentinel"
        );
        Equal((float)Static("EdgeOpacity", new float3(0.75f, 0, 0), new float3(2, 1, 1), 1f), 0.5f, "world scale affects distance");
        Equal(
            (float)Static("EdgeOpacity", new float3(float.NaN, 0, 0), new float3(1, 1, 1), 1f),
            1f,
            "max with zero suppresses unordered outside component"
        );
        Equal(
            (float)Static("EdgeOpacity", new float3(0, 0, 0), new float3(1, 1, 1), float.NaN),
            float.NaN,
            "unordered blend distance propagates"
        );
        for (int i = 0; i <= 100; i++)
        {
            float coordinate = 0.5f + i / 100f;
            Equal(
                (float)Static("EdgeOpacity", new float3(coordinate, 0, 0), new float3(1, 1, 1), 1f),
                1f - (coordinate - 0.5f),
                "linear face blend",
                0.000001f
            );
        }

        var zone = Zone(0, 0, 1);
        zone.BottomOpacity = new float4(0.1f, 0.2f, 0.3f, 0.4f);
        zone.TopOpacity = new float4(0.5f, 0.6f, 0.7f, 0.8f);
        for (int x = 0; x <= 1; x++)
        for (int y = 0; y <= 1; y++)
        for (int z = 0; z <= 1; z++)
        {
            float expected = (y * 4 + z * 2 + x + 1) / 10f;
            Equal(
                (float)JobType.GetMethod("Opacity", Hidden).Invoke(null, new object[] { zone, new float3(x - 0.5f, y - 0.5f, z - 0.5f) }),
                expected,
                "opacity corner map",
                0.000001f
            );
        }
        Equal(
            (float)JobType.GetMethod("Opacity", Hidden).Invoke(null, new object[] { zone, new float3(100, 100, 100) }),
            0.8f,
            "coordinates saturated"
        );
        Equal(
            (float)JobType.GetMethod("Opacity", Hidden).Invoke(null, new object[] { zone, new float3(float.NaN, float.NaN, float.NaN) }),
            0.8f,
            "unordered coordinates clamp toward upper corner"
        );

        Array ordered = Array.CreateInstance(ActiveType, 2);
        ordered.SetValue(Active(1, 2, 9), 0);
        ordered.SetValue(Active(2, 1, 1), 1);
        Set(job, "ActiveVolumes", Native(ActiveType, ordered));
        Check((bool)Call(job, "IsSorted", 2), "priority descending precheck");
        ordered.SetValue(Active(2, 3, 1), 1);
        Check(!(bool)Call(job, "IsSorted", 2), "priority inversion precheck");
        Check((bool)Call(job, "IsSorted", 1) && (bool)Call(job, "IsSorted", -1), "short prefixes sorted");
        ordered.SetValue(Active(1, 1, float.NaN), 0);
        ordered.SetValue(Active(2, 1, 1), 1);
        Check(!(bool)Call(job, "IsSorted", 2), "unordered size is not sorted");
    }

    private static VolumeBlendQuery.BlendData[] ResolvePlayers(
        VolumePropertySet.PropertyData[] data,
        float[] weights,
        int[] starts,
        int[] counts,
        int fields,
        int globalStart,
        int globalCount
    )
    {
        using var query = Query(0, 4, data.Length + 4);
        var players = weights
            .Select(
                (w, i) =>
                    new VolumePropertySet.PlayerRange(
                        new RenderStackPlayerVolume { Weight = w },
                        new VolumePropertySet.Range(starts[i], counts[i])
                    )
            )
            .ToArray();
        query.SetPlayers(players);
        query.Resolve(
            Spatial(Array.Empty<VolumeSpatialData.VolumeData>(), Array.Empty<VolumeSpatialData.ZoneData>()),
            new VolumePropertySet
            {
                Data = new NativeArray<VolumePropertySet.PropertyData>(data),
                FieldCount = fields,
                GlobalRange = new VolumePropertySet.Range(globalStart, globalCount),
            },
            default,
            0,
            false
        );
        return Enumerable.Range(0, query.Blends.Length).Select(i => query.Blends[i]).ToArray();
    }

    private static void Masks()
    {
        var data = new[]
        {
            new VolumePropertySet.PropertyData
            {
                StateIndex = 0,
                SetMask = 3,
                AddMask = 8,
                DiscreteMask = 2,
            },
            new VolumePropertySet.PropertyData
            {
                StateIndex = 0,
                SetMask = 6,
                AddMask = 1,
                DiscreteMask = 2,
            },
            new VolumePropertySet.PropertyData { StateIndex = 0, SetMask = 15 },
        };
        var blends = ResolvePlayers(data, new[] { 0.5f, 0.75f }, new[] { 0, 1 }, new[] { 1, 1 }, 4, 2, 1);
        Check(blends.Length == 3, "fractional layers then global");
        Check(blends[0].SetMask == 1 && blends[0].AddMask == 8, "half-weight discrete bits filtered");
        Check(blends[1].SetMask == 6 && blends[1].AddMask == 1, "fractional continuous bits remain open");
        Check(blends[2].SetMask == 13 && blends[2].PropertyIndex == 2, "global fills remaining mask");
        Equal(blends[0].Opacity, 0.5f, "player opacity retained");

        foreach (float opacity in new[] { -1f, -0f, 0f, 0.25f, 0.5f, MathF.BitIncrement(0.5f), 0.75f, 1f, 2f, float.NaN })
        {
            blends = ResolvePlayers(
                new[]
                {
                    new VolumePropertySet.PropertyData
                    {
                        StateIndex = 0,
                        SetMask = 1,
                        DiscreteMask = 1,
                    },
                    new VolumePropertySet.PropertyData { StateIndex = 0, SetMask = 1 },
                },
                new[] { opacity },
                new[] { 0 },
                new[] { 1 },
                1,
                1,
                1
            );
            bool playerWins = !(opacity <= 0.5f);
            Check(blends.Length == 1 && blends[0].PropertyIndex == (playerWins ? 0 : 1), "discrete threshold and unordered input");
            Equal(blends[0].Opacity, playerWins ? opacity : 1f, "discrete selected opacity");
        }
        Check(ResolvePlayers(data, new[] { 1f }, new[] { 0 }, new[] { 3 }, 0, 0, 3).Length == 0, "no fields skips all ranges");
        Check(
            ResolvePlayers(data, new[] { 1f }, new[] { int.MaxValue }, new[] { 1 }, 4, 2, 1).Length == 1,
            "signed end overflow preserves empty range"
        );

        var random = new Random(82914);
        for (int trial = 0; trial < 350; trial++)
        {
            int layers = random.Next(1, 15);
            var properties = new VolumePropertySet.PropertyData[layers + 3];
            var weights = new float[layers];
            float[] choices = { -1f, 0f, 0.25f, 0.5f, 0.5001f, 0.75f, 1f, 2f, float.NaN };
            for (int i = 0; i < layers; i++)
            {
                properties[i] = new VolumePropertySet.PropertyData
                {
                    StateIndex = random.Next(3),
                    SetMask = (uint)random.Next(256),
                    AddMask = (uint)random.Next(256),
                    DiscreteMask = (uint)random.Next(256),
                };
                weights[i] = choices[random.Next(choices.Length)];
            }
            for (int state = 0; state < 3; state++)
            {
                properties[layers + state] = new VolumePropertySet.PropertyData { StateIndex = state, SetMask = 255 };
            }
            var expected = new List<VolumeBlendQuery.BlendData>();
            var closed = new bool[3, 8];
            int open = 24;
            for (int i = 0; i < properties.Length && open != 0; i++)
            {
                var p = properties[i];
                float opacity = i < layers ? weights[i] : 1;
                if (opacity <= 0)
                {
                    continue;
                }
                uint set = 0,
                    add = 0;
                for (int bit = 0; bit < 8; bit++)
                {
                    uint flag = 1u << bit;
                    if (closed[p.StateIndex, bit])
                    {
                        continue;
                    }
                    bool discrete = (p.DiscreteMask & flag) != 0;
                    if ((p.SetMask & flag) != 0 && !(discrete && opacity <= 0.5f))
                    {
                        set |= flag;
                    }
                    if ((p.AddMask & flag) != 0)
                    {
                        add |= flag;
                    }
                }
                if ((set | add) == 0)
                {
                    continue;
                }
                expected.Add(
                    new VolumeBlendQuery.BlendData
                    {
                        PropertyIndex = i,
                        StateIndex = p.StateIndex,
                        SetMask = set,
                        AddMask = add,
                        Opacity = opacity,
                    }
                );
                for (int bit = 0; bit < 8; bit++)
                {
                    uint flag = 1u << bit;
                    if ((set & flag) != 0 && (opacity >= 1 || (p.DiscreteMask & flag) != 0))
                    {
                        closed[p.StateIndex, bit] = true;
                        open--;
                    }
                }
            }
            blends = ResolvePlayers(
                properties,
                weights,
                Enumerable.Range(0, layers).ToArray(),
                Enumerable.Repeat(1, layers).ToArray(),
                24,
                layers,
                3
            );
            Check(blends.Length == expected.Count, "random mask record count");
            for (int i = 0; i < blends.Length; i++)
            {
                Check(
                    blends[i].PropertyIndex == expected[i].PropertyIndex
                        && blends[i].StateIndex == expected[i].StateIndex
                        && blends[i].SetMask == expected[i].SetMask
                        && blends[i].AddMask == expected[i].AddMask,
                    "random per-bit mask oracle"
                );
                Equal(blends[i].Opacity, expected[i].Opacity, "random opacity untouched");
            }
        }
    }

    private static void Zones()
    {
        var volumes = new[]
        {
            new VolumeSpatialData.VolumeData
            {
                PropertyStart = 0,
                PropertyCount = 1,
                ZoneStart = 0,
                ZoneCount = 1,
                Priority = 5,
            },
            new VolumeSpatialData.VolumeData
            {
                PropertyStart = 1,
                PropertyCount = 1,
                ZoneStart = 1,
                ZoneCount = 1,
                Priority = 10,
            },
            new VolumeSpatialData.VolumeData
            {
                PropertyStart = 2,
                PropertyCount = 1,
                ZoneStart = 2,
                ZoneCount = 1,
                Priority = 5,
            },
        };
        var spatial = Spatial(volumes, new[] { Zone(0, 0, 8), Zone(1, 0, 16), Zone(2, 0, 4) });
        var properties = new VolumePropertySet
        {
            Data = new NativeArray<VolumePropertySet.PropertyData>(
                new[]
                {
                    new VolumePropertySet.PropertyData { StateIndex = 0, AddMask = 1 },
                    new VolumePropertySet.PropertyData { StateIndex = 0, AddMask = 1 },
                    new VolumePropertySet.PropertyData { StateIndex = 0, AddMask = 1 },
                    new VolumePropertySet.PropertyData { StateIndex = 0, SetMask = 1 },
                }
            ),
            GlobalRange = new VolumePropertySet.Range(3, 1),
            FieldCount = 1,
        };
        using var query = Query(3, 1, 10);
        int sortBefore = FixtureLog.SortCalls;
        query.Resolve(spatial, properties, default, 3, true);
        Check(
            Enumerable.Range(0, query.Blends.Length).Select(i => query.Blends[i].PropertyIndex).SequenceEqual(new[] { 1, 2, 0, 3 }),
            "zone sort and global ordering"
        );
        Check(FixtureLog.SortCalls == sortBefore + 1, "unsorted prefix sorted once");
        spatial.Hits = new NativeArray<int>(new[] { 1, 2, 0 });
        query.Resolve(spatial, properties, default, 3, true);
        Check(FixtureLog.SortCalls == sortBefore + 1, "sorted prefix bypasses sort");
        spatial.Hits = new NativeArray<int>(new[] { int.MaxValue });
        query.Resolve(spatial, properties, new float3(999, 999, 999), 1, false);
        Check(
            query.Blends.Length == 4 && query.Blends[0].PropertyIndex == 1,
            "queryZones false reuses cached zones without reading hit indices or new position"
        );
        query.Resolve(spatial, properties, default, 0, true);
        Check(query.Blends.Length == 1 && query.Blends[0].PropertyIndex == 3, "empty fresh query clears old active volume list");
        object activeZones = Get(query, "_activeZones");
        for (int i = 0; i < 3; i++)
        {
            Equal((float)Get(Slot(activeZones, i), "WorldVolume"), -1, "old active zone sentinel restored");
        }

        var candidates = new[] { Zone(0, 5, 2, 0.2f), Zone(0, 9, 1, 0.4f), Zone(0, 3, 1, 0.7f), Zone(0, 0, 3, 1), Zone(0, 4, 1, 1) };
        using var smallest = Query(1, 1, 5);
        var one = Spatial(
            new[]
            {
                new VolumeSpatialData.VolumeData
                {
                    PropertyStart = 0,
                    PropertyCount = 1,
                    ZoneStart = 0,
                    ZoneCount = candidates.Length,
                },
            },
            candidates
        );
        smallest.Resolve(one, properties, default, 1, true);
        Check(smallest.Blends.Length == 2 && smallest.Blends[0].PropertyIndex == 0, "multiple zones produce one volume entry");
        Equal(smallest.Blends[0].Opacity, 0.7f, "smallest world volume and lowest zone index win");
        Check((int)Get(Slot(Get(smallest, "_activeZones"), 0), "ZoneIndex") == 3, "selected zone index persisted");

        candidates[0] = Zone(0, 0, 2, 0.4f);
        candidates[1] = Zone(0, 1, 1, 0.9f);
        candidates[1].WorldToLocal.c3.x = 2;
        one = Spatial(
            new[]
            {
                new VolumeSpatialData.VolumeData
                {
                    PropertyStart = 0,
                    PropertyCount = 1,
                    ZoneStart = 0,
                    ZoneCount = 2,
                },
            },
            candidates
        );
        smallest.Resolve(one, properties, default, 1, true);
        Equal(smallest.Blends[0].Opacity, 0.4f, "ineligible smaller zone does not displace eligible larger one");
        candidates[1].WorldToLocal.c3.x = 1.5f;
        candidates[1].InvBlendDistanceSq = 1;
        one.Zones = new NativeArray<VolumeSpatialData.ZoneData>(candidates);
        smallest.Resolve(one, properties, default, 1, true);
        Check(
            smallest.Blends.Length == 1 && smallest.Blends[0].PropertyIndex == 3,
            "zero-opacity eligible smaller zone supersedes larger and is skipped during collection"
        );
        Check(((NativeArray<int>)Get(smallest, "_activeCount"))[0] == 1, "zero opacity still tracks active volume");
        candidates[0] = Zone(0, 0, 1, 0.25f);
        candidates[0].AllOpaque = 2;
        one = Spatial(
            new[]
            {
                new VolumeSpatialData.VolumeData
                {
                    PropertyStart = 0,
                    PropertyCount = 1,
                    ZoneStart = 0,
                    ZoneCount = 1,
                },
            },
            candidates
        );
        smallest.Resolve(one, properties, default, 1, true);
        Equal(smallest.Blends[0].Opacity, 1, "all-opaque byte uses nonzero test");
        candidates[0].AllOpaque = 0;
        candidates[0].InvBlendDistanceSq = float.NaN;
        one.Zones = new NativeArray<VolumeSpatialData.ZoneData>(candidates);
        smallest.Resolve(one, properties, default, 1, true);
        Equal(smallest.Blends[0].Opacity, float.NaN, "unordered edge admitted and passed to collection");
        one.ZoneBounds = new NativeArray<FastBoundingSearch.Aabb>(
            new[]
            {
                new FastBoundingSearch.Aabb { Min = new float3(0, 0, 0), Max = new float3(1, 1, 1) },
            }
        );
        smallest.Resolve(one, properties, new float3(float.NaN, 0, 0), 1, true);
        Check(
            smallest.Blends.Length == 1 && smallest.Blends[0].PropertyIndex == 3,
            "unordered world query excluded by bounds before zone math"
        );
    }

    private sealed class ThrowingPlayers : IReadOnlyList<VolumePropertySet.PlayerRange>
    {
        public readonly List<string> Calls = new List<string>();
        public int Count
        {
            get
            {
                Calls.Add("count");
                return 2;
            }
        }
        public VolumePropertySet.PlayerRange this[int index]
        {
            get
            {
                Calls.Add("item:" + index);
                if (index == 1)
                {
                    throw new InvalidOperationException("injected player failure");
                }
                return new VolumePropertySet.PlayerRange(new RenderStackPlayerVolume { Weight = 0.6f }, new VolumePropertySet.Range(7, 8));
            }
        }

        public IEnumerator<VolumePropertySet.PlayerRange> GetEnumerator() => throw new NotSupportedException();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private static void Lifecycle()
    {
        var query = new VolumeBlendQuery();
        foreach (string field in new[] { "_activeZones", "_activeVolumes", "_activeCount", "_closedMasks", "_blends", "_players" })
        {
            Check(!Created(Get(query, field)), "constructor leaves resources uncreated");
        }
        FixtureLog.Events.Clear();
        query.Prepare(2, 3, 10, true);
        Check(
            FixtureLog
                .Events.Where(s => s.StartsWith("array-resize:"))
                .SequenceEqual(
                    new[]
                    {
                        "array-resize:ActiveZoneData:2:0:Persistent:UninitializedMemory",
                        "array-resize:ActiveVolumeData:2:0:Persistent:UninitializedMemory",
                        "array-resize:UInt32:3:0:Persistent:UninitializedMemory",
                    }
                ),
            "prepare resize dependency arguments and order"
        );
        Check(((NativeArray<int>)Get(query, "_activeCount"))[0] == 0, "prepare resets cached count");
        Check(
            Property(Get(query, "_activeZones"), "Length") == 2
                && Property(Get(query, "_closedMasks"), "Length") == 3
                && query.Blends.Capacity == 10,
            "prepare dimensions"
        );
        FixtureLog.Events.Clear();
        query.Prepare(2, 3, 4, false);
        Check(
            FixtureLog.Events.SequenceEqual(new[] { "list-clear:BlendData" }),
            "unchanged prepare retains resource allocations and larger blend capacity"
        );
        query.Prepare(2, 3, 20, false);
        Check(query.Blends.Capacity == 20, "blend capacity increases when needed");

        var volume = new RenderStackPlayerVolume { Weight = 0.3f };
        var players = new[] { new VolumePropertySet.PlayerRange(volume, new VolumePropertySet.Range(1, 2)) };
        Check(query.SetPlayers(players), "first player list changes");
        Check(!query.SetPlayers(players), "identical player values unchanged");
        volume.Weight = float.NaN;
        Check(query.SetPlayers(players) && query.SetPlayers(players), "unordered player weight always changed");
        volume.Weight = 0f;
        query.SetPlayers(players);
        volume.Weight = -0f;
        Check(!query.SetPlayers(players), "signed zero player weights compare equal");
        var throwing = new ThrowingPlayers();
        try
        {
            query.SetPlayers(throwing);
            Check(false, "player failure should propagate");
        }
        catch (InvalidOperationException e) when (e.Message == "injected player failure")
        {
            object stored = Get(query, "_players");
            Check(Property(stored, "Length") == 2, "player list resized before callback failure");
            Check((int)Get(Slot(stored, 0), "Start") == 7, "earlier player update retained after later callback failure");
            Check(
                throwing.Calls.SequenceEqual(new[] { "count", "count", "count", "item:0", "count", "item:1" }),
                "player collection read order and repeated count queries"
            );
        }
        Check(query.SetPlayers(Array.Empty<VolumePropertySet.PlayerRange>()), "removing players changes list");

        FixtureLog.Events.Clear();
        query.Dispose();
        Check(
            FixtureLog.Events.SequenceEqual(
                new[]
                {
                    "array-dispose:ActiveZoneData",
                    "array-dispose:ActiveVolumeData",
                    "array-dispose:Int32",
                    "array-dispose:UInt32",
                    "list-dispose:BlendData",
                    "list-dispose:PlayerLayer",
                }
            ),
            "dispose dependency order"
        );
        foreach (string field in new[] { "_activeZones", "_activeVolumes", "_activeCount", "_closedMasks", "_blends", "_players" })
        {
            Check(!Created(Get(query, field)), "dispose clears each handle");
        }
        FixtureLog.Events.Clear();
        query.Dispose();
        Check(
            FixtureLog.Events.Count == 4 && FixtureLog.Events.All(s => s.StartsWith("array-dispose:")),
            "repeat dispose skips uncreated lists"
        );
        query.Prepare(1, 1, 1, true);
        Check(query.Blends.IsCreated, "prepare after dispose recreates resources");
        FixtureLog.Before = name =>
        {
            if (name == "list-add:BlendData")
            {
                throw new InvalidOperationException("injected blend append failure");
            }
        };
        try
        {
            query.Resolve(
                Spatial(Array.Empty<VolumeSpatialData.VolumeData>(), Array.Empty<VolumeSpatialData.ZoneData>()),
                new VolumePropertySet
                {
                    Data = new NativeArray<VolumePropertySet.PropertyData>(
                        new[]
                        {
                            new VolumePropertySet.PropertyData { StateIndex = 0, SetMask = 1 },
                        }
                    ),
                    GlobalRange = new VolumePropertySet.Range(0, 1),
                    FieldCount = 1,
                },
                default,
                0,
                false
            );
            Check(false, "blend append failure should propagate");
        }
        catch (InvalidOperationException e) when (e.Message == "injected blend append failure")
        {
            Check(
                query.Blends.Length == 0 && ((NativeArray<uint>)Get(query, "_closedMasks"))[0] == 0,
                "failed append precedes mask closure"
            );
        }
        finally
        {
            FixtureLog.Before = null;
        }
        query.Dispose();
    }

    private static void Main()
    {
        try
        {
            CompareAndGeometry();
            Masks();
            Zones();
            Lifecycle();
            Check(FixtureLog.JobCalls > 300, "public Resolve delegates to job runtime fixture");
            Console.WriteLine("RENDERSTACK_BLEND_QUERY_MANAGED_OK checks=" + _checks);
        }
        finally
        {
            FixtureLog.FreePins();
        }
    }
}
