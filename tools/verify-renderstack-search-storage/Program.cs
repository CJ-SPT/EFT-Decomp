using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using RenderStackStructure.Core.Collections;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

internal static unsafe class Program
{
    private static int _checks;
    private static int _integrationChecks;

    private static void Check(bool value, string message)
    {
        _checks++;
        if (!value)
        {
            throw new Exception(message);
        }
    }

    private static void Throws<T>(Action action, string message)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            Check(true, message);
            return;
        }
        throw new Exception("missing exception: " + message);
    }

    private static int Bits(float value) => BitConverter.SingleToInt32Bits(value);

    private static void Layouts()
    {
        Check(sizeof(NativeArray<int>) == 16 && sizeof(NativeArray<ulong>) == 16, "declared array fixture layout");
        Check(sizeof(AabbStreams) == 24 && sizeof(SearchHits) == 72 && sizeof(SearchHits.Writer) == 48, "native struct sizes");
        Check(Marshal.OffsetOf<AabbStreams>("_allocator") == 0, "allocator offset");
        Check(Marshal.OffsetOf<AabbStreams>("_streamCount") == 4, "stream count offset");
        Check(Marshal.OffsetOf<AabbStreams>("_data") == 8, "stream data offset");
        Check(Marshal.OffsetOf<AabbStreams>("Stride__BackingField") == 16, "stride offset");
        foreach (
            (string field, int offset) in new[]
            {
                ("_chunkSize", 0),
                ("_indices", 8),
                ("_counters", 24),
                ("_chunkCounts", 40),
                ("_lanes", 56),
            }
        )
        {
            Check(Marshal.OffsetOf<SearchHits>(field) == offset, "hits offset " + field);
        }
        foreach (
            (string field, int offset) in new[]
            {
                ("Indices", 0),
                ("Count", 8),
                ("FinishedChunks", 16),
                ("ChunkCounts", 24),
                ("Lanes", 32),
                ("ChunkSize", 40),
            }
        )
        {
            Check(Marshal.OffsetOf<SearchHits.Writer>(field) == offset, "writer offset " + field);
        }
    }

    private static void Streams()
    {
        foreach (int capacity in new[] { -17, -16, -15, -1, 0, 1, 15, 16, 17, 31, 32, int.MaxValue, int.MinValue })
        {
            FixtureLog.Reset();
            FixtureLog.ReturnNull = true;
            AabbStreams streams = new AabbStreams(capacity, Allocator.TempJob, 2);
            int stride = unchecked(capacity + 15) & ~15;
            Check(streams.Stride == stride, "wrapped stride " + capacity);
            Check(FixtureLog.Events.Single() == $"allocate:{unchecked((long)stride * 8 * 4)}:64:TempJob", "allocation signed long size");
            Check((nint)streams.Stream(int.MaxValue) == unchecked((nint)((long)stride * int.MaxValue * 4)), "stream signed long product");
            streams.Dispose();
            Check(FixtureLog.FreeCalls == 0, "null allocation not freed");
        }
        FixtureLog.Release();
        AabbStreams source = new AabbStreams(17, Allocator.Persistent, 2);
        AabbStreams destination = new AabbStreams(49, Allocator.Temp, 3);
        Check(source.Stride == 32 && destination.Stride == 64, "independent strides");
        Check((nuint)source.Stream(0) % 64 == 0, "64-byte allocation alignment");
        for (int stream = 0; stream < 8; stream++)
        {
            Check((nint)(source.Stream(stream) - source.Stream(0)) == stream * 32, "stream layout");
            source.Fill(stream, 0, 32, stream + 0.25f);
            for (int index = 0; index < 32; index++)
            {
                Check(source.Stream(stream)[index] == stream + 0.25f, "stream replication");
            }
        }
        source.Stream(6)[11] = 123;
        source.Stream(7)[11] = -456;
        float nan = BitConverter.Int32BitsToSingle(unchecked((int)0x7FA12345));
        source.Write(11, new float3(nan, -0.0f, float.NegativeInfinity), new float3(float.PositiveInfinity, 0.0f, -nan));
        int[] expected =
        {
            Bits(nan),
            Bits(-0.0f),
            Bits(float.NegativeInfinity),
            Bits(float.PositiveInfinity),
            Bits(0.0f),
            Bits(-nan),
            Bits(123),
            Bits(-456),
        };
        source.Move(3, 11);
        for (int stream = 0; stream < 8; stream++)
        {
            Check(Bits(source.Stream(stream)[3]) == expected[stream], "move preserves bits and extras");
        }
        FixtureLog.Reset();
        source.Fill(2, 4, nan, -0.0f);
        Check(FixtureLog.Events.Count == 6, "bounds fill exactly six streams");
        for (int stream = 0; stream < 8; stream++)
        {
            if (stream < 6)
            {
                Check(Bits(source.Stream(stream)[2]) == (stream < 3 ? Bits(nan) : Bits(-0.0f)), "fill min/max order");
                Check(
                    FixtureLog.Events[stream].StartsWith("replicate:" + (nint)(source.Stream(stream) + 2) + ":"),
                    "replication stream order"
                );
            }
            else
            {
                Check(source.Stream(stream)[2] == stream + 0.25f, "bounds fill leaves extras");
            }
        }
        int events = FixtureLog.Events.Count;
        source.Fill(9, 9, 12f, 13f);
        source.Fill(10, 2, 12f, 13f);
        source.Fill(999, 8, 2, 9);
        Check(FixtureLog.Events.Count == events, "empty/reversed fill skips all memory calls");
        Throws<FixtureException>(() => source.Fill(0, int.MinValue, int.MaxValue, 1), "wrapped replicate count reaches boundary");
        Check(FixtureLog.Events.Last().EndsWith(":-1"), "replicate int subtraction wraps");
        FixtureLog.Reset();
        source.CopyTo(destination, 17);
        Check(FixtureLog.Events.Count == 8, "copy every source stream including extras");
        for (int stream = 0; stream < 8; stream++)
        {
            for (int index = 0; index < 17; index++)
            {
                Check(Bits(source.Stream(stream)[index]) == Bits(destination.Stream(stream)[index]), "copy across different strides");
            }
            Check(
                FixtureLog.Events[stream] == $"copy:{(nint)destination.Stream(stream)}:{(nint)source.Stream(stream)}:68",
                "copy argument order"
            );
        }
        FixtureLog.Reset();
        source.CopyTo(destination, 0);
        Check(FixtureLog.MemoryCalls == 8 && FixtureLog.Events.All(e => e.EndsWith(":0")), "zero copy still dispatches per stream");
        FixtureLog.Reset();
        Throws<FixtureException>(() => source.CopyTo(destination, -1), "negative copy delegated to memory boundary");
        Check(FixtureLog.MemoryCalls == 1 && FixtureLog.Events[0].EndsWith(":-4"), "negative copy signed bytes");
        FixtureLog.Reset();
        FixtureLog.FailMemory = 3;
        destination.Fill(0, 0, 1, 99);
        FixtureLog.Reset();
        FixtureLog.FailMemory = 3;
        Throws<FixtureException>(() => source.CopyTo(destination, 1), "copy stops at first failed stream");
        Check(FixtureLog.MemoryCalls == 3, "copy failure ordering");
        FixtureLog.Reset();
        float* pointer = source.Stream(0);
        FixtureLog.FailFree = 1;
        Throws<FixtureException>(() => source.Dispose(), "free failure");
        Check(source.Stream(0) == pointer, "failed free retains pointer");
        FixtureLog.FailFree = 0;
        source.Dispose();
        Check(source.Stream(0) == null && source.Stride == 32, "dispose clears pointer after success only");
        source.Dispose();
        Check(FixtureLog.FreeCalls == 2, "repeat disposal skipped");
        destination.Dispose();
        FixtureLog.Release();
        AabbStreams noStreams = new AabbStreams(16, Allocator.Temp, -6);
        FixtureLog.Reset();
        noStreams.Move(int.MaxValue, int.MinValue);
        noStreams.CopyTo(default, int.MinValue);
        Check(FixtureLog.Events.Count == 0, "zero stream count skips move and copy");
        noStreams.Dispose();
        FixtureLog.Release();
    }

    private static void HitAllocationAndViews()
    {
        SearchHits hits = new SearchHits(65, 16, Allocator.TempJob);
        Check(hits.Indices.Length == 73 && hits.Count == 0, "capacity plus eight and clear count");
        Check(
            FixtureLog.Allocations.Select(a => a.Size).SequenceEqual(new long[] { 292, 8, 20, 2048 }),
            "allocation order and chunk rounding"
        );
        Check(
            FixtureLog
                .Events.Where(e => e.StartsWith("array-new"))
                .SequenceEqual(
                    new[]
                    {
                        "array-new:Int32:73:TempJob:UninitializedMemory",
                        "array-new:Int32:2:TempJob:ClearMemory",
                        "array-new:Int32:5:TempJob:UninitializedMemory",
                        "array-new:UInt64:256:TempJob:UninitializedMemory",
                    }
                ),
            "allocation options"
        );
        Check(hits.Indices[0] == unchecked((int)0xCDCDCDCD), "indices remain uninitialized at boundary");
        hits.Count = 37;
        SearchHits.Writer writer = hits.GetWriter();
        Check(*writer.Count == 37 && *writer.FinishedChunks == 0, "writer resets completion only");
        Check(
            writer.Indices == hits.Indices.GetUnsafePtr() && writer.FinishedChunks == writer.Count + 1 && writer.ChunkSize == 16,
            "writer pointer views"
        );
        Check(*writer.ChunkCounts == unchecked((int)0xCDCDCDCD), "writer leaves chunk counts stale");
        *writer.FinishedChunks = 19;
        hits.GetWriter();
        Check(*writer.FinishedChunks == 0 && hits.Count == 37, "reacquiring writer clears completion");
        for (int mask = 0; mask < 256; mask++)
        {
            byte[] bytes = BitConverter.GetBytes(writer.Lanes[mask]);
            int selected = 0;
            for (byte lane = 0; lane < 8; lane++)
            {
                if ((mask & (1 << lane)) != 0)
                {
                    Check(bytes[selected++] == lane, "packed lane order");
                }
            }
            while (selected < 8)
            {
                Check(bytes[selected++] == 0, "packed unused bytes zero");
            }
        }
        NativeArray<int> indices = hits.Indices;
        indices[0] = 1234;
        hits.Count = 1;
        NativeSlice<int> slice = hits.Results;
        Check(slice.Length == 1 && slice[0] == 1234, "result prefix");
        indices[0] = -15;
        Check(slice[0] == -15, "result aliases underlying array");
        hits.Count = -7;
        Check(hits.Count == -7 && hits.Results.Length == -7, "count is not clamped; slice boundary preserves argument");
        hits.Count = 1000;
        Check(hits.Count == 1000 && hits.Results.Length == 1000, "oversized count forwarded");
        FixtureLog.Reset();
        FixtureLog.FailFree = 2;
        Throws<FixtureException>(() => hits.Dispose(), "dispose stops on counter free failure");
        Check(!hits.Indices.IsCreated && FixtureLog.FreeCalls == 2, "first disposed array stays cleared");
        FixtureLog.Reset();
        hits.Dispose();
        Check(
            FixtureLog
                .Events.Where(e => e.StartsWith("array-dispose"))
                .Select(e => e.Split(':')[1])
                .SequenceEqual(new[] { "Int32", "Int32", "UInt64" }),
            "remaining disposal order"
        );
        FixtureLog.Reset();
        hits.Dispose();
        Check(FixtureLog.FreeCalls == 0, "double disposal guarded by IsCreated");
        FixtureLog.Release();
        for (int failed = 1; failed <= 4; failed++)
        {
            FixtureLog.FailAllocation = failed;
            Throws<FixtureException>(() => new SearchHits(12, 5, Allocator.Persistent), "constructor allocation failure");
            Check(
                FixtureLog.AllocationCalls == failed && FixtureLog.FreeCalls == 0,
                "constructor leaves prior allocations at failure boundary"
            );
            FixtureLog.Release();
        }
        Throws<DivideByZeroException>(() => new SearchHits(12, 0, Allocator.Temp), "zero chunk division after first two allocations");
        Check(FixtureLog.AllocationCalls == 2 && FixtureLog.FreeCalls == 0, "division failure order");
        FixtureLog.Release();
        Throws<FixtureException>(() => new SearchHits(int.MaxValue, 1, Allocator.Temp), "wrapped speculative capacity reaches allocator");
        Check(FixtureLog.Events[0] == "array-new:Int32:-2147483641:Temp:UninitializedMemory", "capacity plus eight wraps");
        FixtureLog.Release();
        SearchHits empty = new SearchHits(0, 16, Allocator.Temp);
        Check(empty.Indices.Length == 8 && FixtureLog.Allocations[2].Size == 0, "empty capacity still has speculative storage");
        empty.Dispose();
        FixtureLog.Release();
    }

    private static void Stores()
    {
        int* actual = stackalloc int[16];
        int[] masks = Enumerable.Range(-128, 512).Concat(new[] { int.MinValue, int.MaxValue }).ToArray();
        foreach (int mask in masks)
        {
            foreach (int offset in new[] { int.MinValue, int.MaxValue, -1, 0, 117 })
            {
                int[] expected = Enumerable.Repeat(-123456, 16).ToArray();
                for (int i = 0; i < 16; i++)
                {
                    actual[i] = expected[i];
                }
                int count = 3;
                for (int lane = 0; lane < 4; lane++)
                {
                    expected[count] = unchecked(offset + lane);
                    if ((mask & (1 << lane)) != 0)
                    {
                        count++;
                    }
                }
                Check(SearchHits.Store4(actual, 3, mask, offset) == count, "store mask low bits");
                for (int i = 0; i < 16; i++)
                {
                    Check(actual[i] == expected[i], "speculative store and wrapped offset");
                }
            }
        }
        Throws<NotImplementedException>(() => SearchHits.Store8(null, 0, null, 0, 0), "erased Store8 remains unresolved");
    }

    private static void CopyAndCompaction()
    {
        SearchHits source = new SearchHits(20, 8, Allocator.Persistent);
        SearchHits destination = new SearchHits(40, 16, Allocator.Temp);
        NativeArray<int> sourceIndices = source.Indices;
        for (int i = 0; i < 28; i++)
        {
            sourceIndices[i] = i * 13;
        }
        source.Count = 11;
        destination.Count = 99;
        SearchHits.Writer destinationWriter = destination.GetWriter();
        *destinationWriter.FinishedChunks = 17;
        destinationWriter.ChunkCounts[0] = 789;
        FixtureLog.Reset();
        source.CopyTo(destination);
        Check(
            destination.Count == 11 && *destinationWriter.FinishedChunks == 17 && destinationWriter.ChunkCounts[0] == 789,
            "copy publishes count only"
        );
        for (int i = 0; i < 11; i++)
        {
            Check(destination.Indices[i] == i * 13, "copy active indices");
        }
        Check(destination.Indices[11] == unchecked((int)0xCDCDCDCD), "copy leaves inactive indices");
        destination.Count = 99;
        FixtureLog.Reset();
        FixtureLog.FailMemory = 1;
        Throws<FixtureException>(() => source.CopyTo(destination), "copy memory failure");
        Check(destination.Count == 99, "copy publishes count after memory only");
        FixtureLog.Reset();
        source.Count = -1;
        Throws<FixtureException>(() => source.CopyTo(destination), "negative count passed to memory boundary");
        Check(destination.Count == 99 && FixtureLog.Events[0].EndsWith(":-4"), "negative copy no count publication");
        source.Dispose();
        destination.Dispose();
        FixtureLog.Release();
        Random random = new Random(0x51A9);
        for (int iteration = 0; iteration < 160; iteration++)
        {
            int chunks = random.Next(1, 10);
            const int chunkSize = 16;
            SearchHits hits = new SearchHits(chunks * chunkSize, chunkSize, Allocator.TempJob);
            SearchHits.Writer writer = hits.GetWriter();
            hits.Count = 777;
            int[] counts = Enumerable.Range(0, chunks).Select(_ => random.Next(0, chunkSize + 1)).ToArray();
            List<int> expected = new List<int>();
            for (int chunk = 0; chunk < chunks; chunk++)
            {
                for (int i = 0; i < counts[chunk]; i++)
                {
                    int value = chunk * 1000 + i;
                    writer.Indices[chunk * chunkSize + i] = value;
                    expected.Add(value);
                }
            }
            int[] order = Enumerable.Range(0, chunks).OrderBy(_ => random.Next()).ToArray();
            for (int index = 0; index < chunks; index++)
            {
                int chunk = order[index];
                writer.FinishChunk(chunk, chunks, counts[chunk]);
                Check(
                    *writer.FinishedChunks == index + 1 && writer.ChunkCounts[chunk] == counts[chunk],
                    "atomic completion and chunk publication"
                );
                Check(hits.Count == (index == chunks - 1 ? expected.Count : 777), "final completion publishes count");
            }
            for (int i = 0; i < expected.Count; i++)
            {
                Check(hits.Results[i] == expected[i], "partition compaction preserves chunk order");
            }
            hits.Dispose();
            FixtureLog.Release();
        }
        for (int iteration = 0; iteration < 8; iteration++)
        {
            const int chunks = 32;
            SearchHits hits = new SearchHits(chunks * 16, 16, Allocator.TempJob);
            SearchHits.Writer writer = hits.GetWriter();
            Parallel.For(0, chunks, chunk =>
            {
                writer.Indices[chunk * 16] = chunk;
                writer.FinishChunk(chunk, chunks, 1);
            });
            Check(hits.Count == chunks && *writer.FinishedChunks == chunks, "concurrent completion uses atomic increment");
            for (int chunk = 0; chunk < chunks; chunk++)
            {
                Check(hits.Results[chunk] == chunk, "concurrent chunks compact in index order");
            }
            hits.Dispose();
            FixtureLog.Release();
        }
        SearchHits failedHits = new SearchHits(48, 16, Allocator.Temp);
        SearchHits.Writer failedWriter = failedHits.GetWriter();
        failedHits.Count = 91;
        failedWriter.Indices[0] = 10;
        failedWriter.Indices[16] = 20;
        failedWriter.Indices[32] = 30;
        failedWriter.FinishChunk(0, 3, 1);
        failedWriter.FinishChunk(1, 3, 1);
        FixtureLog.Reset();
        FixtureLog.FailMemory = 2;
        Throws<FixtureException>(() => failedWriter.FinishChunk(2, 3, 1), "compaction failure");
        Check(
            failedHits.Count == 91 && *failedWriter.FinishedChunks == 3 && failedWriter.Indices[1] == 20,
            "failure preserves earlier moves but not count publication"
        );
        failedHits.Dispose();
        FixtureLog.Release();
        // These cases observe exact outbound pointer/size arithmetic through an
        // argument-only memory fixture. They deliberately do not dereference the
        // overflowed pointers or claim that the external memory call is valid.
        int* overflowIndices = stackalloc int[4];
        int* overflowCounters = stackalloc int[2];
        int* overflowChunks = stackalloc int[3];
        SearchHits.Writer overflow = new SearchHits.Writer
        {
            Indices = overflowIndices,
            Count = overflowCounters,
            FinishedChunks = overflowCounters + 1,
            ChunkCounts = overflowChunks,
            ChunkSize = int.MaxValue,
        };
        overflowCounters[0] = 555;
        overflowCounters[1] = 0;
        overflowChunks[0] = int.MaxValue;
        overflowChunks[1] = 0;
        FixtureLog.RecordMemoryOnly = true;
        overflow.FinishChunk(2, 1, 1);
        Check(overflowCounters[0] == int.MaxValue, "one reported chunk reads chunk zero regardless of completing index");
        overflowCounters[1] = 0;
        overflow.FinishChunk(0, 2, int.MaxValue);
        overflow.FinishChunk(1, 2, 1);
        Check(overflowCounters[0] == int.MinValue, "final count addition wraps");
        Check(
            FixtureLog.Events.Last() == $"move:{(nint)(overflowIndices + int.MaxValue)}:{(nint)(overflowIndices + int.MaxValue)}:4",
            "compaction signed destination and source pointer arithmetic"
        );
        overflowCounters[1] = 2;
        overflowChunks[0] = 0;
        overflowChunks[1] = 0;
        overflow.FinishChunk(2, 3, 1);
        Check(
            FixtureLog.Events.Last() == $"move:{(nint)overflowIndices}:{(nint)(overflowIndices - 2)}:4",
            "chunk index multiplication wraps before pointer extension"
        );
        Check(overflowCounters[0] == 1, "zero chunks skipped during compaction");
        FixtureLog.Reset();
        overflowCounters[1] = 1;
        Throws<FixtureException>(() => overflow.FinishChunk(1, 2, -1), "negative chunk count reaches memory boundary");
        Check(
            overflowCounters[0] == 1 && overflowCounters[1] == 2 && FixtureLog.Events.Last().EndsWith(":-4"),
            "negative chunk failure does not publish count"
        );
        overflowCounters[1] = int.MaxValue;
        overflow.FinishChunk(0, int.MinValue, 7);
        Check(overflowCounters[0] == 7 && overflowCounters[1] == int.MinValue, "atomic increment preserves wrapping comparison");
        FixtureLog.Reset();
    }

    private static void SearchIntegration()
    {
        int before = _checks;
        foreach (int count in new[] { 0, 1, 7, 8, 15, 16, 17, 63, 64, 65, 32767, 32768, 65535, 65536, 65537, 100003 })
        {
            foreach (bool inverse in new[] { false, true })
            {
                FastBoundingSearch.Aabb[] input = new FastBoundingSearch.Aabb[count];
                List<int> expected = new List<int>();
                for (int i = 0; i < count; i++)
                {
                    bool inside = i % 7 == 0 && i % 19 != 0;
                    input[i] = new FastBoundingSearch.Aabb
                    {
                        Min = new float3(
                            i % 19 == 0 ? float.NaN
                                : i % 7 == 0 ? -1
                                : 10,
                            -1,
                            -1
                        ),
                        Max = new float3(i % 7 == 0 ? 1 : 20, 1, 1),
                    };
                    if (inside != inverse)
                    {
                        expected.Add(i);
                    }
                }
                FastBoundingSearch search = new FastBoundingSearch(count, inverse, Allocator.Persistent);
                NativeArray<FastBoundingSearch.Aabb> array = new NativeArray<FastBoundingSearch.Aabb>(input);
                search.SetAll(array);
                NativeSlice<int> result = search.Find(new float3(0, 0, 0));
                Check(result.Length == expected.Count, "real storage/search synchronous count");
                for (int i = 0; i < expected.Count; i++)
                {
                    Check(result[i] == expected[i], "real storage/search synchronous order");
                }
                FixtureLog.ReverseChunks = true;
                bool dependencyRan = false;
                JobHandle job = search.ScheduleFind(new float3(0, 0, 0), JobHandle.FromAction(() => dependencyRan = true));
                Check(!dependencyRan, "job boundary defers actual managed query");
                job.Complete();
                Check(dependencyRan && search.GetResults().Length == expected.Count, "real storage/search scheduled count");
                for (int i = 0; i < expected.Count; i++)
                {
                    Check(search.GetResults()[i] == expected[i], "real final chunk compaction order");
                }
                search.Clear();
                Check(search.GetResults().Length == expected.Count, "clear retains cached actual hits");
                Check(search.Find(new float3(0, 0, 0)).Length == 0, "empty find clears actual count");
                search.Dispose();
                array.Dispose();
                Check(FixtureLog.Allocations.All(a => a.Freed), "actual storage lifetime frees every allocation");
                FixtureLog.Release();
            }
        }
        FastBoundingSearch unresolved = new FastBoundingSearch(1, allocator: Allocator.Temp);
        unresolved.Add(new float3(-1, -1, -1), new float3(1, 1, 1));
        BurstCompiler.IsEnabled = true;
        Throws<NotImplementedException>(() => unresolved.Find(new float3(0, 0, 0)), "enabled Burst resolver remains unresolved");
        BurstCompiler.IsEnabled = false;
        unresolved.Dispose();
        FixtureLog.Release();
        FastBoundingSearch small = new FastBoundingSearch(1, allocator: Allocator.TempJob);
        small.Add(new float3(-1, -1, -1), new float3(1, 1, 1));
        small.Add(new float3(10, 10, 10), new float3(20, 20, 20));
        Check(small.Find(new float3(0, 0, 0)).Length == 1, "actual cached hits before resize");
        Check(
            FastBoundingSearch.ResizeIfNeeded(small, 65, out FastBoundingSearch grown) && grown.Capacity == 128,
            "actual storage resize allocates doubled capacity"
        );
        Check(
            grown.Count == 2 && grown.GetResults().Length == 1 && grown.GetResults()[0] == 0,
            "actual stream and cached-hit copies survive resize"
        );
        grown.RemoveAt(0);
        Check(grown.Count == 1 && grown.Find(new float3(0, 0, 0)).Length == 0, "actual move removes selected record");
        grown.Set(0, new float3(0, 0, 0), new float3(0, 0, 0));
        Check(grown.Find(new float3(0, 0, 0)).Length == 1, "actual set and inclusive boundary query");
        grown.Dispose();
        Check(FixtureLog.Allocations.All(a => a.Freed), "resize disposes old and new actual storage");
        FixtureLog.Release();
        _integrationChecks = _checks - before;
    }

    private static int Main()
    {
        try
        {
            Layouts();
            Streams();
            HitAllocationAndViews();
            Stores();
            CopyAndCompaction();
            SearchIntegration();
            Console.WriteLine($"RENDERSTACK_SEARCH_STORAGE_MANAGED_OK checks={_checks} integrationChecks={_integrationChecks}");
            return 0;
        }
        finally
        {
            FixtureLog.Release();
        }
    }
}
