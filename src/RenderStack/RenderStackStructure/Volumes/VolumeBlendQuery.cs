// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using Unity.Burst;
using Unity.Collections;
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
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC9 token=0x6000FC9 RVA=0x4B4DFC0");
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC1 token=0x6000FC1 RVA=0x4B4D300");
        }

        [Token(Token = "0x6000FC2")]
        [Address(RVA = "0x4B4D330", Offset = "0x4B4BD30", VA = "0x184B4D330")]
        private void FindVolumes()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC2 token=0x6000FC2 RVA=0x4B4D330");
        }

        [Token(Token = "0x6000FC3")]
        [Address(RVA = "0x4B4D610", Offset = "0x4B4C010", VA = "0x184B4D610")]
        private void AddZone(int zoneIndex, ref int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC3 token=0x6000FC3 RVA=0x4B4D610");
        }

        [Token(Token = "0x6000FC4")]
        [Address(RVA = "0x4B4D970", Offset = "0x4B4C370", VA = "0x184B4D970")]
        private bool Contains(FastBoundingSearch.Aabb bounds)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC4 token=0x6000FC4 RVA=0x4B4D970");
        }

        [Token(Token = "0x6000FC5")]
        [Address(RVA = "0x4B4D9F0", Offset = "0x4B4C3F0", VA = "0x184B4D9F0")]
        private bool IsSorted(int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC5 token=0x6000FC5 RVA=0x4B4D9F0");
        }

        [Token(Token = "0x6000FC6")]
        [Address(RVA = "0x4B4DAE0", Offset = "0x4B4C4E0", VA = "0x184B4DAE0")]
        private void CollectBlends(int volumeCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC6 token=0x6000FC6 RVA=0x4B4DAE0");
        }

        [Token(Token = "0x6000FC7")]
        [Address(RVA = "0x4B4DC60", Offset = "0x4B4C660", VA = "0x184B4DC60")]
        private void CollectRange(int start, int count, float opacity, ref int openFieldCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC7 token=0x6000FC7 RVA=0x4B4DC60");
        }

        [Token(Token = "0x6000FC8")]
        [Address(RVA = "0x4B4DE80", Offset = "0x4B4C880", VA = "0x184B4DE80")]
        private static float Opacity(in VolumeSpatialData.ZoneData zone, float3 localPosition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC8 token=0x6000FC8 RVA=0x4B4DE80");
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCA token=0x6000FCA RVA=0x4B4E090");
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBB token=0x6000FBB RVA=0x7226E0"); }
    }

    [Token(Token = "0x6000FB9")]
    [Address(RVA = "0x4B4C370", Offset = "0x4B4AD70", VA = "0x184B4C370")]
    private static int CompareActiveVolumes(ActiveVolumeData left, ActiveVolumeData right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB9 token=0x6000FB9 RVA=0x4B4C370");
    }

    [Token(Token = "0x6000FBA")]
    [Address(RVA = "0x4B4C3D0", Offset = "0x4B4ADD0", VA = "0x184B4C3D0")]
    private static float EdgeOpacity(float3 localPosition, float3 scale, float invBlendDistanceSq)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBA token=0x6000FBA RVA=0x4B4C3D0");
    }

    [Token(Token = "0x6000FBC")]
    [Address(RVA = "0x4B4C520", Offset = "0x4B4AF20", VA = "0x184B4C520")]
    public void Prepare(int volumeCount, int stateCount, int propertyCount, bool resetZones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBC token=0x6000FBC RVA=0x4B4C520");
    }

    [Token(Token = "0x6000FBD")]
    [Address(RVA = "0x4B4CA60", Offset = "0x4B4B460", VA = "0x184B4CA60")]
    public bool SetPlayers(IReadOnlyList<VolumePropertySet.PlayerRange> players)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBD token=0x6000FBD RVA=0x4B4CA60");
    }

    [Token(Token = "0x6000FBE")]
    [Address(RVA = "0x4B4CDC0", Offset = "0x4B4B7C0", VA = "0x184B4CDC0")]
    public void Resolve(VolumeSpatialData spatial, VolumePropertySet properties, float3 position, int hitCount, bool queryZones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBE token=0x6000FBE RVA=0x4B4CDC0");
    }

    [Token(Token = "0x6000FBF")]
    [Address(RVA = "0x4B4D130", Offset = "0x4B4BB30", VA = "0x184B4D130", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBF token=0x6000FBF RVA=0x4B4D130");
    }

    [Token(Token = "0x6000FC0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VolumeBlendQuery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC0 token=0x6000FC0 RVA=0x6C2000");
    }
}
