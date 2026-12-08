// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Utils;
using Unity.Collections;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002EA")]
internal sealed class DetailResidency : IDisposable
{
    [Token(Token = "0x20002EB")]
    private enum DetailCellState : byte
    {
        [Token(Token = "0x4001372")]
        Unloaded,

        [Token(Token = "0x4001373")]
        Pending,

        [Token(Token = "0x4001374")]
        Resident,
    }

    [Token(Token = "0x20002EC")]
    private enum DetailCellKind : byte
    {
        [Token(Token = "0x4001376")]
        Transform,

        [Token(Token = "0x4001377")]
        TerrainChunk,
    }

    [Token(Token = "0x20002ED")]
    private readonly struct DetailCell
    {
        [Token(Token = "0x4001378")]
        [FieldOffset(Offset = "0x0")]
        public readonly DetailCellKind Kind;

        [Token(Token = "0x4001379")]
        [FieldOffset(Offset = "0x4")]
        public readonly int Index;

        [Token(Token = "0x400137A")]
        [FieldOffset(Offset = "0x8")]
        public readonly DetailTransformData Transform;

        [Token(Token = "0x400137B")]
        [FieldOffset(Offset = "0x10")]
        public readonly DetailTerrainData Terrain;

        [Token(Token = "0x400137C")]
        [FieldOffset(Offset = "0x18")]
        public readonly Bounds Bounds;

        [Token(Token = "0x400137D")]
        [FieldOffset(Offset = "0x30")]
        public readonly int InstanceCount;

        [Token(Token = "0x400137E")]
        [FieldOffset(Offset = "0x34")]
        public readonly int WorkItemCount;

        [Token(Token = "0x60013D0")]
        [Address(RVA = "0x4B8F290", Offset = "0x4B8DC90", VA = "0x184B8F290")]
        public DetailCell(DetailCellKind kind, int index, DetailTransformData source, Bounds bounds, int instanceCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D0 token=0x60013D0 RVA=0x4B8F290");
        }

        [Token(Token = "0x60013D1")]
        [Address(RVA = "0x4B8F370", Offset = "0x4B8DD70", VA = "0x184B8F370")]
        public DetailCell(DetailCellKind kind, int index, DetailTerrainData source, Bounds bounds, int instanceCount, int workItemCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D1 token=0x60013D1 RVA=0x4B8F370");
        }
    }

    [Token(Token = "0x20002EE")]
    private struct ResidentCell
    {
        [Token(Token = "0x400137F")]
        [FieldOffset(Offset = "0x0")]
        public int CellIndex;

        [Token(Token = "0x4001380")]
        [FieldOffset(Offset = "0x4")]
        public int Start;

        [Token(Token = "0x4001381")]
        [FieldOffset(Offset = "0x8")]
        public int Count;
    }

    [Token(Token = "0x20002EF")]
    private sealed class CompactionSession
    {
        [Token(Token = "0x4001382")]
        [FieldOffset(Offset = "0x10")]
        private readonly List<int> _droppedCells;

        [Token(Token = "0x4001383")]
        [FieldOffset(Offset = "0x18")]
        private readonly int[] _counts;

        [Token(Token = "0x4001384")]
        [FieldOffset(Offset = "0x20")]
        private readonly GpuCopyRangeBuilder _ranges;

        [Token(Token = "0x60013D2")]
        [Address(RVA = "0x4B8F460", Offset = "0x4B8DE60", VA = "0x184B8F460")]
        public CompactionSession(int prototypeCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D2 token=0x60013D2 RVA=0x4B8F460");
        }

        [Token(Token = "0x60013D3")]
        [Address(RVA = "0x4B8F6E0", Offset = "0x4B8E0E0", VA = "0x184B8F6E0")]
        public void Run(DetailResidency owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D3 token=0x60013D3 RVA=0x4B8F6E0");
        }
    }

    [Token(Token = "0x4001345")]
    private const int AddedCountIndex = 0;

    [Token(Token = "0x4001346")]
    private const int RemovedCountIndex = 1;

    [Token(Token = "0x4001347")]
    [FieldOffset(Offset = "0x10")]
    private readonly DetailsProfile _profile;

    [Token(Token = "0x4001348")]
    [FieldOffset(Offset = "0x18")]
    private readonly DetailCollection _collection;

    [Token(Token = "0x4001349")]
    [FieldOffset(Offset = "0x20")]
    private readonly DetailsResources _resources;

    [Token(Token = "0x400134A")]
    [FieldOffset(Offset = "0x28")]
    private readonly ComputeShader _unpack;

    [Token(Token = "0x400134B")]
    [FieldOffset(Offset = "0x30")]
    private readonly int _unpackKernel;

    [Token(Token = "0x400134C")]
    [FieldOffset(Offset = "0x34")]
    private readonly int _prototypeCount;

    [Token(Token = "0x400134D")]
    [FieldOffset(Offset = "0x38")]
    private readonly float _uploadRadius;

    [Token(Token = "0x400134E")]
    [FieldOffset(Offset = "0x3C")]
    private readonly float _unloadRadiusMultiplier;

    [Token(Token = "0x400134F")]
    [FieldOffset(Offset = "0x40")]
    private readonly uint _terrainDensityScale;

    [Token(Token = "0x4001350")]
    [FieldOffset(Offset = "0x48")]
    private readonly HashSet<DetailBakeData> _registered;

    [Token(Token = "0x4001351")]
    [FieldOffset(Offset = "0x50")]
    private readonly List<DetailCell> _cells;

    [Token(Token = "0x4001352")]
    [FieldOffset(Offset = "0x58")]
    private readonly DetailBakeParamsAtlas _bakeParams;

    [Token(Token = "0x4001353")]
    [FieldOffset(Offset = "0x60")]
    private readonly List<ResidentCell> _resident;

    [Token(Token = "0x4001354")]
    [FieldOffset(Offset = "0x68")]
    private readonly List<int> _adds;

    [Token(Token = "0x4001355")]
    [FieldOffset(Offset = "0x70")]
    private readonly List<int> _batch;

    [Token(Token = "0x4001356")]
    [FieldOffset(Offset = "0x78")]
    private readonly DetailUpload _upload;

    [Token(Token = "0x4001357")]
    [FieldOffset(Offset = "0x80")]
    private readonly CompactionSession _compaction;

    [Token(Token = "0x4001358")]
    [FieldOffset(Offset = "0x88")]
    private readonly Texture _noise;

    [Token(Token = "0x4001359")]
    [FieldOffset(Offset = "0x90")]
    private readonly DetailTerrainUnpack.Sink _sink;

    [Token(Token = "0x400135A")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Bounds2Index _cellBounds;

    [Token(Token = "0x400135B")]
    [FieldOffset(Offset = "0xA8")]
    private NativeArray<byte> _cellStates;

    [Token(Token = "0x400135C")]
    [FieldOffset(Offset = "0xB8")]
    private NativeArray<int> _cellResidentIndices;

    [Token(Token = "0x400135D")]
    [FieldOffset(Offset = "0xC8")]
    private NativeArray<int> _emptyIndices;

    [Token(Token = "0x400135E")]
    [FieldOffset(Offset = "0xD8")]
    private NativeArray<int> _queryCells;

    [Token(Token = "0x400135F")]
    [FieldOffset(Offset = "0xE8")]
    private NativeArray<int> _residentCells;

    [Token(Token = "0x4001360")]
    [FieldOffset(Offset = "0xF8")]
    private NativeArray<int> _keepResidentCells;

    [Token(Token = "0x4001361")]
    [FieldOffset(Offset = "0x108")]
    private NativeArray<int> _addedCells;

    [Token(Token = "0x4001362")]
    [FieldOffset(Offset = "0x118")]
    private NativeArray<int> _removedCells;

    [Token(Token = "0x4001363")]
    [FieldOffset(Offset = "0x128")]
    private NativeArray<int> _unloadResidentIndices;

    [Token(Token = "0x4001364")]
    [FieldOffset(Offset = "0x138")]
    private NativeArray<int> _queryCount;

    [Token(Token = "0x4001365")]
    [FieldOffset(Offset = "0x148")]
    private NativeArray<int> _diffCounts;

    [Token(Token = "0x4001366")]
    [FieldOffset(Offset = "0x158")]
    private int[] _cellPrototypeCounts;

    [Token(Token = "0x4001367")]
    [FieldOffset(Offset = "0x160")]
    private int _queryCellCount;

    [Token(Token = "0x4001368")]
    [FieldOffset(Offset = "0x164")]
    private int _residentCellCount;

    [Token(Token = "0x4001369")]
    [FieldOffset(Offset = "0x168")]
    private int _keepResidentCount;

    [Token(Token = "0x400136A")]
    [FieldOffset(Offset = "0x16C")]
    private int _addedCount;

    [Token(Token = "0x400136B")]
    [FieldOffset(Offset = "0x170")]
    private int _removedCount;

    [Token(Token = "0x400136C")]
    [FieldOffset(Offset = "0x174")]
    private int _unloadResidentCount;

    [Token(Token = "0x400136D")]
    [FieldOffset(Offset = "0x178")]
    private int _addedCursor;

    [Token(Token = "0x400136E")]
    [FieldOffset(Offset = "0x17C")]
    private Vector3 _lastScanViewer;

    [Token(Token = "0x400136F")]
    [FieldOffset(Offset = "0x188")]
    private bool _scanDirty;

    [Token(Token = "0x4001370")]
    [FieldOffset(Offset = "0x189")]
    private bool _allDirty;

    [Token(Token = "0x1700079C")]
    internal DetailResidencyDebugInfo DebugInfo
    {
        [Token(Token = "0x60013A2")]
        [Address(RVA = "0x4B899A0", Offset = "0x4B883A0", VA = "0x184B899A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A2 token=0x60013A2 RVA=0x4B899A0"); }
    }

    [Token(Token = "0x1700079D")]
    private bool HasAdds
    {
        [Token(Token = "0x60013B4")]
        [Address(RVA = "0x4B8C7B0", Offset = "0x4B8B1B0", VA = "0x184B8C7B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B4 token=0x60013B4 RVA=0x4B8C7B0"); }
    }

    [Token(Token = "0x60013A1")]
    [Address(RVA = "0x4B88C60", Offset = "0x4B87660", VA = "0x184B88C60")]
    public DetailResidency(DetailsProfile profile, DetailCollection collection, DetailsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A1 token=0x60013A1 RVA=0x4B88C60");
    }

    [Token(Token = "0x60013A3")]
    [Address(RVA = "0x4B89B80", Offset = "0x4B88580", VA = "0x184B89B80")]
    public void Register(DetailBakeData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A3 token=0x60013A3 RVA=0x4B89B80");
    }

    [Token(Token = "0x60013A4")]
    [Address(RVA = "0x4B89FC0", Offset = "0x4B889C0", VA = "0x184B89FC0")]
    public void Update(Vector3 viewer, bool hasViewer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A4 token=0x60013A4 RVA=0x4B89FC0");
    }

    [Token(Token = "0x60013A5")]
    [Address(RVA = "0x4B8A1E0", Offset = "0x4B88BE0", VA = "0x184B8A1E0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A5 token=0x60013A5 RVA=0x4B8A1E0");
    }

    [Token(Token = "0x60013A6")]
    [Address(RVA = "0x4B8A570", Offset = "0x4B88F70", VA = "0x184B8A570")]
    private bool UpdateUpload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A6 token=0x60013A6 RVA=0x4B8A570");
    }

    [Token(Token = "0x60013A7")]
    [Address(RVA = "0x4B8A890", Offset = "0x4B89290", VA = "0x184B8A890")]
    private void CommitUpload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A7 token=0x60013A7 RVA=0x4B8A890");
    }

    [Token(Token = "0x60013A8")]
    [Address(RVA = "0x4B8AAF0", Offset = "0x4B894F0", VA = "0x184B8AAF0")]
    private void PlanStream(Vector3 viewer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A8 token=0x60013A8 RVA=0x4B8AAF0");
    }

    [Token(Token = "0x60013A9")]
    [Address(RVA = "0x4B8B0A0", Offset = "0x4B89AA0", VA = "0x184B8B0A0")]
    private void PlanAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A9 token=0x60013A9 RVA=0x4B8B0A0");
    }

    [Token(Token = "0x60013AA")]
    [Address(RVA = "0x4B8B190", Offset = "0x4B89B90", VA = "0x184B8B190")]
    private bool ShouldRefreshLoads(Vector3 viewer, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AA token=0x60013AA RVA=0x4B8B190");
    }

    [Token(Token = "0x60013AB")]
    [Address(RVA = "0x4B8B1E0", Offset = "0x4B89BE0", VA = "0x184B8B1E0")]
    private void UnloadRemoved()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AB token=0x60013AB RVA=0x4B8B1E0");
    }

    [Token(Token = "0x60013AC")]
    [Address(RVA = "0x4B8B270", Offset = "0x4B89C70", VA = "0x184B8B270")]
    private void UploadNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AC token=0x60013AC RVA=0x4B8B270");
    }

    [Token(Token = "0x60013AD")]
    [Address(RVA = "0x4B8B470", Offset = "0x4B89E70", VA = "0x184B8B470")]
    private void BeginUpload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AD token=0x60013AD RVA=0x4B8B470");
    }

    [Token(Token = "0x60013AE")]
    [Address(RVA = "0x4B8B970", Offset = "0x4B8A370", VA = "0x184B8B970")]
    private void AddTransform(int cellIndex, ref int pendingOffset, ref int transformCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AE token=0x60013AE RVA=0x4B8B970");
    }

    [Token(Token = "0x60013AF")]
    [Address(RVA = "0x4B8BC80", Offset = "0x4B8A680", VA = "0x184B8BC80")]
    private void AddTerrain(int cellIndex, ref int pendingOffset, ref int workCursor, ref int heightCursor, ref int terrainMetaCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AF token=0x60013AF RVA=0x4B8BC80");
    }

    [Token(Token = "0x60013B0")]
    [Address(RVA = "0x4B8C160", Offset = "0x4B8AB60", VA = "0x184B8C160")]
    private void CancelUpload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B0 token=0x60013B0 RVA=0x4B8C160");
    }

    [Token(Token = "0x60013B1")]
    [Address(RVA = "0x4B8C2D0", Offset = "0x4B8ACD0", VA = "0x184B8C2D0")]
    private void UnloadTail(int firstRemoved)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B1 token=0x60013B1 RVA=0x4B8C2D0");
    }

    [Token(Token = "0x60013B2")]
    [Address(RVA = "0x4B8C530", Offset = "0x4B8AF30", VA = "0x184B8C530")]
    private void CollectAdds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B2 token=0x60013B2 RVA=0x4B8C530");
    }

    [Token(Token = "0x60013B3")]
    [Address(RVA = "0x4B8C6B0", Offset = "0x4B8B0B0", VA = "0x184B8C6B0")]
    private void ClearAdds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B3 token=0x60013B3 RVA=0x4B8C6B0");
    }

    [Token(Token = "0x60013B5")]
    [Address(RVA = "0x4B8C800", Offset = "0x4B8B200", VA = "0x184B8C800")]
    private void AddResident(in DetailUploadCell upload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B5 token=0x60013B5 RVA=0x4B8C800");
    }

    [Token(Token = "0x60013B6")]
    [Address(RVA = "0x4B8C9C0", Offset = "0x4B8B3C0", VA = "0x184B8C9C0")]
    private int AddCell(in DetailCell cell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B6 token=0x60013B6 RVA=0x4B8C9C0");
    }

    [Token(Token = "0x60013B7")]
    [Address(RVA = "0x4B8CC20", Offset = "0x4B8B620", VA = "0x184B8CC20")]
    private bool AddTransformCell(DetailTransformData source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B7 token=0x60013B7 RVA=0x4B8CC20");
    }

    [Token(Token = "0x60013B8")]
    [Address(RVA = "0x4B8CEA0", Offset = "0x4B8B8A0", VA = "0x184B8CEA0")]
    private void AddTerrainCells(DetailTerrainData source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B8 token=0x60013B8 RVA=0x4B8CEA0");
    }

    [Token(Token = "0x60013B9")]
    [Address(RVA = "0x4B8D0A0", Offset = "0x4B8BAA0", VA = "0x184B8D0A0")]
    private void SyncResident()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B9 token=0x60013B9 RVA=0x4B8D0A0");
    }

    [Token(Token = "0x60013BA")]
    [Address(RVA = "0x4B8D2C0", Offset = "0x4B8BCC0", VA = "0x184B8D2C0")]
    private void QueryLoads(in Bounds2 query)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013BA token=0x60013BA RVA=0x4B8D2C0");
    }

    [Token(Token = "0x60013BB")]
    [Address(RVA = "0x4B8D3C0", Offset = "0x4B8BDC0", VA = "0x184B8D3C0")]
    private void QueryKeeps(in Bounds2 query)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013BB token=0x60013BB RVA=0x4B8D3C0");
    }

    [Token(Token = "0x60013BC")]
    [Address(RVA = "0x4B8D4C0", Offset = "0x4B8BEC0", VA = "0x184B8D4C0")]
    private void CollectRemoves()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013BC token=0x60013BC RVA=0x4B8D4C0");
    }

    [Token(Token = "0x60013BD")]
    [Address(RVA = "0x4B8D650", Offset = "0x4B8C050", VA = "0x184B8D650")]
    private void QueryBounds(
        in Bounds2 query,
        NativeArray<int> sourceIndices,
        int sourceCount,
        bool useSourceIndices,
        NativeArray<int> results,
        out int resultCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013BD token=0x60013BD RVA=0x4B8D650");
    }

    [Token(Token = "0x60013BE")]
    [Address(RVA = "0x4B8D8B0", Offset = "0x4B8C2B0", VA = "0x184B8D8B0")]
    private void Diff(NativeArray<int> oldIndices, int oldCount, NativeArray<int> newIndices, int newCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013BE token=0x60013BE RVA=0x4B8D8B0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60013BF")]
    [Address(RVA = "0x4B8DAC0", Offset = "0x4B8C4C0", VA = "0x184B8DAC0")]
    private int UnloadIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013BF token=0x60013BF RVA=0x4B8DAC0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60013C0")]
    [Address(RVA = "0x4B8DAD0", Offset = "0x4B8C4D0", VA = "0x184B8DAD0")]
    private DetailCellState GetState(int cellIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C0 token=0x60013C0 RVA=0x4B8DAD0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60013C1")]
    [Address(RVA = "0x4B8DAE0", Offset = "0x4B8C4E0", VA = "0x184B8DAE0")]
    private void SetState(int cellIndex, DetailCellState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C1 token=0x60013C1 RVA=0x4B8DAE0");
    }

    [Token(Token = "0x60013C2")]
    [Address(RVA = "0x4B8DB10", Offset = "0x4B8C510", VA = "0x184B8DB10")]
    private void InsertResidentCell(int cellIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C2 token=0x60013C2 RVA=0x4B8DB10");
    }

    [Token(Token = "0x60013C3")]
    [Address(RVA = "0x4B8DBB0", Offset = "0x4B8C5B0", VA = "0x184B8DBB0")]
    private void EnsureCounts(int requiredCells)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C3 token=0x60013C3 RVA=0x4B8DBB0");
    }

    [Token(Token = "0x60013C4")]
    [Address(RVA = "0x4B8DC50", Offset = "0x4B8C650", VA = "0x184B8DC50")]
    private void EnsureCells(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C4 token=0x60013C4 RVA=0x4B8DC50");
    }

    [Token(Token = "0x60013C5")]
    [Address(RVA = "0x4B8DFA0", Offset = "0x4B8C9A0", VA = "0x184B8DFA0")]
    private void EnsureQuery(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C5 token=0x60013C5 RVA=0x4B8DFA0");
    }

    [Token(Token = "0x60013C6")]
    [Address(RVA = "0x4B8E180", Offset = "0x4B8CB80", VA = "0x184B8E180")]
    private void EnsureResident(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C6 token=0x60013C6 RVA=0x4B8E180");
    }

    [Token(Token = "0x60013C7")]
    [Address(RVA = "0x4B8E280", Offset = "0x4B8CC80", VA = "0x184B8E280")]
    private void EnsureKeeps(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C7 token=0x60013C7 RVA=0x4B8E280");
    }

    [Token(Token = "0x60013C8")]
    [Address(RVA = "0x4B8E460", Offset = "0x4B8CE60", VA = "0x184B8E460")]
    private void EnsureDiff(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C8 token=0x60013C8 RVA=0x4B8E460");
    }

    [Token(Token = "0x60013C9")]
    [Address(RVA = "0x4B8E820", Offset = "0x4B8D220", VA = "0x184B8E820")]
    private void EnsureRemoves(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C9 token=0x60013C9 RVA=0x4B8E820");
    }

    [Token(Token = "0x60013CA")]
    [Address(RVA = "0x4B8EA00", Offset = "0x4B8D400", VA = "0x184B8EA00")]
    private void EnsureCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CA token=0x60013CA RVA=0x4B8EA00");
    }

    [Token(Token = "0x60013CB")]
    [Address(RVA = "0x4B8EC10", Offset = "0x4B8D610", VA = "0x184B8EC10")]
    private void DisposeArrays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CB token=0x60013CB RVA=0x4B8EC10");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60013CC")]
    [Address(RVA = "0x4B8EF30", Offset = "0x4B8D930", VA = "0x184B8EF30")]
    private int CountsOffset(int cellIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CC token=0x60013CC RVA=0x4B8EF30");
    }

    [Token(Token = "0x60013CD")]
    [Address(RVA = "0x4B8EF40", Offset = "0x4B8D940", VA = "0x184B8EF40")]
    private void SubtractCellCountsFrom(int[] counts, int cellIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CD token=0x60013CD RVA=0x4B8EF40");
    }

    [Token(Token = "0x60013CE")]
    [Address(RVA = "0x4B8EFD0", Offset = "0x4B8D9D0", VA = "0x184B8EFD0")]
    private static Bounds TerrainChunkBounds(DetailTerrainData source, int chunkIndex, in DetailTerrainData.ChunkInfo chunk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CE token=0x60013CE RVA=0x4B8EFD0");
    }

    [Token(Token = "0x60013CF")]
    [Address(RVA = "0x4B8F250", Offset = "0x4B8DC50", VA = "0x184B8F250")]
    private static Bounds2 Bounds2From(in Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CF token=0x60013CF RVA=0x4B8F250");
    }
}
