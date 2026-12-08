"""Publish or check native-backed RenderStack bounding-search source."""
import argparse
from pathlib import Path
import re

from recover_renderstack_volumes import member_body, normalized as base_normalized

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'src/RenderStack/RenderStackStructure/Core/Collections/FastBoundingSearch.cs'
NATIVE = 'evidence/renderstack-bounding-search-native.json'
BODIES = {
    0x1A0C: 'return _hits.Indices;',
    0x1A0D: 'return _hits.Count;',
    0x1A0E: '''_allocator = allocator;
        _inverseLogic = inverseLogic;
        _capacity = math.max(capacity, 64);
        _padMin = inverseLogic ? -PadValue : PadValue;
        _padMax = -_padMin;
        _bounds = new AabbStreams(_capacity, allocator);
        _hits = new SearchHits(_bounds.Stride, PARALLEL_CHUNK_SIZE, allocator);
        _bounds.Fill(0, _bounds.Stride, _padMin, _padMax);
        _count = 0;''',
    0x1A0F: '''_bounds.Dispose();
        _hits.Dispose();''',
    0x1A10: '''if (dst == null)
        {
            throw new ArgumentNullException(nameof(dst));
        }
        if (dst._capacity < _capacity)
        {
            throw new ArgumentException("Dest capacity too small");
        }
        _bounds.CopyTo(dst._bounds, _count);
        dst._bounds.Fill(_count, dst._count, dst._padMin, dst._padMax);
        dst._count = _count;
        _hits.CopyTo(dst._hits);''',
    0x1A11: '''if (_count >= _capacity)
        {
            return -1;
        }
        _bounds.Write(_count, min, max);
        return _count++;''',
    0x1A12: '''if ((uint)index >= (uint)_count)
        {
            return false;
        }
        _bounds.Write(index, min, max);
        return true;''',
    0x1A13: '''if (bounds.Length > _capacity)
        {
            throw new ArgumentException("Bounds exceed search capacity", nameof(bounds));
        }
        WriteAll(in _bounds, (Aabb*)bounds.GetUnsafeReadOnlyPtr(), bounds.Length);
        _bounds.Fill(bounds.Length, _count, _padMin, _padMax);
        _count = bounds.Length;''',
    0x1A14: '''if ((uint)index >= (uint)_count)
        {
            return false;
        }
        int last = unchecked(_count - 1);
        _bounds.Move(index, last);
        _bounds.Fill(last, _count, _padMin, _padMax);
        _count = last;
        return true;''',
    0x1A15: '''_bounds.Fill(0, _bounds.Stride, _padMin, _padMax);
        _count = 0;''',
    0x1A16: 'return _hits.Results;',
    0x1A17: '''if (_count == 0)
        {
            _hits.Count = 0;
        }
        else
        {
            SearchHits.Writer writer = _hits.GetWriter();
            *writer.Count = Query(in _bounds, in point, InverseMask, 0, GroupCount, writer.Lanes, writer.Indices);
        }
        return GetResults();''',
    0x1A18: '''if (_count == 0)
        {
            _hits.Count = 0;
            return dep;
        }
        SearchHits.Writer writer = _hits.GetWriter();
        if (_count < PARALLEL_MIN)
        {
            QueryJob job = new QueryJob { Bounds = _bounds, Point = point, InverseMask = InverseMask, GroupCount = GroupCount, Hits = writer };
            return job.Schedule(dep);
        }
        int chunks = unchecked(_count + PARALLEL_CHUNK_SIZE - 1) / PARALLEL_CHUNK_SIZE;
        ChunkJob chunkJob = new ChunkJob
        {
            Bounds = _bounds,
            Point = point,
            InverseMask = InverseMask,
            GroupCount = GroupCount,
            ChunkCount = chunks,
            Hits = writer,
        };
        return chunkJob.Schedule(chunks, 1, dep);''',
    0x1A19: '''outSearch = null;
        if (search._capacity >= requiredCapacity)
        {
            return false;
        }
        int capacity = math.max(unchecked(search._capacity * 2), requiredCapacity);
        outSearch = new FastBoundingSearch(capacity, search._inverseLogic, search._allocator);
        search.CopyTo(outSearch);
        search.Dispose();
        return true;''',
    0x1A1A: 'return unchecked(_count + 7) >> 3;',
    0x1A1B: 'return _inverseLogic ? 255 : 0;',
    0x1A1C: 'WriteAll_00001A0C_0024BurstDirectCall.Invoke(in streams, bounds, count);',
    0x1A1D: 'return Query_00001A0D_0024BurstDirectCall.Invoke(in bounds, in point, inverseMask, start, end, lanes, hits);',
    0x1A1F: '''float* minX = bounds.Stream(AabbStreams.MinX);
        float* minY = bounds.Stream(AabbStreams.MinY);
        float* minZ = bounds.Stream(AabbStreams.MinZ);
        float* maxX = bounds.Stream(AabbStreams.MaxX);
        float* maxY = bounds.Stream(AabbStreams.MaxY);
        float* maxZ = bounds.Stream(AabbStreams.MaxZ);
        int count = 0;
        int first = unchecked(start * 2);
        int last = unchecked(end * 2);
        for (int vector = first; vector < last; vector++)
        {
            int offset = unchecked(vector * 4);
            int xMask = 0;
            for (int lane = 0; lane < 4; lane++)
            {
                int index = unchecked(offset + lane);
                if (point.x >= minX[index] && maxX[index] >= point.x)
                {
                    xMask |= 1 << lane;
                }
            }
            if (xMask == 0)
            {
                if (inverseMask != 0)
                {
                    hits[count++] = offset;
                    hits[count++] = unchecked(offset + 1);
                    hits[count++] = unchecked(offset + 2);
                    hits[count++] = unchecked(offset + 3);
                }
                continue;
            }
            int mask = xMask;
            for (int lane = 0; lane < 4; lane++)
            {
                int index = unchecked(offset + lane);
                if (!(point.y >= minY[index] && maxY[index] >= point.y && point.z >= minZ[index] && maxZ[index] >= point.z))
                {
                    mask &= ~(1 << lane);
                }
            }
            mask ^= inverseMask;
            if (mask != 0)
            {
                count = SearchHits.Store4(hits, count, mask, offset);
            }
        }
        return count;''',
    0x1A20: '''for (int i = 0; i < count; i++)
        {
            Aabb value = bounds[i];
            streams.Write(i, value.Min, value.Max);
        }''',
    0x1A21: 'return QuerySse2(in bounds, point, inverseMask & 15, start, end, hits);',
    0x1A22: '''_min = min;
            _max = max;
            _point = new v256(point);''',
    0x1A24: '*Hits.Count = Query(in Bounds, in Point, InverseMask, 0, GroupCount, Hits.Lanes, Hits.Indices);',
    0x1A25: '''int start = unchecked(chunk * (PARALLEL_CHUNK_SIZE / 8));
            int end = math.min(unchecked(start + PARALLEL_CHUNK_SIZE / 8), GroupCount);
            int count = Query(in Bounds, in Point, InverseMask, start, end, Hits.Lanes, Hits.Indices + unchecked(start * 8));
            Hits.FinishChunk(chunk, ChunkCount, count);''',
    0x1A2C: '''if (BurstCompiler.IsEnabled)
            {
                IntPtr pointer = GetFunctionPointer();
                if (pointer != IntPtr.Zero)
                {
                    ((delegate* unmanaged[Cdecl]<in AabbStreams, Aabb*, int, void>)pointer)(in streams, bounds, count);
                    return;
                }
            }
            WriteAll_0024BurstManaged(in streams, bounds, count);''',
    0x1A33: '''if (BurstCompiler.IsEnabled)
            {
                IntPtr pointer = GetFunctionPointer();
                if (pointer != IntPtr.Zero)
                {
                    return ((delegate* unmanaged[Cdecl]<in AabbStreams, in float3, int, int, int, ulong*, int*, int>)pointer)(in bounds, in point, inverseMask, start, end, lanes, hits);
                }
            }
            return Query_0024BurstManaged(in bounds, in point, inverseMask, start, end, lanes, hits);''',
}


def normalized(text):
    return re.sub(r',(?=\})', '', base_normalized(text))


def restore_default_signatures(text):
    # These defaults are independently decoded from parameterDefaultValues in
    # the original metadata, not inferred from the incomplete DummyDll rows.
    repairs=[
        ('[Optional] [DefaultParameterValue(false)] bool inverseLogic','bool inverseLogic = false'),
        ('[Optional] [MetadataOffset(Offset = "0x1C3768")] Allocator allocator','[MetadataOffset(Offset = "0x1C3768")] Allocator allocator = Allocator.Persistent'),
        ('public JobHandle ScheduleFind(float3 point, [Optional] JobHandle dep)','public JobHandle ScheduleFind(float3 point, JobHandle dep = default)'),
    ]
    for old,new in repairs:text=text.replace(old,new)
    for token,needle in [(0x06001A0E,'bool inverseLogic = false'),(0x06001A0E,'Allocator allocator = Allocator.Persistent'),
        (0x06001A18,'JobHandle dep = default')]:
        end,start,_=member_body(text,token)
        if needle not in text[end:start]:raise ValueError('original metadata-backed public default signature absent')
    return text


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    text = SOURCE.read_text()
    restored = restore_default_signatures(text)
    if args.apply:text = restored
    elif restored != text:raise ValueError('original public default signatures require --apply')
    for rid, body in BODIES.items():
        token = 0x06000000 | rid
        attribute_end, start, end = member_body(text, token)
        header = text[attribute_end:start]
        match = re.search(r'RVA = "([^"]+)"', header)
        if not match:
            raise ValueError('native source RVA absent')
        expected = f'// Reimplemented token=0x{token:08X} nativeRVA={match[1]}.\n// Evidence: {NATIVE}.\n' + body
        current = text[start + 1:end - 1]
        if args.apply and 'UNRECOVERED IL2CPP BODY' in current:
            if rid in {0x1A13, 0x1A17}:
                header = header.replace('public void SetAll', 'public unsafe void SetAll').replace('public NativeSlice<int> Find', 'public unsafe NativeSlice<int> Find')
            if rid in {0x1A24, 0x1A25}:
                header = header.replace('public void Execute', 'public unsafe void Execute')
            text = text[:attribute_end] + header + '{\n' + expected + '\n}' + text[end:]
        elif normalized(current) != normalized(expected):
            raise ValueError(f'reviewed body differs: {token:X}')
    if args.apply:
        if 'using Unity.Collections.LowLevel.Unsafe;' not in text:
            text = text.replace('using Unity.Collections;\n', 'using Unity.Collections;\nusing Unity.Collections.LowLevel.Unsafe;\n')
        text = text.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.', '// MIXED GAME SOURCE. Reviewed native-backed bounding search and explicit unresolved intrinsic/Burst helpers.')
        SOURCE.write_text(text, encoding='utf-8', newline='\n')
    print(f'RENDERSTACK_BOUNDING_SEARCH_SOURCE_OK methods={len(BODIES)} applied={args.apply}')


if __name__ == '__main__':
    main()
