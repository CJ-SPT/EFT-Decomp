// Reviewed spatial volume preparation, search orchestration and update behavior.
// Evidence: evidence/renderstack-spatial-data-recovery.json; existing Version leaves retain their own proof below.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000254")]
internal sealed class VolumeSpatialData : IDisposable
{
    [Token(Token = "0x2000255")]
    public struct VolumeData
    {
        [Token(Token = "0x4000FFB")]
        [FieldOffset(Offset = "0x0")]
        public int PropertyStart;

        [Token(Token = "0x4000FFC")]
        [FieldOffset(Offset = "0x4")]
        public int PropertyCount;

        [Token(Token = "0x4000FFD")]
        [FieldOffset(Offset = "0x8")]
        public int ZoneStart;

        [Token(Token = "0x4000FFE")]
        [FieldOffset(Offset = "0xC")]
        public int ZoneCount;

        [Token(Token = "0x4000FFF")]
        [FieldOffset(Offset = "0x10")]
        public int Priority;
    }

    [Token(Token = "0x2000256")]
    public struct ZoneData
    {
        [Token(Token = "0x4001000")]
        [FieldOffset(Offset = "0x0")]
        public float4x4 WorldToLocal;

        [Token(Token = "0x4001001")]
        [FieldOffset(Offset = "0x40")]
        public float4 BottomOpacity;

        [Token(Token = "0x4001002")]
        [FieldOffset(Offset = "0x50")]
        public float4 TopOpacity;

        [Token(Token = "0x4001003")]
        [FieldOffset(Offset = "0x60")]
        public float3 Scale;

        [Token(Token = "0x4001004")]
        [FieldOffset(Offset = "0x6C")]
        public float WorldVolume;

        [Token(Token = "0x4001005")]
        [FieldOffset(Offset = "0x70")]
        public float InvBlendDistanceSq;

        [Token(Token = "0x4001006")]
        [FieldOffset(Offset = "0x74")]
        public int VolumeIndex;

        [Token(Token = "0x4001007")]
        [FieldOffset(Offset = "0x78")]
        public int ZoneIndex;

        [Token(Token = "0x4001008")]
        [FieldOffset(Offset = "0x7C")]
        public byte AllOpaque;
    }

    [Token(Token = "0x2000257")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct PrepareZonesJob : IJobParallelForTransform
    {
        [Token(Token = "0x4001009")]
        [FieldOffset(Offset = "0x0")]
        [ReadOnly]
        public NativeArray<float> BlendDistances;

        [Token(Token = "0x400100A")]
        [FieldOffset(Offset = "0x10")]
        public NativeArray<ZoneData> Zones;

        [Token(Token = "0x400100B")]
        [FieldOffset(Offset = "0x20")]
        [WriteOnly]
        public NativeArray<FastBoundingSearch.Aabb> Bounds;

        [Token(Token = "0x400100C")]
        [FieldOffset(Offset = "0x30")]
        [WriteOnly]
        public NativeArray<byte> Errors;

        [Token(Token = "0x600105E")]
        [Address(RVA = "0x4B550A0", Offset = "0x4B53AA0", VA = "0x184B550A0", Slot = "4")]
        public void Execute(int index, TransformAccess transform)
        {
            // Reimplemented token=0x0600105E; native variants in evidence/renderstack-spatial-data-native.json.
            // Evidence: evidence/renderstack-spatial-data-recovery.json.
            ZoneData zone = Zones[index];
            if (
                VolumeZoneGeometry.TryCreate(
                    transform.localToWorldMatrix,
                    transform.worldToLocalMatrix,
                    BlendDistances[index],
                    zone.BottomOpacity,
                    zone.TopOpacity,
                    out VolumeZoneGeometry.Data data,
                    out VolumeZoneGeometry.Error error
                )
            )
            {
                Zones[index] = CreateZone(zone.VolumeIndex, zone.ZoneIndex, in data);
                Bounds[index] = new FastBoundingSearch.Aabb { Min = data.Min, Max = data.Max };
                Errors[index] = 0;
            }
            else
            {
                Errors[index] = (byte)error;
            }
        }
    }

    [Token(Token = "0x2000258")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct FindErrorJob : IJob
    {
        [Token(Token = "0x400100D")]
        [FieldOffset(Offset = "0x0")]
        [ReadOnly]
        public NativeArray<byte> Errors;

        [Token(Token = "0x400100E")]
        [FieldOffset(Offset = "0x10")]
        public NativeArray<int> Result;

        [Token(Token = "0x600105F")]
        [Address(RVA = "0x4B55480", Offset = "0x4B53E80", VA = "0x184B55480", Slot = "4")]
        public void Execute()
        {
            // Reimplemented token=0x0600105F; native variants in evidence/renderstack-spatial-data-native.json.
            // Evidence: evidence/renderstack-spatial-data-recovery.json.
            Result[0] = -1;
            for (int index = 0; index < Errors.Length; index++)
            {
                if (Errors[index] != 0)
                {
                    Result[0] = index;
                    return;
                }
            }
        }
    }

    [Token(Token = "0x2000259")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct BuildBoundsJob : IJob
    {
        [Token(Token = "0x400100F")]
        [FieldOffset(Offset = "0x0")]
        [ReadOnly]
        public NativeArray<VolumeData> Volumes;

        [Token(Token = "0x4001010")]
        [FieldOffset(Offset = "0x10")]
        [ReadOnly]
        public NativeArray<FastBoundingSearch.Aabb> Zones;

        [Token(Token = "0x4001011")]
        [FieldOffset(Offset = "0x20")]
        [WriteOnly]
        public NativeArray<FastBoundingSearch.Aabb> Bounds;

        [Token(Token = "0x6001060")]
        [Address(RVA = "0x4B554C0", Offset = "0x4B53EC0", VA = "0x184B554C0", Slot = "4")]
        public void Execute()
        {
            // Reimplemented token=0x06001060; native variants in evidence/renderstack-spatial-data-native.json.
            // Evidence: evidence/renderstack-spatial-data-recovery.json.
            for (int index = 0; index < Volumes.Length; index++)
            {
                Bounds[index] = GetBounds(Volumes[index], Zones);
            }
        }
    }

    [Token(Token = "0x4000FEC")]
    private const int PrepareBatchSize = 64;

    [Token(Token = "0x4000FED")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<RenderStackVolumeZone> _zones;

    [Token(Token = "0x4000FEE")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<RenderStackVolumeZone, int> _zoneIndices;

    [Token(Token = "0x4000FEF")]
    [FieldOffset(Offset = "0x20")]
    private FastBoundingSearch _volumeSearch;

    [Token(Token = "0x4000FF0")]
    [FieldOffset(Offset = "0x28")]
    private NativeArray<VolumeData> _volumeData;

    [Token(Token = "0x4000FF1")]
    [FieldOffset(Offset = "0x38")]
    private NativeArray<ZoneData> _zoneData;

    [Token(Token = "0x4000FF2")]
    [FieldOffset(Offset = "0x48")]
    private NativeArray<float> _blendDistances;

    [Token(Token = "0x4000FF3")]
    [FieldOffset(Offset = "0x58")]
    private NativeArray<FastBoundingSearch.Aabb> _volumeBounds;

    [Token(Token = "0x4000FF4")]
    [FieldOffset(Offset = "0x68")]
    private NativeArray<FastBoundingSearch.Aabb> _zoneBounds;

    [Token(Token = "0x4000FF5")]
    [FieldOffset(Offset = "0x78")]
    private NativeArray<byte> _zoneErrors;

    [Token(Token = "0x4000FF6")]
    [FieldOffset(Offset = "0x88")]
    private NativeArray<int> _firstError;

    [Token(Token = "0x4000FF7")]
    [FieldOffset(Offset = "0x98")]
    private TransformAccessArray _transforms;

    [Token(Token = "0x4000FF8")]
    [FieldOffset(Offset = "0xA0")]
    private Transform[] _transformBuffer;

    [Token(Token = "0x4000FF9")]
    [FieldOffset(Offset = "0xA8")]
    private bool _valid;

    [Token(Token = "0x4000FFA")]
    [FieldOffset(Offset = "0xAC")]
    [CompilerGenerated]
    private uint Version__BackingField;

    [Token(Token = "0x17000680")]
    public NativeArray<VolumeData> Volumes
    {
        [Token(Token = "0x6001044")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870")]
        get
        {
            // Reimplemented token=0x06001044; native variants in evidence/renderstack-spatial-data-native.json.
            // Evidence: evidence/renderstack-spatial-data-recovery.json.
            return _volumeData;
        }
    }

    [Token(Token = "0x17000681")]
    public NativeArray<ZoneData> Zones
    {
        [Token(Token = "0x6001045")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
        get
        {
            // Reimplemented token=0x06001045; native variants in evidence/renderstack-spatial-data-native.json.
            // Evidence: evidence/renderstack-spatial-data-recovery.json.
            return _zoneData;
        }
    }

    [Token(Token = "0x17000682")]
    public NativeArray<FastBoundingSearch.Aabb> ZoneBounds
    {
        [Token(Token = "0x6001046")]
        [Address(RVA = "0x2221380", Offset = "0x221FD80", VA = "0x182221380")]
        get
        {
            // Reimplemented token=0x06001046; native variants in evidence/renderstack-spatial-data-native.json.
            // Evidence: evidence/renderstack-spatial-data-recovery.json.
            return _zoneBounds;
        }
    }

    [Token(Token = "0x17000683")]
    public NativeArray<int> Hits
    {
        [Token(Token = "0x6001047")]
        [Address(RVA = "0x4B52800", Offset = "0x4B51200", VA = "0x184B52800")]
        get
        {
            // Reimplemented token=0x06001047; native variants in evidence/renderstack-spatial-data-native.json.
            // Evidence: evidence/renderstack-spatial-data-recovery.json.
            return _volumeSearch.Hits;
        }
    }

    [Token(Token = "0x17000684")]
    public int ZoneCount
    {
        [Token(Token = "0x6001048")]
        [Address(RVA = "0x4B52830", Offset = "0x4B51230", VA = "0x184B52830")]
        get
        {
            // Reimplemented token=0x06001048; native variants in evidence/renderstack-spatial-data-native.json.
            // Evidence: evidence/renderstack-spatial-data-recovery.json.
            return _zones.Count;
        }
    }

    [Token(Token = "0x17000685")]
    public uint Version
    {
        [Token(Token = "0x6001049")]
        [Address(RVA = "0x729910", Offset = "0x728310", VA = "0x180729910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001049 nativeRVA=0x729910.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Version__BackingField;
        }
        [Token(Token = "0x600104A")]
        [Address(RVA = "0x729920", Offset = "0x728320", VA = "0x180729920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600104A nativeRVA=0x729920.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Version__BackingField = value;
        }
    }

    [Token(Token = "0x600104B")]
    [Address(RVA = "0x4B52880", Offset = "0x4B51280", VA = "0x184B52880")]
    public void Build(IReadOnlyList<RenderStackVolume> volumes, VolumePropertySet.Range[] ranges)
    {
        // Reimplemented token=0x0600104B; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        _valid = false;
        ClearZones();
        int zoneCount = 0;
        foreach (RenderStackVolume volume in volumes)
        {
            if (volume.IsLocal)
            {
                zoneCount = unchecked(zoneCount + volume.Zones.Count);
            }
        }
        ResizeData(volumes.Count, zoneCount);
        FillData(volumes, ranges);
        PrepareZones();
        Version = unchecked(Version + 1);
        _valid = true;
    }

    [Token(Token = "0x600104C")]
    [Address(RVA = "0x27D4010", Offset = "0x27D2A10", VA = "0x1827D4010")]
    public void Invalidate()
    {
        // Reimplemented token=0x0600104C; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        _valid = false;
    }

    [Token(Token = "0x600104D")]
    [Address(RVA = "0x4B52B60", Offset = "0x4B51560", VA = "0x184B52B60")]
    public bool Contains(RenderStackVolumeZone zone)
    {
        // Reimplemented token=0x0600104D; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        return _zoneIndices.ContainsKey(zone);
    }

    [Token(Token = "0x600104E")]
    [Address(RVA = "0x4B52BE0", Offset = "0x4B515E0", VA = "0x184B52BE0")]
    public int Find(float3 position)
    {
        // Reimplemented token=0x0600104E; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        _volumeSearch.Find(position);
        return _volumeSearch.HitsCount;
    }

    [Token(Token = "0x600104F")]
    [Address(RVA = "0x4B52C40", Offset = "0x4B51640", VA = "0x184B52C40")]
    public void Rebuild()
    {
        // Reimplemented token=0x0600104F; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        PrepareZones();
        Version = unchecked(Version + 1);
    }

    [Token(Token = "0x6001050")]
    [Address(RVA = "0x4B52C60", Offset = "0x4B51660", VA = "0x184B52C60", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06001050; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        _valid = false;
        ClearZones();
        _volumeSearch?.Dispose();
        _volumeSearch = null;
        if (_volumeData.IsCreated)
        {
            _volumeData.Dispose();
            _volumeData = default;
        }
        if (_zoneData.IsCreated)
        {
            _zoneData.Dispose();
            _zoneData = default;
        }
        if (_blendDistances.IsCreated)
        {
            _blendDistances.Dispose();
            _blendDistances = default;
        }
        if (_volumeBounds.IsCreated)
        {
            _volumeBounds.Dispose();
            _volumeBounds = default;
        }
        if (_zoneBounds.IsCreated)
        {
            _zoneBounds.Dispose();
            _zoneBounds = default;
        }
        if (_zoneErrors.IsCreated)
        {
            _zoneErrors.Dispose();
            _zoneErrors = default;
        }
        if (_firstError.IsCreated)
        {
            _firstError.Dispose();
            _firstError = default;
        }
        if (_transforms.isCreated)
        {
            _transforms.Dispose();
        }
        _transformBuffer = Array.Empty<Transform>();
    }

    [Token(Token = "0x6001051")]
    [Address(RVA = "0x4B52FD0", Offset = "0x4B519D0", VA = "0x184B52FD0")]
    private void FillData(IReadOnlyList<RenderStackVolume> volumes, VolumePropertySet.Range[] ranges)
    {
        // Reimplemented token=0x06001051; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        int zoneStart = 0;
        for (int volumeIndex = 0; volumeIndex < volumes.Count; volumeIndex++)
        {
            RenderStackVolume volume = volumes[volumeIndex];
            VolumePropertySet.Range range = ranges[volumeIndex];
            _volumeData[volumeIndex] = new VolumeData
            {
                PropertyStart = range.Start,
                PropertyCount = range.Count,
                ZoneStart = zoneStart,
                ZoneCount = volume.IsLocal ? volume.Zones.Count : 0,
                Priority = volume.Priority,
            };
            if (volume.IsLocal)
            {
                for (int zoneIndex = 0; zoneIndex < volume.Zones.Count; zoneIndex++)
                {
                    RenderStackVolumeZone zone = volume.Zones[zoneIndex];
                    _zones.Add(zone);
                    int index = unchecked(zoneStart + zoneIndex);
                    _zoneIndices.Add(zone, index);
                    zone.BlendChanged += UpdateBlend;
                    zone.GeometryChanged += UpdateZone;
                    _transformBuffer[index] = zone.transform;
                    _blendDistances[index] = zone.BlendDistance;
                    _zoneData[index] = new ZoneData
                    {
                        BottomOpacity = zone.BottomOpacity,
                        TopOpacity = zone.TopOpacity,
                        VolumeIndex = volumeIndex,
                        ZoneIndex = zoneIndex,
                    };
                }
                zoneStart = unchecked(zoneStart + volume.Zones.Count);
            }
        }
        _transforms.SetTransforms(_transformBuffer);
    }

    [Token(Token = "0x6001052")]
    [Address(RVA = "0x4B534F0", Offset = "0x4B51EF0", VA = "0x184B534F0")]
    private void ResizeData(int volumeCount, int zoneCount)
    {
        // Reimplemented token=0x06001052; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        Resize(ref _volumeData, volumeCount);
        Resize(ref _zoneData, zoneCount);
        Resize(ref _blendDistances, zoneCount);
        Resize(ref _volumeBounds, volumeCount);
        Resize(ref _zoneBounds, zoneCount);
        Resize(ref _zoneErrors, zoneCount);
        Resize(ref _firstError, 1);
        if (_transformBuffer.Length != zoneCount)
        {
            _transformBuffer = new Transform[zoneCount];
        }
        if (_zones.Capacity < zoneCount)
        {
            _zones.Capacity = zoneCount;
        }
        if (!_transforms.isCreated || _transforms.capacity < zoneCount)
        {
            if (_transforms.isCreated)
            {
                _transforms.Dispose();
            }
            _transforms = new TransformAccessArray(Math.Max(1, zoneCount));
        }
        if (_volumeSearch == null || _volumeSearch.Capacity < volumeCount)
        {
            _volumeSearch?.Dispose();
            _volumeSearch = new FastBoundingSearch(volumeCount, false, Allocator.Persistent);
        }
    }

    [Token(Token = "0x6001053")]
    [Address(RVA = "0x4B53AA0", Offset = "0x4B524A0", VA = "0x184B53AA0")]
    private void PrepareZones()
    {
        // Reimplemented token=0x06001053; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        if (_zones.Count != 0)
        {
            new PrepareZonesJob
            {
                BlendDistances = _blendDistances,
                Zones = _zoneData,
                Bounds = _zoneBounds,
                Errors = _zoneErrors,
            }
                .ScheduleReadOnly(_transforms, PrepareBatchSize)
                .Complete();
            new FindErrorJob { Errors = _zoneErrors, Result = _firstError }.Run();
            int index = _firstError[0];
            if (index >= 0)
            {
                VolumeZoneGeometry.Error error = (VolumeZoneGeometry.Error)_zoneErrors[index];
                string zoneName = _zones[index].name;
                throw new InvalidOperationException("Volume zone " + zoneName + " has " + VolumeZoneGeometry.Message(error));
            }
        }
        BuildBounds();
    }

    [Token(Token = "0x6001054")]
    [Address(RVA = "0x4B53F30", Offset = "0x4B52930", VA = "0x184B53F30")]
    private void BuildBounds()
    {
        // Reimplemented token=0x06001054; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        new BuildBoundsJob
        {
            Volumes = _volumeData,
            Zones = _zoneBounds,
            Bounds = _volumeBounds,
        }.Run();
        _volumeSearch.SetAll(_volumeBounds);
    }

    [Token(Token = "0x6001055")]
    [Address(RVA = "0x4B541B0", Offset = "0x4B52BB0", VA = "0x184B541B0")]
    private void UpdateVolumeBounds(int volumeIndex)
    {
        // Reimplemented token=0x06001055; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        FastBoundingSearch.Aabb bounds = GetBounds(_volumeData[volumeIndex], _zoneBounds);
        _volumeBounds[volumeIndex] = bounds;
        _volumeSearch.Set(volumeIndex, in bounds.Min, in bounds.Max);
    }

    [Token(Token = "0x6001056")]
    [Address(RVA = "0x4B54260", Offset = "0x4B52C60", VA = "0x184B54260")]
    private void ClearZones()
    {
        // Reimplemented token=0x06001056; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        foreach (RenderStackVolumeZone zone in _zones)
        {
            if (zone)
            {
                zone.BlendChanged -= UpdateBlend;
                zone.GeometryChanged -= UpdateZone;
            }
        }
        _zones.Clear();
        _zoneIndices.Clear();
    }

    [Token(Token = "0x6001057")]
    [Address(RVA = "0x4B545B0", Offset = "0x4B52FB0", VA = "0x184B545B0")]
    private void UpdateBlend(RenderStackVolumeZone source)
    {
        // Reimplemented token=0x06001057; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        if (!_valid || !_zoneIndices.TryGetValue(source, out int index))
        {
            return;
        }
        ZoneData zone = _zoneData[index];
        zone.BottomOpacity = source.BottomOpacity;
        zone.TopOpacity = source.TopOpacity;
        zone.AllOpaque = source.AllOpaque;
        _zoneData[index] = zone;
        Version = unchecked(Version + 1);
    }

    [Token(Token = "0x6001058")]
    [Address(RVA = "0x4B548E0", Offset = "0x4B532E0", VA = "0x184B548E0")]
    private void UpdateZone(RenderStackVolumeZone source, VolumeZoneGeometry.Data data)
    {
        // Reimplemented token=0x06001058; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        if (!_valid || !_zoneIndices.TryGetValue(source, out int index))
        {
            return;
        }
        ZoneData previous = _zoneData[index];
        _zoneData[index] = CreateZone(previous.VolumeIndex, previous.ZoneIndex, in data);
        _blendDistances[index] = source.BlendDistance;
        _zoneBounds[index] = new FastBoundingSearch.Aabb { Min = data.Min, Max = data.Max };
        UpdateVolumeBounds(previous.VolumeIndex);
        Version = unchecked(Version + 1);
    }

    [Token(Token = "0x6001059")]
    [Address(RVA = "0x4B54C50", Offset = "0x4B53650", VA = "0x184B54C50")]
    private static FastBoundingSearch.Aabb GetBounds(VolumeData volume, NativeArray<FastBoundingSearch.Aabb> zones)
    {
        // Reimplemented token=0x06001059; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        FastBoundingSearch.Aabb bounds = EmptyBounds();
        int end = unchecked(volume.ZoneStart + volume.ZoneCount);
        for (int index = volume.ZoneStart; index < end; index++)
        {
            FastBoundingSearch.Aabb zone = zones[index];
            bounds.Min = math.min(bounds.Min, zone.Min);
            bounds.Max = math.max(bounds.Max, zone.Max);
        }
        return bounds;
    }

    [Token(Token = "0x600105A")]
    [Address(RVA = "0x4B54DE0", Offset = "0x4B537E0", VA = "0x184B54DE0")]
    private static FastBoundingSearch.Aabb EmptyBounds()
    {
        // Reimplemented token=0x0600105A; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        return new FastBoundingSearch.Aabb { Min = new float3(float.PositiveInfinity), Max = new float3(float.NegativeInfinity) };
    }

    [Token(Token = "0x600105B")]
    private static void Resize<T>(ref NativeArray<T> data, int length)
        where T : struct
    {
        // Reimplemented token=0x0600105B; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        if (data.IsCreated && data.Length == length)
        {
            return;
        }
        if (data.IsCreated)
        {
            data.Dispose();
        }
        data = new NativeArray<T>(length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
    }

    [Token(Token = "0x600105C")]
    [Address(RVA = "0x4B54E20", Offset = "0x4B53820", VA = "0x184B54E20")]
    private static ZoneData CreateZone(int volumeIndex, int zoneIndex, in VolumeZoneGeometry.Data source)
    {
        // Reimplemented token=0x0600105C; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        return new ZoneData
        {
            WorldToLocal = source.WorldToLocal,
            BottomOpacity = source.BottomOpacity,
            TopOpacity = source.TopOpacity,
            Scale = source.Scale,
            WorldVolume = source.WorldVolume,
            InvBlendDistanceSq = source.InvBlendDistanceSq,
            VolumeIndex = volumeIndex,
            ZoneIndex = zoneIndex,
            AllOpaque = source.AllOpaque,
        };
    }

    [Token(Token = "0x600105D")]
    [Address(RVA = "0x4B54EA0", Offset = "0x4B538A0", VA = "0x184B54EA0")]
    public VolumeSpatialData()
    {
        // Reimplemented token=0x0600105D; native variants in evidence/renderstack-spatial-data-native.json.
        // Evidence: evidence/renderstack-spatial-data-recovery.json.
        _zones = new List<RenderStackVolumeZone>();
        _zoneIndices = new Dictionary<RenderStackVolumeZone, int>();
        _transformBuffer = Array.Empty<Transform>();
    }
}
