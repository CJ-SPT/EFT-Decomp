// REVIEWED GAME SOURCE. Volume query and blending behavior recovered from native code.
// Evidence: evidence/renderstack-blend-query-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000239")]
internal sealed class VolumeBlendQuery : IDisposable
{
    [Token(Token = "0x200023A")]
    private struct ActiveZoneData
    {
        [Token(Token = "0x4000F9A")]
        [FieldOffset(Offset = "0x0")]
        public float WorldVolume;

        [Token(Token = "0x4000F9B")]
        [FieldOffset(Offset = "0x4")]
        public float Opacity;

        [Token(Token = "0x4000F9C")]
        [FieldOffset(Offset = "0x8")]
        public int ZoneIndex;
    }

    [Token(Token = "0x200023B")]
    private struct ActiveVolumeData
    {
        [Token(Token = "0x4000F9D")]
        [FieldOffset(Offset = "0x0")]
        public int Index;

        [Token(Token = "0x4000F9E")]
        [FieldOffset(Offset = "0x4")]
        public int Priority;

        [Token(Token = "0x4000F9F")]
        [FieldOffset(Offset = "0x8")]
        public float WorldVolume;
    }

    [Token(Token = "0x200023C")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct ResolveJob : IJob
    {
        [Token(Token = "0x200023D")]
        private struct ActiveVolumeComparer : IComparer<ActiveVolumeData>
        {
            [Token(Token = "0x6000FC9")]
            [Address(RVA = "0x4B4DFC0", Offset = "0x4B4C9C0", VA = "0x184B4DFC0", Slot = "4")]
            public int Compare(ActiveVolumeData left, ActiveVolumeData right)
            {
                // Reimplemented token=0x06000FC9 nativeRVA=0x4B4DFC0.
                // Evidence: evidence/renderstack-blend-query-native.json.
                return CompareActiveVolumes(left, right);
            }
        }

        [Token(Token = "0x4000FA0")]
        [FieldOffset(Offset = "0x0")]
        public float3 Position;

        [Token(Token = "0x4000FA1")]
        [FieldOffset(Offset = "0xC")]
        public VolumePropertySet.Range GlobalRange;

        [Token(Token = "0x4000FA2")]
        [FieldOffset(Offset = "0x14")]
        public bool QueryZones;

        [Token(Token = "0x4000FA3")]
        [FieldOffset(Offset = "0x18")]
        public int VolumeHitCount;

        [Token(Token = "0x4000FA4")]
        [FieldOffset(Offset = "0x20")]
        [ReadOnly]
        public NativeArray<PlayerLayer> Players;

        [Token(Token = "0x4000FA5")]
        [FieldOffset(Offset = "0x30")]
        [ReadOnly]
        public NativeArray<int> VolumeHits;

        [Token(Token = "0x4000FA6")]
        [FieldOffset(Offset = "0x40")]
        [ReadOnly]
        public NativeArray<VolumeSpatialData.VolumeData> Volumes;

        [Token(Token = "0x4000FA7")]
        [FieldOffset(Offset = "0x50")]
        [ReadOnly]
        public NativeArray<VolumeSpatialData.ZoneData> Zones;

        [Token(Token = "0x4000FA8")]
        [FieldOffset(Offset = "0x60")]
        [ReadOnly]
        public NativeArray<VolumePropertySet.PropertyData> Properties;

        [Token(Token = "0x4000FA9")]
        [FieldOffset(Offset = "0x70")]
        [ReadOnly]
        public NativeArray<FastBoundingSearch.Aabb> ZoneBounds;

        [Token(Token = "0x4000FAA")]
        [FieldOffset(Offset = "0x80")]
        public NativeArray<ActiveZoneData> ActiveZones;

        [Token(Token = "0x4000FAB")]
        [FieldOffset(Offset = "0x90")]
        public NativeArray<ActiveVolumeData> ActiveVolumes;

        [Token(Token = "0x4000FAC")]
        [FieldOffset(Offset = "0xA0")]
        public NativeArray<int> ActiveVolumeCount;

        [Token(Token = "0x4000FAD")]
        [FieldOffset(Offset = "0xB0")]
        public NativeArray<uint> ClosedMasks;

        [Token(Token = "0x4000FAE")]
        [FieldOffset(Offset = "0xC0")]
        public int UsedFieldCount;

        [Token(Token = "0x4000FAF")]
        [FieldOffset(Offset = "0xC8")]
        public NativeList<BlendData> Blends;

        [Token(Token = "0x6000FC1")]
        [Address(RVA = "0x4B4D300", Offset = "0x4B4BD00", VA = "0x184B4D300", Slot = "4")]
        public void Execute()
        {
            // Reimplemented token=0x06000FC1 nativeRVA=0x4B4D300.
            // Evidence: evidence/renderstack-blend-query-native.json.
            if (QueryZones)
            {
                FindVolumes();
            }
            CollectBlends(ActiveVolumeCount[0]);
        }

        [Token(Token = "0x6000FC2")]
        [Address(RVA = "0x4B4D330", Offset = "0x4B4BD30", VA = "0x184B4D330")]
        private unsafe void FindVolumes()
        {
            // Reimplemented token=0x06000FC2 nativeRVA=0x4B4D330.
            // Evidence: evidence/renderstack-blend-query-native.json.
            for (int i = 0; i < ActiveVolumeCount[0]; i++)
            {
                ActiveZones[ActiveVolumes[i].Index] = new ActiveZoneData
                {
                    WorldVolume = -1f,
                    Opacity = 0f,
                    ZoneIndex = int.MaxValue,
                };
            }
            int count = 0;
            for (int i = 0; i < VolumeHitCount; i++)
            {
                VolumeSpatialData.VolumeData volume = Volumes[VolumeHits[i]];
                int end = unchecked(volume.ZoneStart + volume.ZoneCount);
                for (int zone = volume.ZoneStart; zone < end; zone++)
                {
                    if (Contains(ZoneBounds[zone]))
                    {
                        AddZone(zone, ref count);
                    }
                }
            }
            for (int i = 0; i < count; i++)
            {
                int index = ActiveVolumes[i].Index;
                ActiveVolumes[i] = new ActiveVolumeData
                {
                    Index = index,
                    Priority = Volumes[index].Priority,
                    WorldVolume = ActiveZones[index].WorldVolume,
                };
            }
            if (count > 1 && !IsSorted(count))
            {
                NativeSortExtension.Sort((ActiveVolumeData*)ActiveVolumes.GetUnsafePtr(), count, new ActiveVolumeComparer());
            }
            ActiveVolumeCount[0] = count;
        }

        [Token(Token = "0x6000FC3")]
        [Address(RVA = "0x4B4D610", Offset = "0x4B4C010", VA = "0x184B4D610")]
        private void AddZone(int zoneIndex, ref int count)
        {
            // Reimplemented token=0x06000FC3 nativeRVA=0x4B4D610.
            // Evidence: evidence/renderstack-blend-query-native.json.
            VolumeSpatialData.ZoneData zone = Zones[zoneIndex];
            ActiveZoneData previous = ActiveZones[zone.VolumeIndex];
            bool first = previous.WorldVolume < 0f;
            if (
                !first
                && (
                    zone.WorldVolume > previous.WorldVolume
                    || (zone.WorldVolume == previous.WorldVolume && zone.ZoneIndex >= previous.ZoneIndex)
                )
            )
            {
                return;
            }
            float3 localPosition = math.transform(zone.WorldToLocal, Position);
            float edge = EdgeOpacity(localPosition, zone.Scale, zone.InvBlendDistanceSq);
            if (edge < 0f)
            {
                return;
            }
            if (first)
            {
                ActiveVolumes[count++] = new ActiveVolumeData { Index = zone.VolumeIndex };
            }
            float opacity = zone.AllOpaque != 0 ? 1f : Opacity(in zone, localPosition);
            ActiveZones[zone.VolumeIndex] = new ActiveZoneData
            {
                WorldVolume = zone.WorldVolume,
                Opacity = opacity * edge,
                ZoneIndex = zone.ZoneIndex,
            };
        }

        [Token(Token = "0x6000FC4")]
        [Address(RVA = "0x4B4D970", Offset = "0x4B4C370", VA = "0x184B4D970")]
        private bool Contains(FastBoundingSearch.Aabb bounds)
        {
            // Reimplemented token=0x06000FC4 nativeRVA=0x4B4D970.
            // Evidence: evidence/renderstack-blend-query-native.json.
            return Position.x >= bounds.Min.x
                && Position.y >= bounds.Min.y
                && Position.z >= bounds.Min.z
                && bounds.Max.x >= Position.x
                && bounds.Max.y >= Position.y
                && bounds.Max.z >= Position.z;
        }

        [Token(Token = "0x6000FC5")]
        [Address(RVA = "0x4B4D9F0", Offset = "0x4B4C3F0", VA = "0x184B4D9F0")]
        private bool IsSorted(int count)
        {
            // Reimplemented token=0x06000FC5 nativeRVA=0x4B4D9F0.
            // Evidence: evidence/renderstack-blend-query-native.json.
            for (int i = 1; i < count; i++)
            {
                if (CompareActiveVolumes(ActiveVolumes[i - 1], ActiveVolumes[i]) > 0)
                {
                    return false;
                }
            }
            return true;
        }

        [Token(Token = "0x6000FC6")]
        [Address(RVA = "0x4B4DAE0", Offset = "0x4B4C4E0", VA = "0x184B4DAE0")]
        private void CollectBlends(int volumeCount)
        {
            // Reimplemented token=0x06000FC6 nativeRVA=0x4B4DAE0.
            // Evidence: evidence/renderstack-blend-query-native.json.
            for (int i = 0; i < ClosedMasks.Length; i++)
            {
                ClosedMasks[i] = 0;
            }
            int openFieldCount = UsedFieldCount;
            if (openFieldCount == 0)
            {
                return;
            }
            for (int i = 0; i < Players.Length; i++)
            {
                PlayerLayer player = Players[i];
                CollectRange(player.Start, player.Count, player.Weight, ref openFieldCount);
            }
            for (int i = 0; i < volumeCount; i++)
            {
                if (openFieldCount == 0)
                {
                    return;
                }
                int index = ActiveVolumes[i].Index;
                float opacity = ActiveZones[index].Opacity;
                if (opacity <= 0f)
                {
                    continue;
                }
                VolumeSpatialData.VolumeData volume = Volumes[index];
                CollectRange(volume.PropertyStart, volume.PropertyCount, opacity, ref openFieldCount);
            }
            CollectRange(GlobalRange.Start, GlobalRange.Count, 1f, ref openFieldCount);
        }

        [Token(Token = "0x6000FC7")]
        [Address(RVA = "0x4B4DC60", Offset = "0x4B4C660", VA = "0x184B4DC60")]
        private void CollectRange(int start, int count, float opacity, ref int openFieldCount)
        {
            // Reimplemented token=0x06000FC7 nativeRVA=0x4B4DC60.
            // Evidence: evidence/renderstack-blend-query-native.json.
            if (opacity <= 0f || openFieldCount == 0)
            {
                return;
            }
            int end = unchecked(start + count);
            for (int i = start; i < end; i++)
            {
                VolumePropertySet.PropertyData property = Properties[i];
                uint open = ~ClosedMasks[property.StateIndex];
                uint setMask = property.SetMask & open;
                uint addMask = property.AddMask & open;
                if (opacity <= 0.5f)
                {
                    setMask &= ~property.DiscreteMask;
                }
                if ((setMask | addMask) == 0)
                {
                    continue;
                }
                Blends.AddNoResize(
                    new BlendData
                    {
                        PropertyIndex = i,
                        StateIndex = property.StateIndex,
                        SetMask = setMask,
                        AddMask = addMask,
                        Opacity = opacity,
                    }
                );
                uint closeMask = opacity >= 1f ? setMask : setMask & property.DiscreteMask;
                ClosedMasks[property.StateIndex] |= closeMask;
                openFieldCount = unchecked(openFieldCount - math.countbits(closeMask));
                if (openFieldCount == 0)
                {
                    break;
                }
            }
        }

        [Token(Token = "0x6000FC8")]
        [Address(RVA = "0x4B4DE80", Offset = "0x4B4C880", VA = "0x184B4DE80")]
        private static float Opacity(in VolumeSpatialData.ZoneData zone, float3 localPosition)
        {
            // Reimplemented token=0x06000FC8 nativeRVA=0x4B4DE80.
            // Evidence: evidence/renderstack-blend-query-native.json.
            float3 position = math.saturate(localPosition + 0.5f);
            float bottomNear = zone.BottomOpacity.x + (zone.BottomOpacity.y - zone.BottomOpacity.x) * position.x;
            float bottomFar = zone.BottomOpacity.z + (zone.BottomOpacity.w - zone.BottomOpacity.z) * position.x;
            float topNear = zone.TopOpacity.x + (zone.TopOpacity.y - zone.TopOpacity.x) * position.x;
            float topFar = zone.TopOpacity.z + (zone.TopOpacity.w - zone.TopOpacity.z) * position.x;
            float bottom = bottomNear + (bottomFar - bottomNear) * position.z;
            float top = topNear + (topFar - topNear) * position.z;
            return bottom + (top - bottom) * position.y;
        }
    }

    [Token(Token = "0x200023E")]
    private struct PlayerLayer : IEquatable<PlayerLayer>
    {
        [Token(Token = "0x4000FB0")]
        [FieldOffset(Offset = "0x0")]
        public int Start;

        [Token(Token = "0x4000FB1")]
        [FieldOffset(Offset = "0x4")]
        public int Count;

        [Token(Token = "0x4000FB2")]
        [FieldOffset(Offset = "0x8")]
        public float Weight;

        [Token(Token = "0x6000FCA")]
        [Address(RVA = "0x4B4E090", Offset = "0x4B4CA90", VA = "0x184B4E090", Slot = "4")]
        public bool Equals(PlayerLayer other)
        {
            // Reimplemented token=0x06000FCA nativeRVA=0x4B4E090.
            // Evidence: evidence/renderstack-blend-query-native.json.
            return Start == other.Start && Count == other.Count && Weight == other.Weight;
        }
    }

    [Token(Token = "0x200023F")]
    public struct BlendData
    {
        [Token(Token = "0x4000FB3")]
        [FieldOffset(Offset = "0x0")]
        public int PropertyIndex;

        [Token(Token = "0x4000FB4")]
        [FieldOffset(Offset = "0x4")]
        public int StateIndex;

        [Token(Token = "0x4000FB5")]
        [FieldOffset(Offset = "0x8")]
        public uint SetMask;

        [Token(Token = "0x4000FB6")]
        [FieldOffset(Offset = "0xC")]
        public uint AddMask;

        [Token(Token = "0x4000FB7")]
        [FieldOffset(Offset = "0x10")]
        public float Opacity;
    }

    [Token(Token = "0x4000F94")]
    [FieldOffset(Offset = "0x10")]
    private NativeArray<ActiveZoneData> _activeZones;

    [Token(Token = "0x4000F95")]
    [FieldOffset(Offset = "0x20")]
    private NativeArray<ActiveVolumeData> _activeVolumes;

    [Token(Token = "0x4000F96")]
    [FieldOffset(Offset = "0x30")]
    private NativeArray<int> _activeCount;

    [Token(Token = "0x4000F97")]
    [FieldOffset(Offset = "0x40")]
    private NativeArray<uint> _closedMasks;

    [Token(Token = "0x4000F98")]
    [FieldOffset(Offset = "0x50")]
    private NativeList<BlendData> _blends;

    [Token(Token = "0x4000F99")]
    [FieldOffset(Offset = "0x58")]
    private NativeList<PlayerLayer> _players;

    [Token(Token = "0x1700066B")]
    public NativeList<BlendData> Blends
    {
        [Token(Token = "0x6000FBB")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000FBB nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-blend-query-native.json.
            return _blends;
        }
    }

    [Token(Token = "0x6000FB9")]
    [Address(RVA = "0x4B4C370", Offset = "0x4B4AD70", VA = "0x184B4C370")]
    private static int CompareActiveVolumes(ActiveVolumeData left, ActiveVolumeData right)
    {
        // Reimplemented token=0x06000FB9 nativeRVA=0x4B4C370.
        // Evidence: evidence/renderstack-blend-query-native.json.
        if (left.Priority != right.Priority)
        {
            return left.Priority > right.Priority ? -1 : 1;
        }
        if (left.WorldVolume == right.WorldVolume)
        {
            return left.Index.CompareTo(right.Index);
        }
        return left.WorldVolume < right.WorldVolume ? -1 : 1;
    }

    [Token(Token = "0x6000FBA")]
    [Address(RVA = "0x4B4C3D0", Offset = "0x4B4ADD0", VA = "0x184B4C3D0")]
    private static float EdgeOpacity(float3 localPosition, float3 scale, float invBlendDistanceSq)
    {
        // Reimplemented token=0x06000FBA nativeRVA=0x4B4C3D0.
        // Evidence: evidence/renderstack-blend-query-native.json.
        float3 outside = math.abs(localPosition) - 0.5f;
        if (invBlendDistanceSq <= 0f)
        {
            return outside.x > 0f || outside.y > 0f || outside.z > 0f ? -1f : 1f;
        }
        float3 distance = math.max(outside, 0f) * scale;
        float distanceSq = ((distance.y * distance.y + distance.x * distance.x) + distance.z * distance.z) * invBlendDistanceSq;
        return distanceSq > 1f ? -1f : 1f - (float)Math.Sqrt(distanceSq);
    }

    [Token(Token = "0x6000FBC")]
    [Address(RVA = "0x4B4C520", Offset = "0x4B4AF20", VA = "0x184B4C520")]
    public void Prepare(int volumeCount, int stateCount, int propertyCount, bool resetZones)
    {
        // Reimplemented token=0x06000FBC nativeRVA=0x4B4C520.
        // Evidence: evidence/renderstack-blend-query-native.json.
        if (!_activeZones.IsCreated || _activeZones.Length != volumeCount)
        {
            NativeArrayUtils.Resize(ref _activeZones, volumeCount, 0, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
            NativeArrayUtils.Resize(ref _activeVolumes, volumeCount, 0, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        }
        if (!_activeCount.IsCreated)
        {
            _activeCount = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        }
        if (!_players.IsCreated)
        {
            _players = new NativeList<PlayerLayer>(Allocator.Persistent);
        }
        if (!_closedMasks.IsCreated || _closedMasks.Length != stateCount)
        {
            NativeArrayUtils.Resize(ref _closedMasks, stateCount, 0, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        }
        if (_blends.IsCreated)
        {
            _blends.Clear();
            if (_blends.Capacity < propertyCount)
            {
                _blends.Capacity = propertyCount;
            }
        }
        else
        {
            _blends = new NativeList<BlendData>(propertyCount, Allocator.Persistent);
        }
        if (resetZones)
        {
            for (int i = 0; i < _activeZones.Length; i++)
            {
                _activeZones[i] = new ActiveZoneData
                {
                    WorldVolume = -1f,
                    Opacity = 0f,
                    ZoneIndex = int.MaxValue,
                };
            }
            _activeCount[0] = 0;
        }
    }

    [Token(Token = "0x6000FBD")]
    [Address(RVA = "0x4B4CA60", Offset = "0x4B4B460", VA = "0x184B4CA60")]
    public bool SetPlayers(IReadOnlyList<VolumePropertySet.PlayerRange> players)
    {
        // Reimplemented token=0x06000FBD nativeRVA=0x4B4CA60.
        // Evidence: evidence/renderstack-blend-query-native.json.
        int previousCount = _players.Length;
        bool changed = previousCount != players.Count;
        _players.Resize(players.Count, NativeArrayOptions.UninitializedMemory);
        for (int i = 0; i < players.Count; i++)
        {
            VolumePropertySet.PlayerRange player = players[i];
            PlayerLayer layer = new PlayerLayer
            {
                Start = player.Range.Start,
                Count = player.Range.Count,
                Weight = player.Volume.Weight,
            };
            changed |= !layer.Equals(_players[i]);
            _players[i] = layer;
        }
        return changed;
    }

    [Token(Token = "0x6000FBE")]
    [Address(RVA = "0x4B4CDC0", Offset = "0x4B4B7C0", VA = "0x184B4CDC0")]
    public void Resolve(VolumeSpatialData spatial, VolumePropertySet properties, float3 position, int hitCount, bool queryZones)
    {
        // Reimplemented token=0x06000FBE nativeRVA=0x4B4CDC0.
        // Evidence: evidence/renderstack-blend-query-native.json.
        _blends.Clear();
        ResolveJob job = new ResolveJob
        {
            Position = position,
            GlobalRange = properties.GlobalRange,
            Players = _players.AsArray(),
            QueryZones = queryZones,
            VolumeHitCount = hitCount,
            VolumeHits = spatial.Hits,
            Volumes = spatial.Volumes,
            Zones = spatial.Zones,
            Properties = properties.Data,
            ZoneBounds = spatial.ZoneBounds,
            ActiveZones = _activeZones,
            ActiveVolumes = _activeVolumes,
            ActiveVolumeCount = _activeCount,
            ClosedMasks = _closedMasks,
            UsedFieldCount = properties.FieldCount,
            Blends = _blends,
        };
        job.Run();
    }

    [Token(Token = "0x6000FBF")]
    [Address(RVA = "0x4B4D130", Offset = "0x4B4BB30", VA = "0x184B4D130", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06000FBF nativeRVA=0x4B4D130.
        // Evidence: evidence/renderstack-blend-query-native.json.
        NativeArrayUtils.Dispose(ref _activeZones);
        NativeArrayUtils.Dispose(ref _activeVolumes);
        NativeArrayUtils.Dispose(ref _activeCount);
        NativeArrayUtils.Dispose(ref _closedMasks);
        if (_blends.IsCreated)
        {
            _blends.Dispose();
        }
        _blends = default;
        if (_players.IsCreated)
        {
            _players.Dispose();
        }
        _players = default;
    }

    [Token(Token = "0x6000FC0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VolumeBlendQuery()
    {
        // Reimplemented token=0x06000FC0 nativeRVA=0x6C2000.
        // Evidence: evidence/renderstack-blend-query-native.json.
    }
}
