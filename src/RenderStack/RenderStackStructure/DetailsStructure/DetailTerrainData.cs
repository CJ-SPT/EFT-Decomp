// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002D8")]
public sealed class DetailTerrainData : DetailBakeData
{
    [Token(Token = "0x20002D9")]
    private struct TerrainHeader
    {
        [Token(Token = "0x40012D0")]
        [FieldOffset(Offset = "0x0")]
        public float OriginX;

        [Token(Token = "0x40012D1")]
        [FieldOffset(Offset = "0x4")]
        public float OriginY;

        [Token(Token = "0x40012D2")]
        [FieldOffset(Offset = "0x8")]
        public float OriginZ;

        [Token(Token = "0x40012D3")]
        [FieldOffset(Offset = "0xC")]
        public float TexelSize;

        [Token(Token = "0x40012D4")]
        [FieldOffset(Offset = "0x10")]
        public int TexelsPerChunk;

        [Token(Token = "0x40012D5")]
        [FieldOffset(Offset = "0x14")]
        public int ChunksX;

        [Token(Token = "0x40012D6")]
        [FieldOffset(Offset = "0x18")]
        public int ChunksZ;

        [Token(Token = "0x40012D7")]
        [FieldOffset(Offset = "0x1C")]
        public int PrototypeCount;

        [Token(Token = "0x40012D8")]
        [FieldOffset(Offset = "0x20")]
        public int MaxChunkInstanceCount;
    }

    [Token(Token = "0x20002DA")]
    private struct DirectoryEntry
    {
        [Token(Token = "0x40012D9")]
        [FieldOffset(Offset = "0x0")]
        public int ByteOffset;

        [Token(Token = "0x40012DA")]
        [FieldOffset(Offset = "0x4")]
        public int ByteLength;

        [Token(Token = "0x40012DB")]
        [FieldOffset(Offset = "0x8")]
        public int InstanceCount;

        [Token(Token = "0x40012DC")]
        [FieldOffset(Offset = "0xC")]
        public float MinY;

        [Token(Token = "0x40012DD")]
        [FieldOffset(Offset = "0x10")]
        public float MaxY;

        [Token(Token = "0x40012DE")]
        [FieldOffset(Offset = "0x14")]
        public int Reserved;
    }

    [Serializable]
    [Token(Token = "0x20002DB")]
    public struct PrototypeBakeParams
    {
        [Token(Token = "0x40012DF")]
        [FieldOffset(Offset = "0x0")]
        [Min(0f)]
        public float MinWidth;

        [Token(Token = "0x40012E0")]
        [FieldOffset(Offset = "0x4")]
        [Min(0f)]
        public float MaxWidth;

        [Token(Token = "0x40012E1")]
        [FieldOffset(Offset = "0x8")]
        [Min(0f)]
        public float MinHeight;

        [Token(Token = "0x40012E2")]
        [FieldOffset(Offset = "0xC")]
        [Min(0f)]
        public float MaxHeight;

        [Token(Token = "0x40012E3")]
        [FieldOffset(Offset = "0x10")]
        [Min(0.01f)]
        public float NoiseSpread;

        [Token(Token = "0x40012E4")]
        [FieldOffset(Offset = "0x14")]
        [Range(0f, 1f)]
        public float SlopeAlign;

        [Token(Token = "0x40012E5")]
        [FieldOffset(Offset = "0x18")]
        [Min(0f)]
        public float EdgeFadeScale;

        [Token(Token = "0x40012E6")]
        [FieldOffset(Offset = "0x1C")]
        [HideInInspector]
        public float Reserved;

        [Token(Token = "0x17000788")]
        public static PrototypeBakeParams Default
        {
            [Token(Token = "0x600133E")]
            [Address(RVA = "0x4B7F3D0", Offset = "0x4B7DDD0", VA = "0x184B7F3D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133E token=0x600133E RVA=0x4B7F3D0"); }
        }
    }

    [Token(Token = "0x20002DC")]
    public readonly struct ChunkInfo
    {
        [Token(Token = "0x40012E7")]
        [FieldOffset(Offset = "0x0")]
        public readonly int ByteOffset;

        [Token(Token = "0x40012E8")]
        [FieldOffset(Offset = "0x4")]
        public readonly int ByteLength;

        [Token(Token = "0x40012E9")]
        [FieldOffset(Offset = "0x8")]
        public readonly int InstanceCount;

        [Token(Token = "0x40012EA")]
        [FieldOffset(Offset = "0xC")]
        public readonly int WorkItemCount;

        [Token(Token = "0x40012EB")]
        [FieldOffset(Offset = "0x10")]
        public readonly float MinY;

        [Token(Token = "0x40012EC")]
        [FieldOffset(Offset = "0x14")]
        public readonly float MaxY;

        [Token(Token = "0x17000789")]
        public bool IsEmpty
        {
            [Token(Token = "0x6001341")]
            [Address(RVA = "0x4B7F470", Offset = "0x4B7DE70", VA = "0x184B7F470")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001341 token=0x6001341 RVA=0x4B7F470"); }
        }

        [Token(Token = "0x600133F")]
        [Address(RVA = "0x4B7F410", Offset = "0x4B7DE10", VA = "0x184B7F410")]
        public ChunkInfo(int byteOffset, int byteLength, int instanceCount, float minY, float maxY)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133F token=0x600133F RVA=0x4B7F410");
        }

        [Token(Token = "0x6001340")]
        [Address(RVA = "0x4B7F440", Offset = "0x4B7DE40", VA = "0x184B7F440")]
        public ChunkInfo(int byteOffset, int byteLength, int instanceCount, int workItemCount, float minY, float maxY)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001340 token=0x6001340 RVA=0x4B7F440");
        }
    }

    [Token(Token = "0x40012BF")]
    internal const int Version = 2;

    [Token(Token = "0x40012C0")]
    [FieldOffset(Offset = "0x0")]
    internal static readonly int Magic;

    [Token(Token = "0x40012C1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int TerrainHeaderSize;

    [Token(Token = "0x40012C2")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int DirectoryEntrySize;

    [Token(Token = "0x40012C3")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Header("Terrain Placement")]
    private PrototypeBakeParams[] _bakeParams;

    [NonSerialized]
    [Token(Token = "0x40012C4")]
    [FieldOffset(Offset = "0x48")]
    private bool _parsed;

    [NonSerialized]
    [Token(Token = "0x40012C5")]
    [FieldOffset(Offset = "0x49")]
    private bool _parseFailed;

    [NonSerialized]
    [Token(Token = "0x40012C6")]
    [FieldOffset(Offset = "0x4C")]
    private Vector3 _origin;

    [NonSerialized]
    [Token(Token = "0x40012C7")]
    [FieldOffset(Offset = "0x58")]
    private float _texelSize;

    [NonSerialized]
    [Token(Token = "0x40012C8")]
    [FieldOffset(Offset = "0x5C")]
    private int _texelsPerChunk;

    [NonSerialized]
    [Token(Token = "0x40012C9")]
    [FieldOffset(Offset = "0x60")]
    private int _chunksX;

    [NonSerialized]
    [Token(Token = "0x40012CA")]
    [FieldOffset(Offset = "0x64")]
    private int _chunksZ;

    [NonSerialized]
    [Token(Token = "0x40012CB")]
    [FieldOffset(Offset = "0x68")]
    private int _maxChunkInstanceCount;

    [NonSerialized]
    [Token(Token = "0x40012CC")]
    [FieldOffset(Offset = "0x6C")]
    private int _totalInstanceCount;

    [NonSerialized]
    [Token(Token = "0x40012CD")]
    [FieldOffset(Offset = "0x70")]
    private int _maxUsedPrototypeIndex;

    [NonSerialized]
    [Token(Token = "0x40012CE")]
    [FieldOffset(Offset = "0x78")]
    private ChunkInfo[] _chunks;

    [NonSerialized]
    [Token(Token = "0x40012CF")]
    [FieldOffset(Offset = "0x80")]
    private int _payloadStart;

    [Token(Token = "0x1700077C")]
    public Vector3 Origin
    {
        [Token(Token = "0x600131E")]
        [Address(RVA = "0x4B7D580", Offset = "0x4B7BF80", VA = "0x184B7D580")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600131E token=0x600131E RVA=0x4B7D580"); }
    }

    [Token(Token = "0x1700077D")]
    public float TexelSize
    {
        [Token(Token = "0x600131F")]
        [Address(RVA = "0x4B7D5C0", Offset = "0x4B7BFC0", VA = "0x184B7D5C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600131F token=0x600131F RVA=0x4B7D5C0"); }
    }

    [Token(Token = "0x1700077E")]
    public int TexelsPerChunk
    {
        [Token(Token = "0x6001320")]
        [Address(RVA = "0x4B7D5E0", Offset = "0x4B7BFE0", VA = "0x184B7D5E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001320 token=0x6001320 RVA=0x4B7D5E0"); }
    }

    [Token(Token = "0x1700077F")]
    public int ChunksX
    {
        [Token(Token = "0x6001321")]
        [Address(RVA = "0x4B7D600", Offset = "0x4B7C000", VA = "0x184B7D600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001321 token=0x6001321 RVA=0x4B7D600"); }
    }

    [Token(Token = "0x17000780")]
    public int ChunksZ
    {
        [Token(Token = "0x6001322")]
        [Address(RVA = "0x4B7D620", Offset = "0x4B7C020", VA = "0x184B7D620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001322 token=0x6001322 RVA=0x4B7D620"); }
    }

    [Token(Token = "0x17000781")]
    public int ChunkCount
    {
        [Token(Token = "0x6001323")]
        [Address(RVA = "0x4B7D640", Offset = "0x4B7C040", VA = "0x184B7D640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001323 token=0x6001323 RVA=0x4B7D640"); }
    }

    [Token(Token = "0x17000782")]
    public int MaxChunkInstanceCount
    {
        [Token(Token = "0x6001324")]
        [Address(RVA = "0x4B7D670", Offset = "0x4B7C070", VA = "0x184B7D670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001324 token=0x6001324 RVA=0x4B7D670"); }
    }

    [Token(Token = "0x17000783")]
    public int TotalInstanceCount
    {
        [Token(Token = "0x6001325")]
        [Address(RVA = "0x4B7D690", Offset = "0x4B7C090", VA = "0x184B7D690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001325 token=0x6001325 RVA=0x4B7D690"); }
    }

    [Token(Token = "0x17000784")]
    public float ChunkWorldSize
    {
        [Token(Token = "0x6001326")]
        [Address(RVA = "0x4B7D6B0", Offset = "0x4B7C0B0", VA = "0x184B7D6B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001326 token=0x6001326 RVA=0x4B7D6B0"); }
    }

    [Token(Token = "0x17000785")]
    public bool IsParsed
    {
        [Token(Token = "0x6001327")]
        [Address(RVA = "0x4B7D6E0", Offset = "0x4B7C0E0", VA = "0x184B7D6E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001327 token=0x6001327 RVA=0x4B7D6E0"); }
    }

    [Token(Token = "0x17000786")]
    internal int BakeParamCount
    {
        [Token(Token = "0x600132A")]
        [Address(RVA = "0x4B7D920", Offset = "0x4B7C320", VA = "0x184B7D920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132A token=0x600132A RVA=0x4B7D920"); }
    }

    [Token(Token = "0x17000787")]
    internal float MaxPlacementHeight
    {
        [Token(Token = "0x600132C")]
        [Address(RVA = "0x4B7D980", Offset = "0x4B7C380", VA = "0x184B7D980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132C token=0x600132C RVA=0x4B7D980"); }
    }

    [Token(Token = "0x6001328")]
    [Address(RVA = "0x4B7D700", Offset = "0x4B7C100", VA = "0x184B7D700")]
    internal void UploadBakeParamsTo(GraphicsBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001328 token=0x6001328 RVA=0x4B7D700");
    }

    [Token(Token = "0x6001329")]
    [Address(RVA = "0x4B7D710", Offset = "0x4B7C110", VA = "0x184B7D710")]
    internal void UploadBakeParamsTo(GraphicsBuffer buffer, int destinationStart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001329 token=0x6001329 RVA=0x4B7D710");
    }

    [Token(Token = "0x600132B")]
    [Address(RVA = "0x4B7D930", Offset = "0x4B7C330", VA = "0x184B7D930")]
    internal PrototypeBakeParams GetBakeParams(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132B token=0x600132B RVA=0x4B7D930");
    }

    [Token(Token = "0x600132D")]
    [Address(RVA = "0x4B7DA90", Offset = "0x4B7C490", VA = "0x184B7DA90")]
    internal void SetBakeParams(PrototypeBakeParams[] bakeParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132D token=0x600132D RVA=0x4B7DA90");
    }

    [Token(Token = "0x600132E")]
    [Address(RVA = "0x4B7DBC0", Offset = "0x4B7C5C0", VA = "0x184B7DBC0")]
    internal static float BoundsHeight(in PrototypeBakeParams bakeParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132E token=0x600132E RVA=0x4B7DBC0");
    }

    [Token(Token = "0x600132F")]
    [Address(RVA = "0x4B7DBE0", Offset = "0x4B7C5E0", VA = "0x184B7DBE0")]
    public ChunkInfo GetChunk(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132F token=0x600132F RVA=0x4B7DBE0");
    }

    [Token(Token = "0x6001330")]
    [Address(RVA = "0x4B7DC50", Offset = "0x4B7C650", VA = "0x184B7DC50")]
    public ChunkInfo GetChunk(int x, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001330 token=0x6001330 RVA=0x4B7DC50");
    }

    [Token(Token = "0x6001331")]
    [Address(RVA = "0x4B7DCD0", Offset = "0x4B7C6D0", VA = "0x184B7DCD0")]
    internal int GetInstanceCount(int chunkIndex, uint densityScale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001331 token=0x6001331 RVA=0x4B7DCD0");
    }

    [Token(Token = "0x6001332")]
    [Address(RVA = "0x4B7DE10", Offset = "0x4B7C810", VA = "0x184B7DE10")]
    internal void GetChunkMetrics(int chunkIndex, int prototypeCount, uint densityScale, out int instanceCount, out int workItemCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001332 token=0x6001332 RVA=0x4B7DE10");
    }

    [Token(Token = "0x6001333")]
    [Address(RVA = "0x4B7E1C0", Offset = "0x4B7CBC0", VA = "0x184B7E1C0")]
    public Vector3 GetChunkOrigin(int x, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001333 token=0x6001333 RVA=0x4B7E1C0");
    }

    [Token(Token = "0x6001334")]
    [Address(RVA = "0x4B7E240", Offset = "0x4B7CC40", VA = "0x184B7E240")]
    internal byte[] GetChunkPayloadBytes(in ChunkInfo chunk, out int offset, out int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001334 token=0x6001334 RVA=0x4B7E240");
    }

    [Token(Token = "0x6001335")]
    [Address(RVA = "0x4B7E310", Offset = "0x4B7CD10", VA = "0x184B7E310", Slot = "6")]
    protected override void OnPayloadChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001335 token=0x6001335 RVA=0x4B7E310");
    }

    [Token(Token = "0x6001336")]
    [Address(RVA = "0x4B7E380", Offset = "0x4B7CD80", VA = "0x184B7E380", Slot = "7")]
    protected override bool ValidateData(DetailCollection collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001336 token=0x6001336 RVA=0x4B7E380");
    }

    [Token(Token = "0x6001337")]
    [Address(RVA = "0x4B7E550", Offset = "0x4B7CF50", VA = "0x184B7E550")]
    private bool HasValidBakeParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001337 token=0x6001337 RVA=0x4B7E550");
    }

    [Token(Token = "0x6001338")]
    [Address(RVA = "0x4B7E570", Offset = "0x4B7CF70", VA = "0x184B7E570")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001338 token=0x6001338 RVA=0x4B7E570");
    }

    [Token(Token = "0x6001339")]
    [Address(RVA = "0x4B7E7E0", Offset = "0x4B7D1E0", VA = "0x184B7E7E0")]
    private void EnsureParsed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001339 token=0x6001339 RVA=0x4B7E7E0");
    }

    [Token(Token = "0x600133A")]
    [Address(RVA = "0x4B7EFE0", Offset = "0x4B7D9E0", VA = "0x184B7EFE0")]
    private static bool TryReadVisibleMetrics(
        byte[] bytes,
        int offset,
        int length,
        int texelsPerChunk,
        int bakedPrototypeCount,
        int visiblePrototypeCount,
        out int workItemCount,
        out int instanceCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133A token=0x600133A RVA=0x4B7EFE0");
    }

    [Token(Token = "0x600133B")]
    [Address(RVA = "0x4B7F0E0", Offset = "0x4B7DAE0", VA = "0x184B7F0E0")]
    private static bool TryReadChunkMetrics(
        byte[] bytes,
        int offset,
        int length,
        int texelsPerChunk,
        int prototypeCount,
        out int workItemCount,
        out int instanceCount,
        out int maxUsedPrototypeIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133B token=0x600133B RVA=0x4B7F0E0");
    }

    [Token(Token = "0x600133C")]
    [Address(RVA = "0x4B7F1E0", Offset = "0x4B7DBE0", VA = "0x184B7F1E0")]
    public DetailTerrainData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133C token=0x600133C RVA=0x4B7F1E0");
    }

    [Token(Token = "0x600133D")]
    [Address(RVA = "0x4B7F2B0", Offset = "0x4B7DCB0", VA = "0x184B7F2B0")]
    static DetailTerrainData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133D token=0x600133D RVA=0x4B7F2B0");
    }
}
