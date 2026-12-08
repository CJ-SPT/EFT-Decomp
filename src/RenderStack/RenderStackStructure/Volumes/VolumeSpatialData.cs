// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105E token=0x600105E RVA=0x4B550A0");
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105F token=0x600105F RVA=0x4B55480");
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001060 token=0x6001060 RVA=0x4B554C0");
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001044 token=0x6001044 RVA=0xCE8870"); }
    }

    [Token(Token = "0x17000681")]
    public NativeArray<ZoneData> Zones
    {
        [Token(Token = "0x6001045")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001045 token=0x6001045 RVA=0xF21D40"); }
    }

    [Token(Token = "0x17000682")]
    public NativeArray<FastBoundingSearch.Aabb> ZoneBounds
    {
        [Token(Token = "0x6001046")]
        [Address(RVA = "0x2221380", Offset = "0x221FD80", VA = "0x182221380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001046 token=0x6001046 RVA=0x2221380"); }
    }

    [Token(Token = "0x17000683")]
    public NativeArray<int> Hits
    {
        [Token(Token = "0x6001047")]
        [Address(RVA = "0x4B52800", Offset = "0x4B51200", VA = "0x184B52800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001047 token=0x6001047 RVA=0x4B52800"); }
    }

    [Token(Token = "0x17000684")]
    public int ZoneCount
    {
        [Token(Token = "0x6001048")]
        [Address(RVA = "0x4B52830", Offset = "0x4B51230", VA = "0x184B52830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001048 token=0x6001048 RVA=0x4B52830"); }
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104B token=0x600104B RVA=0x4B52880");
    }

    [Token(Token = "0x600104C")]
    [Address(RVA = "0x27D4010", Offset = "0x27D2A10", VA = "0x1827D4010")]
    public void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104C token=0x600104C RVA=0x27D4010");
    }

    [Token(Token = "0x600104D")]
    [Address(RVA = "0x4B52B60", Offset = "0x4B51560", VA = "0x184B52B60")]
    public bool Contains(RenderStackVolumeZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104D token=0x600104D RVA=0x4B52B60");
    }

    [Token(Token = "0x600104E")]
    [Address(RVA = "0x4B52BE0", Offset = "0x4B515E0", VA = "0x184B52BE0")]
    public int Find(float3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104E token=0x600104E RVA=0x4B52BE0");
    }

    [Token(Token = "0x600104F")]
    [Address(RVA = "0x4B52C40", Offset = "0x4B51640", VA = "0x184B52C40")]
    public void Rebuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104F token=0x600104F RVA=0x4B52C40");
    }

    [Token(Token = "0x6001050")]
    [Address(RVA = "0x4B52C60", Offset = "0x4B51660", VA = "0x184B52C60", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001050 token=0x6001050 RVA=0x4B52C60");
    }

    [Token(Token = "0x6001051")]
    [Address(RVA = "0x4B52FD0", Offset = "0x4B519D0", VA = "0x184B52FD0")]
    private void FillData(IReadOnlyList<RenderStackVolume> volumes, VolumePropertySet.Range[] ranges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001051 token=0x6001051 RVA=0x4B52FD0");
    }

    [Token(Token = "0x6001052")]
    [Address(RVA = "0x4B534F0", Offset = "0x4B51EF0", VA = "0x184B534F0")]
    private void ResizeData(int volumeCount, int zoneCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001052 token=0x6001052 RVA=0x4B534F0");
    }

    [Token(Token = "0x6001053")]
    [Address(RVA = "0x4B53AA0", Offset = "0x4B524A0", VA = "0x184B53AA0")]
    private void PrepareZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001053 token=0x6001053 RVA=0x4B53AA0");
    }

    [Token(Token = "0x6001054")]
    [Address(RVA = "0x4B53F30", Offset = "0x4B52930", VA = "0x184B53F30")]
    private void BuildBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001054 token=0x6001054 RVA=0x4B53F30");
    }

    [Token(Token = "0x6001055")]
    [Address(RVA = "0x4B541B0", Offset = "0x4B52BB0", VA = "0x184B541B0")]
    private void UpdateVolumeBounds(int volumeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001055 token=0x6001055 RVA=0x4B541B0");
    }

    [Token(Token = "0x6001056")]
    [Address(RVA = "0x4B54260", Offset = "0x4B52C60", VA = "0x184B54260")]
    private void ClearZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001056 token=0x6001056 RVA=0x4B54260");
    }

    [Token(Token = "0x6001057")]
    [Address(RVA = "0x4B545B0", Offset = "0x4B52FB0", VA = "0x184B545B0")]
    private void UpdateBlend(RenderStackVolumeZone source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001057 token=0x6001057 RVA=0x4B545B0");
    }

    [Token(Token = "0x6001058")]
    [Address(RVA = "0x4B548E0", Offset = "0x4B532E0", VA = "0x184B548E0")]
    private void UpdateZone(RenderStackVolumeZone source, VolumeZoneGeometry.Data data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001058 token=0x6001058 RVA=0x4B548E0");
    }

    [Token(Token = "0x6001059")]
    [Address(RVA = "0x4B54C50", Offset = "0x4B53650", VA = "0x184B54C50")]
    private static FastBoundingSearch.Aabb GetBounds(VolumeData volume, NativeArray<FastBoundingSearch.Aabb> zones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001059 token=0x6001059 RVA=0x4B54C50");
    }

    [Token(Token = "0x600105A")]
    [Address(RVA = "0x4B54DE0", Offset = "0x4B537E0", VA = "0x184B54DE0")]
    private static FastBoundingSearch.Aabb EmptyBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105A token=0x600105A RVA=0x4B54DE0");
    }

    [Token(Token = "0x600105B")]
    private static void Resize<T>(ref NativeArray<T> data, int length)
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105B token=0x600105B RVA=unavailable");
    }

    [Token(Token = "0x600105C")]
    [Address(RVA = "0x4B54E20", Offset = "0x4B53820", VA = "0x184B54E20")]
    private static ZoneData CreateZone(int volumeIndex, int zoneIndex, in VolumeZoneGeometry.Data source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105C token=0x600105C RVA=0x4B54E20");
    }

    [Token(Token = "0x600105D")]
    [Address(RVA = "0x4B54EA0", Offset = "0x4B538A0", VA = "0x184B54EA0")]
    public VolumeSpatialData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105D token=0x600105D RVA=0x4B54EA0");
    }
}
