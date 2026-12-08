"""Reviewed original frustum fallback, storage, job and direct-call bodies."""
from pathlib import Path
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
SOURCE='RenderStackStructure/Core/Collections/FastFrustumSearch.cs'
NATIVE='evidence/renderstack-frustum-search-native.json'
PROOF='evidence/renderstack-frustum-search-recovery.json'
UNKNOWN={0x1A4E,0x1A54,0x1A56}
BODIES={
0x1A36:'return _hits.Indices;',
0x1A37:'return _hits.Count;',
0x1A38:'''_allocator = allocator;
_capacity = math.max(capacity, 64);
_bounds = new AabbStreams(_capacity, allocator, 1);
_hits = new SearchHits(_bounds.Stride, PARALLEL_CHUNK_SIZE, allocator);
Pad(0, _bounds.Stride);
_count = 0;''',
0x1A39:'''_bounds.Dispose();
_hits.Dispose();''',
0x1A3A:'''if (dst == null)
{
    throw new ArgumentNullException(nameof(dst));
}
if (dst._capacity < _count)
{
    throw new ArgumentException("Dest capacity too small");
}
_bounds.CopyTo(dst._bounds, _count);
dst.Pad(_count, dst._count);
dst._count = _count;
dst._hits.Count = 0;''',
0x1A3B:'''if (_count >= _capacity)
{
    return -1;
}
Write(_count, min, max, maxDistance);
return _count++;''',
0x1A3C:'''if ((uint)index >= (uint)_count)
{
    return false;
}
Write(index, min, max, maxDistance);
return true;''',
0x1A3D:'''if ((uint)index >= (uint)_count)
{
    return false;
}
int last = unchecked(_count - 1);
_bounds.Move(index, last);
Pad(last, _count);
_count = last;
return true;''',
0x1A3E:'''Pad(0, _bounds.Stride);
_count = 0;''',
0x1A3F:'return _hits.Results;',
0x1A40:'''unsafe
{
    return Find(planes, CreateLimit(default, null));
}''',
0x1A41:'''unsafe
{
    return Find(planes, CreateLimit(position, _bounds.Stream(MaxDistanceSq)));
}''',
0x1A42:'''unsafe
{
    return ScheduleFind(planes, CreateLimit(default, null), dep);
}''',
0x1A43:'''unsafe
{
    return ScheduleFind(planes, CreateLimit(position, _bounds.Stream(MaxDistanceSq)), dep);
}''',
0x1A44:'''outSearch = null;
if (search._capacity >= requiredCapacity)
{
    return false;
}
int capacity = math.max(unchecked(search._capacity * 2), requiredCapacity);
outSearch = new FastFrustumSearch(capacity, search._allocator);
search.CopyTo(outSearch);
search.Dispose();
return true;''',
0x1A45:'return unchecked(_count + 7) >> 3;',
0x1A46:'''unsafe
{
    if (_count == 0)
    {
        _hits.Count = 0;
    }
    else
    {
        SearchHits.Writer writer = _hits.GetWriter();
        Frustum frustum = CreateFrustum(planes);
        *writer.Count = Query(in frustum, in limit, 0, GroupCount, writer.Lanes, writer.Indices);
    }
    return GetResults();
}''',
0x1A47:'''if (_count == 0)
{
    _hits.Count = 0;
    return dep;
}
Frustum frustum = CreateFrustum(planes);
SearchHits.Writer writer = _hits.GetWriter();
if (_count < PARALLEL_MIN)
{
    QueryJob job = new QueryJob { Frustum = frustum, Limit = limit, GroupCount = GroupCount, Hits = writer, };
    return job.Schedule(dep);
}
int chunks = unchecked(_count + PARALLEL_CHUNK_SIZE - 1) / PARALLEL_CHUNK_SIZE;
ChunkJob chunkJob = new ChunkJob { Frustum = frustum, Limit = limit, GroupCount = GroupCount, ChunkCount = chunks, Hits = writer, };
return chunkJob.Schedule(chunks, 1, dep);''',
0x1A48:'''unsafe
{
    _bounds.Write(index, min, max);
    float square = maxDistance * maxDistance;
    _bounds.Stream(MaxDistanceSq)[index] = square < float.MaxValue ? square : float.MaxValue;
}''',
0x1A49:'''unsafe
{
    _bounds.Fill(start, end, PadValue, -PadValue);
    if (end > start)
    {
        float zero = 0f;
        UnsafeUtility.MemCpyReplicate(_bounds.Stream(MaxDistanceSq) + start, &zero, sizeof(float), unchecked(end - start));
    }
}''',
0x1A4A:'''return new Frustum
{
    Left = CreatePlane(planes[0]),
    Right = CreatePlane(planes[1]),
    Bottom = CreatePlane(planes[2]),
    Top = CreatePlane(planes[3]),
    Near = CreatePlane(planes[4]),
    Far = CreatePlane(planes[5]),
};''',
0x1A4B:'''unsafe
{
    Vector3 normal = plane.normal;
    return new FrustumPlane
    {
        X = _bounds.Stream(normal.x >= 0f ? AabbStreams.MaxX : AabbStreams.MinX),
        Y = _bounds.Stream(normal.y >= 0f ? AabbStreams.MaxY : AabbStreams.MinY),
        Z = _bounds.Stream(normal.z >= 0f ? AabbStreams.MaxZ : AabbStreams.MinZ),
        Normal = new float4(normal.x, normal.y, normal.z, plane.distance),
    };
}''',
0x1A4C:'''return new DistanceLimit
{
    MinX = _bounds.Stream(AabbStreams.MinX),
    MinY = _bounds.Stream(AabbStreams.MinY),
    MinZ = _bounds.Stream(AabbStreams.MinZ),
    MaxX = _bounds.Stream(AabbStreams.MaxX),
    MaxY = _bounds.Stream(AabbStreams.MaxY),
    MaxZ = _bounds.Stream(AabbStreams.MaxZ),
    MaxDistanceSq = maxDistanceSq,
    Position = position,
};''',
0x1A4D:'return Query_00001A2D_0024BurstDirectCall.Invoke(in frustum, in limit, start, end, lanes, hits);',
0x1A4F:'''Frustum snapshot = frustum;
DistanceLimit distance = limit;
int count = 0;
int first = unchecked(start * 2);
int last = unchecked(end * 2);
for (int block = first; block < last; block++)
{
    int limitMask = distance.Inside(block);
    if (limitMask == 0)
    {
        continue;
    }
    float4 left = snapshot.Left.Distance(block);
    float4 right = snapshot.Right.Distance(block);
    int outside = 0;
    for (int lane = 0; lane < 4; lane++)
    {
        if ((((int*)&left)[lane] | ((int*)&right)[lane]) < 0)
        {
            outside |= 1 << lane;
        }
    }
    if (outside == 15)
    {
        continue;
    }
    float4 bottom = snapshot.Bottom.Distance(block);
    float4 top = snapshot.Top.Distance(block);
    float4 near = snapshot.Near.Distance(block);
    float4 far = snapshot.Far.Distance(block);
    int mask = 0;
    for (int lane = 0; lane < 4; lane++)
    {
        int signs = ((int*)&left)[lane] | ((int*)&right)[lane]
            | ((int*)&bottom)[lane] | ((int*)&top)[lane]
            | ((int*)&near)[lane] | ((int*)&far)[lane];
        if (signs >= 0)
        {
            mask |= 1 << lane;
        }
    }
    count = SearchHits.Store4(hits, count, mask & limitMask, unchecked(block * 4));
}
return count;''',
0x1A50:'return QuerySse2(in frustum, in limit, start, end, hits);',
0x1A51:'''unsafe
{
    float4 normal = Normal;
    float4 x = ((float4*)X)[block];
    float4 y = ((float4*)Y)[block];
    float4 z = ((float4*)Z)[block];
    return ((normal.y * y + normal.x * x) + normal.z * z) + normal.w;
}''',
0x1A52:'''unsafe
{
    if (MaxDistanceSq == null)
    {
        return 15;
    }
    float4 x = (((float4*)MaxX)[block] + ((float4*)MinX)[block]) * 0.5f - Position.x;
    float4 y = (((float4*)MaxY)[block] + ((float4*)MinY)[block]) * 0.5f - Position.y;
    float4 z = (((float4*)MaxZ)[block] + ((float4*)MinZ)[block]) * 0.5f - Position.z;
    float4 square = (y * y + x * x) + z * z;
    float4 maximum = ((float4*)MaxDistanceSq)[block];
    int mask = 0;
    for (int lane = 0; lane < 4; lane++)
    {
        if (((float*)&maximum)[lane] >= ((float*)&square)[lane])
        {
            mask |= 1 << lane;
        }
    }
    return mask;
}''',
0x1A53:'''unsafe
{
    _x = plane.X;
    _y = plane.Y;
    _z = plane.Z;
    _nx = new v256(plane.Normal.x);
    _ny = new v256(plane.Normal.y);
    _nz = new v256(plane.Normal.z);
    _d = new v256(plane.Normal.w);
}''',
0x1A55:'''unsafe
{
    _minX = limit.MinX;
    _minY = limit.MinY;
    _minZ = limit.MinZ;
    _maxX = limit.MaxX;
    _maxY = limit.MaxY;
    _maxZ = limit.MaxZ;
    _maxDistanceSq = limit.MaxDistanceSq;
    _x = new v256(limit.Position.x);
    _y = new v256(limit.Position.y);
    _z = new v256(limit.Position.z);
    _half = new v256(0.5f);
}''',
0x1A57:'''unsafe
{
    *Hits.Count = Query(in Frustum, in Limit, 0, GroupCount, Hits.Lanes, Hits.Indices);
}''',
0x1A58:'''unsafe
{
    int start = unchecked(chunk * (PARALLEL_CHUNK_SIZE / 8));
    int end = math.min(unchecked(start + PARALLEL_CHUNK_SIZE / 8), GroupCount);
    int chunkCount = ChunkCount;
    int count = Query(in Frustum, in Limit, start, end, Hits.Lanes, Hits.Indices + unchecked(start * 8));
    Hits.FinishChunk(chunk, chunkCount, count);
}''',
0x1A5D:'''unsafe
{
    if (Pointer == IntPtr.Zero)
    {
        Pointer = BurstCompiler.CompileFunctionPointer<Query_00001A2D_0024PostfixBurstDelegate>(new Query_00001A2D_0024PostfixBurstDelegate(Query)).Value;
    }
    P_0 = Pointer;
}''',
0x1A5E:'''IntPtr pointer = IntPtr.Zero;
GetFunctionPointerDiscard(ref pointer);
return pointer;''',
0x1A5F:'''if (BurstCompiler.IsEnabled)
{
    IntPtr pointer = GetFunctionPointer();
    if (pointer != IntPtr.Zero)
    {
        return ((delegate* unmanaged[Cdecl]<in Frustum, in DistanceLimit, int, int, ulong*, int*, int>)pointer)(
            in frustum, in limit, start, end, lanes, hits);
    }
}
return QuerySse2(in frustum, in limit, start, end, hits);'''
}


def install():
    path=ROOT/'src/RenderStack'/SOURCE;text=path.read_text()
    for low,body in BODIES.items():
        token=0x06000000|low;_,start,end=member_body(text,token)
        text=text[:start]+'{\n// Reimplemented token='+f'0x{token:08X}'+'; native variants in '+NATIVE+'.\n// Evidence: '+PROOF+'.\n'+body+'\n}'+text[end:]
    for name in ['FrustumPlane','Frustum','DistanceLimit']:
        before='private struct '+name+'\n'
        if text.count(before)!=1:raise ValueError('Exact generated argument type source changed')
        text=text.replace(before,'// Original NestedPrivate flag restored in verifier; generated internal Burst ABI requires legal C# visibility.\n    internal struct '+name+'\n')
    text=text.replace('[Optional] [MetadataOffset(Offset = "0x1C3775")] Allocator allocator','Allocator allocator = Allocator.Persistent')
    text=text.replace('[Optional] JobHandle dep','JobHandle dep = default')
    text=text.replace('typeof(RenderStackStructure_002ECore_002ECollections_002EQuery_00001A2D_0024PostfixBurstDelegate)','typeof(Query_00001A2D_0024PostfixBurstDelegate)')
    text=text.replace('// Evidence: evidence/renderstack-leaf-accessors-recovery.json.\n// Original Token', '// Evidence: '+PROOF+'; evidence/renderstack-leaf-accessors-recovery.json.\n// Original Token',1)
    path.write_text(text,encoding='utf-8',newline='\n')


if __name__=='__main__':install()
