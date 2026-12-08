// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using Unity.Mathematics;

namespace RenderStackStructure.DecalsStructure;

[Token(Token = "0x200031A")]
internal sealed class DecalBatches : IDisposable
{
    [Token(Token = "0x200031B")]
    private sealed class Cohort
    {
        [Token(Token = "0x40014D6")]
        [FieldOffset(Offset = "0x10")]
        public readonly int Queue;

        [Token(Token = "0x40014D7")]
        [FieldOffset(Offset = "0x18")]
        public readonly DecalRenderState State;

        [Token(Token = "0x40014D8")]
        [FieldOffset(Offset = "0x38")]
        public readonly int Id;

        [Token(Token = "0x40014D9")]
        [FieldOffset(Offset = "0x3C")]
        public int Order;

        [Token(Token = "0x40014DA")]
        [FieldOffset(Offset = "0x40")]
        public int Count;

        [Token(Token = "0x40014DB")]
        [FieldOffset(Offset = "0x44")]
        public int ActiveCount;

        [Token(Token = "0x60014D5")]
        [Address(RVA = "0x4A30DA0", Offset = "0x4A2F7A0", VA = "0x184A30DA0")]
        public Cohort(int queue, DecalRenderState state, int id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D5 token=0x60014D5 RVA=0x4A30DA0");
        }
    }

    [Token(Token = "0x200031C")]
    private sealed class Record
    {
        [Token(Token = "0x40014DC")]
        [FieldOffset(Offset = "0x10")]
        public readonly int Sequence;

        [Token(Token = "0x40014DD")]
        [FieldOffset(Offset = "0x18")]
        public DecalData Data;

        [Token(Token = "0x40014DE")]
        [FieldOffset(Offset = "0x20")]
        public Cohort Group;

        [Token(Token = "0x40014DF")]
        [FieldOffset(Offset = "0x28")]
        public int Id;

        [Token(Token = "0x40014E0")]
        [FieldOffset(Offset = "0x2C")]
        public int MaterialIndex;

        [Token(Token = "0x40014E1")]
        [FieldOffset(Offset = "0x30")]
        public bool Active;

        [Token(Token = "0x60014D6")]
        [Address(RVA = "0x4A30E20", Offset = "0x4A2F820", VA = "0x184A30E20")]
        public Record(DecalData data, Cohort group, int sequence)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D6 token=0x60014D6 RVA=0x4A30E20");
        }
    }

    [Token(Token = "0x200031D")]
    private sealed class PackedIndices
    {
        [Token(Token = "0x40014E2")]
        [FieldOffset(Offset = "0x10")]
        public readonly GraphicsList<uint4> Words;

        [Token(Token = "0x40014E3")]
        [FieldOffset(Offset = "0x18")]
        private readonly List<uint> _values;

        [Token(Token = "0x40014E4")]
        [FieldOffset(Offset = "0x20")]
        private int _changedFrom;

        [Token(Token = "0x170007E4")]
        public int Count
        {
            [Token(Token = "0x60014D7")]
            [Address(RVA = "0x4A30EF0", Offset = "0x4A2F8F0", VA = "0x184A30EF0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D7 token=0x60014D7 RVA=0x4A30EF0"); }
        }

        [Token(Token = "0x170007E5")]
        public uint this[int index]
        {
            [Token(Token = "0x60014D8")]
            [Address(RVA = "0x4A30F40", Offset = "0x4A2F940", VA = "0x184A30F40")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D8 token=0x60014D8 RVA=0x4A30F40"); }
        }

        [Token(Token = "0x60014D9")]
        [Address(RVA = "0x4A30FB0", Offset = "0x4A2F9B0", VA = "0x184A30FB0")]
        public PackedIndices(int capacity)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D9 token=0x60014D9 RVA=0x4A30FB0");
        }

        [Token(Token = "0x60014DA")]
        [Address(RVA = "0x4A31150", Offset = "0x4A2FB50", VA = "0x184A31150")]
        public void Add(uint value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DA token=0x60014DA RVA=0x4A31150");
        }

        [Token(Token = "0x60014DB")]
        [Address(RVA = "0x4A311B0", Offset = "0x4A2FBB0", VA = "0x184A311B0")]
        public void Insert(int index, uint value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DB token=0x60014DB RVA=0x4A311B0");
        }

        [Token(Token = "0x60014DC")]
        [Address(RVA = "0x4A31250", Offset = "0x4A2FC50", VA = "0x184A31250")]
        public void RemoveAt(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DC token=0x60014DC RVA=0x4A31250");
        }

        [Token(Token = "0x60014DD")]
        [Address(RVA = "0x4A31320", Offset = "0x4A2FD20", VA = "0x184A31320")]
        public void Clear()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DD token=0x60014DD RVA=0x4A31320");
        }

        [Token(Token = "0x60014DE")]
        [Address(RVA = "0x4A31370", Offset = "0x4A2FD70", VA = "0x184A31370")]
        public void Sort(Comparison<uint> comparison)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DE token=0x60014DE RVA=0x4A31370");
        }

        [Token(Token = "0x60014DF")]
        [Address(RVA = "0x4A31460", Offset = "0x4A2FE60", VA = "0x184A31460")]
        public void Flush()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DF token=0x60014DF RVA=0x4A31460");
        }

        [Token(Token = "0x60014E0")]
        [Address(RVA = "0x4A317A0", Offset = "0x4A301A0", VA = "0x184A317A0")]
        private uint4 Word(int word)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E0 token=0x60014E0 RVA=0x4A317A0");
        }

        [Token(Token = "0x60014E1")]
        [Address(RVA = "0x4A31830", Offset = "0x4A30230", VA = "0x184A31830")]
        private uint Value(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E1 token=0x60014E1 RVA=0x4A31830");
        }
    }

    [Serializable]
    [Token(Token = "0x200031E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40014E5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40014E6")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<Record> _003C_003E9__31_0;

        [Token(Token = "0x40014E7")]
        [FieldOffset(Offset = "0x10")]
        public static Comparison<Cohort> _003C_003E9__42_0;

        [Token(Token = "0x60014E2")]
        [Address(RVA = "0x4A318C0", Offset = "0x4A302C0", VA = "0x184A318C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E2 token=0x60014E2 RVA=0x4A318C0");
        }

        [Token(Token = "0x60014E3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E3 token=0x60014E3 RVA=0x6C2000");
        }

        [Token(Token = "0x60014E4")]
        [Address(RVA = "0x4A31960", Offset = "0x4A30360", VA = "0x184A31960")]
        internal int _003CInitialize_003Eb__31_0(Record left, Record right)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E4 token=0x60014E4 RVA=0x4A31960");
        }

        [Token(Token = "0x60014E5")]
        [Address(RVA = "0x4A319C0", Offset = "0x4A303C0", VA = "0x184A319C0")]
        internal int _003CRebuildRuns_003Eb__42_0(Cohort left, Cohort right)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E5 token=0x60014E5 RVA=0x4A319C0");
        }
    }

    [Token(Token = "0x40014BF")]
    [FieldOffset(Offset = "0x10")]
    private readonly Texture2DListStorage _main;

    [Token(Token = "0x40014C0")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture2DListStorage _bump;

    [Token(Token = "0x40014C1")]
    [FieldOffset(Offset = "0x20")]
    private readonly float _mipBias;

    [Token(Token = "0x40014C2")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<StaticDeferredDecal, Record> _records;

    [Token(Token = "0x40014C3")]
    [FieldOffset(Offset = "0x30")]
    private readonly SortedDictionary<int, Dictionary<DecalRenderState, Cohort>> _groups;

    [Token(Token = "0x40014C4")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<Record> _slots;

    [Token(Token = "0x40014C5")]
    [FieldOffset(Offset = "0x40")]
    private readonly Stack<int> _freeRecords;

    [Token(Token = "0x40014C6")]
    [FieldOffset(Offset = "0x48")]
    private readonly Dictionary<DecalData.MaterialData, int> _materialIndices;

    [Token(Token = "0x40014C7")]
    [FieldOffset(Offset = "0x50")]
    private readonly List<int> _materialRefs;

    [Token(Token = "0x40014C8")]
    [FieldOffset(Offset = "0x58")]
    private readonly Stack<int> _freeMaterials;

    [Token(Token = "0x40014C9")]
    [FieldOffset(Offset = "0x60")]
    private readonly List<DecalBatch> _items;

    [Token(Token = "0x40014CA")]
    [FieldOffset(Offset = "0x68")]
    private readonly Comparison<uint> _compareIndices;

    [Token(Token = "0x40014CB")]
    [FieldOffset(Offset = "0x70")]
    private GraphicsList<DecalData.InstanceData> _instances;

    [Token(Token = "0x40014CC")]
    [FieldOffset(Offset = "0x78")]
    private GraphicsList<DecalData.MaterialData> _materials;

    [Token(Token = "0x40014CD")]
    [FieldOffset(Offset = "0x80")]
    private PackedIndices _indices;

    [Token(Token = "0x40014CE")]
    [FieldOffset(Offset = "0x88")]
    private int _nextCohort;

    [Token(Token = "0x40014CF")]
    [FieldOffset(Offset = "0x8C")]
    private int _nextRecord;

    [Token(Token = "0x40014D0")]
    [FieldOffset(Offset = "0x90")]
    private int _changes;

    [Token(Token = "0x40014D1")]
    [FieldOffset(Offset = "0x94")]
    private bool _initialized;

    [Token(Token = "0x40014D2")]
    [FieldOffset(Offset = "0x95")]
    private bool _orderDirty;

    [Token(Token = "0x40014D3")]
    [FieldOffset(Offset = "0x96")]
    private bool _rebuildIndices;

    [Token(Token = "0x40014D4")]
    [FieldOffset(Offset = "0x97")]
    private bool _runsDirty;

    [Token(Token = "0x40014D5")]
    [FieldOffset(Offset = "0x98")]
    private bool _disposed;

    [Token(Token = "0x170007E3")]
    public IReadOnlyList<DecalBatch> Items
    {
        [Token(Token = "0x60014BB")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BB token=0x60014BB RVA=0x7227C0"); }
    }

    [Token(Token = "0x60014BC")]
    [Address(RVA = "0x4A2A700", Offset = "0x4A29100", VA = "0x184A2A700")]
    public DecalBatches(Texture2DListStorage main, Texture2DListStorage bump, float mipBias)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BC token=0x60014BC RVA=0x4A2A700");
    }

    [Token(Token = "0x60014BD")]
    [Address(RVA = "0x4A2AD90", Offset = "0x4A29790", VA = "0x184A2AD90")]
    public void Set(StaticDeferredDecal key, DecalData data, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BD token=0x60014BD RVA=0x4A2AD90");
    }

    [Token(Token = "0x60014BE")]
    [Address(RVA = "0x4A2B190", Offset = "0x4A29B90", VA = "0x184A2B190")]
    public void SetActive(StaticDeferredDecal key, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BE token=0x60014BE RVA=0x4A2B190");
    }

    [Token(Token = "0x60014BF")]
    [Address(RVA = "0x4A2B260", Offset = "0x4A29C60", VA = "0x184A2B260")]
    public void Remove(StaticDeferredDecal key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BF token=0x60014BF RVA=0x4A2B260");
    }

    [Token(Token = "0x60014C0")]
    [Address(RVA = "0x4A2B630", Offset = "0x4A2A030", VA = "0x184A2B630")]
    public bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C0 token=0x60014C0 RVA=0x4A2B630");
    }

    [Token(Token = "0x60014C1")]
    [Address(RVA = "0x4A2BBC0", Offset = "0x4A2A5C0", VA = "0x184A2BBC0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C1 token=0x60014C1 RVA=0x4A2BBC0");
    }

    [Token(Token = "0x60014C2")]
    [Address(RVA = "0x4A2C320", Offset = "0x4A2AD20", VA = "0x184A2C320")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C2 token=0x60014C2 RVA=0x4A2C320");
    }

    [Token(Token = "0x60014C3")]
    [Address(RVA = "0x4A2CAC0", Offset = "0x4A2B4C0", VA = "0x184A2CAC0")]
    private Cohort GetCohort(DecalData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C3 token=0x60014C3 RVA=0x4A2CAC0");
    }

    [Token(Token = "0x60014C4")]
    [Address(RVA = "0x4A2CE60", Offset = "0x4A2B860", VA = "0x184A2CE60")]
    private void ReleaseCohort(Cohort group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C4 token=0x60014C4 RVA=0x4A2CE60");
    }

    [Token(Token = "0x60014C5")]
    [Address(RVA = "0x4A2D060", Offset = "0x4A2BA60", VA = "0x184A2D060")]
    private void SetActive(Record record, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C5 token=0x60014C5 RVA=0x4A2D060");
    }

    [Token(Token = "0x60014C6")]
    [Address(RVA = "0x4A2D270", Offset = "0x4A2BC70", VA = "0x184A2D270")]
    private void CollectActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C6 token=0x60014C6 RVA=0x4A2D270");
    }

    [Token(Token = "0x60014C7")]
    [Address(RVA = "0x4A2D440", Offset = "0x4A2BE40", VA = "0x184A2D440")]
    private int FindIndex(uint id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C7 token=0x60014C7 RVA=0x4A2D440");
    }

    [Token(Token = "0x60014C8")]
    [Address(RVA = "0x4A2D670", Offset = "0x4A2C070", VA = "0x184A2D670")]
    private int CompareIndices(uint left, uint right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C8 token=0x60014C8 RVA=0x4A2D670");
    }

    [Token(Token = "0x60014C9")]
    [Address(RVA = "0x4A2D7C0", Offset = "0x4A2C1C0", VA = "0x184A2D7C0")]
    private void AllocateRecord(Record record)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C9 token=0x60014C9 RVA=0x4A2D7C0");
    }

    [Token(Token = "0x60014CA")]
    [Address(RVA = "0x4A2DA50", Offset = "0x4A2C450", VA = "0x184A2DA50")]
    private void WriteRecord(Record record)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CA token=0x60014CA RVA=0x4A2DA50");
    }

    [Token(Token = "0x60014CB")]
    [Address(RVA = "0x4A2E0D0", Offset = "0x4A2CAD0", VA = "0x184A2E0D0")]
    private int AcquireMaterial(DecalData.MaterialData parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CB token=0x60014CB RVA=0x4A2E0D0");
    }

    [Token(Token = "0x60014CC")]
    [Address(RVA = "0x4A2E5F0", Offset = "0x4A2CFF0", VA = "0x184A2E5F0")]
    private void ReleaseMaterial(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CC token=0x60014CC RVA=0x4A2E5F0");
    }

    [Token(Token = "0x60014CD")]
    [Address(RVA = "0x4A2E840", Offset = "0x4A2D240", VA = "0x184A2E840")]
    private bool RebuildRuns()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CD token=0x60014CD RVA=0x4A2E840");
    }

    [Token(Token = "0x60014CE")]
    [Address(RVA = "0x4A2F370", Offset = "0x4A2DD70", VA = "0x184A2F370")]
    private DecalBatch CreateOrReuseBatch(List<DecalBatch> previous, DecalRenderState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CE token=0x60014CE RVA=0x4A2F370");
    }

    [Token(Token = "0x60014CF")]
    [Address(RVA = "0x4A2F580", Offset = "0x4A2DF80", VA = "0x184A2F580")]
    private void ApplyOrder(bool activeOnly)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CF token=0x60014CF RVA=0x4A2F580");
    }

    [Token(Token = "0x60014D0")]
    [Address(RVA = "0x4A2FAF0", Offset = "0x4A2E4F0", VA = "0x184A2FAF0")]
    private static bool SameData(DecalData left, DecalData right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D0 token=0x60014D0 RVA=0x4A2FAF0");
    }

    [Token(Token = "0x60014D1")]
    [Address(RVA = "0x4A2FFE0", Offset = "0x4A2E9E0", VA = "0x184A2FFE0")]
    private static bool SameInstance(DecalData.InstanceData left, DecalData.InstanceData right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D1 token=0x60014D1 RVA=0x4A2FFE0");
    }

    [Token(Token = "0x60014D2")]
    [Address(RVA = "0x4A30100", Offset = "0x4A2EB00", VA = "0x184A30100")]
    private void ThrowIfDisposed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D2 token=0x60014D2 RVA=0x4A30100");
    }

    [Token(Token = "0x60014D3")]
    [Address(RVA = "0x4A30170", Offset = "0x4A2EB70", VA = "0x184A30170")]
    private static List<Cohort> Sort(List<List<Cohort>> queues)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D3 token=0x60014D3 RVA=0x4A30170");
    }

    [Token(Token = "0x60014D4")]
    [Address(RVA = "0x4A308E0", Offset = "0x4A2F2E0", VA = "0x184A308E0")]
    private static List<(int, int, int)[]> ComputePaths(List<List<Cohort>> queues)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D4 token=0x60014D4 RVA=0x4A308E0");
    }
}
