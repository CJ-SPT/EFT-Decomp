// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.Utils;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000306")]
internal sealed class DetailsResources : IDisposable
{
    [Token(Token = "0x4001443")]
    private const int MinInstanceCapacity = 1024;

    [Token(Token = "0x4001444")]
    private const int Float4Bytes = 16;

    [Token(Token = "0x4001445")]
    private const int InstanceGpuBytes = 64;

    [Token(Token = "0x4001446")]
    [FieldOffset(Offset = "0x10")]
    private readonly DetailsProfile _profile;

    [Token(Token = "0x4001447")]
    [FieldOffset(Offset = "0x18")]
    private readonly DetailDrawLayout _drawLayout;

    [Token(Token = "0x4001448")]
    [FieldOffset(Offset = "0x20")]
    private readonly int[] _prototypeCounts;

    [Token(Token = "0x4001449")]
    [FieldOffset(Offset = "0x28")]
    private readonly GpuBufferCompactor _compactor;

    [Token(Token = "0x400144A")]
    [FieldOffset(Offset = "0x30")]
    private GraphicsBuffer _transforms;

    [Token(Token = "0x400144B")]
    [FieldOffset(Offset = "0x38")]
    private GraphicsBuffer _cullData;

    [Token(Token = "0x400144C")]
    [FieldOffset(Offset = "0x40")]
    private GraphicsBuffer _destinationTransforms;

    [Token(Token = "0x400144D")]
    [FieldOffset(Offset = "0x48")]
    private GraphicsBuffer _destinationCullData;

    [Token(Token = "0x400144E")]
    [FieldOffset(Offset = "0x50")]
    private GraphicsBuffer _lodPrototypes;

    [Token(Token = "0x400144F")]
    [FieldOffset(Offset = "0x58")]
    private ConstantBuffer<DetailWindCB> _windCb;

    [Token(Token = "0x4001450")]
    [FieldOffset(Offset = "0x60")]
    private Texture2D _flatNormal;

    [Token(Token = "0x4001451")]
    [FieldOffset(Offset = "0x68")]
    private GraphicsBuffer _boundCullData;

    [Token(Token = "0x4001452")]
    [FieldOffset(Offset = "0x70")]
    private int _residentCount;

    [Token(Token = "0x4001453")]
    [FieldOffset(Offset = "0x74")]
    private bool _countsDirty;

    [Token(Token = "0x4001454")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private int CommandVersion__BackingField;

    [Token(Token = "0x170007CE")]
    public int CommandVersion
    {
        [Token(Token = "0x6001476")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001476 nativeRVA=0x927290.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CommandVersion__BackingField;
        }
        [Token(Token = "0x6001477")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001477 nativeRVA=0xBBFAF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.CommandVersion__BackingField = value;
        }
    }

    [Token(Token = "0x170007CF")]
    public int ResidentCount
    {
        [Token(Token = "0x6001478")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        get
        {
            // Reimplemented token=0x06001478 nativeRVA=0xFCDD40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._residentCount;
        }
    }

    [Token(Token = "0x170007D0")]
    public int InstanceCount
    {
        [Token(Token = "0x6001479")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        get
        {
            // Reimplemented token=0x06001479 nativeRVA=0xFCDD40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._residentCount;
        }
    }

    [Token(Token = "0x170007D1")]
    public int DrawCount
    {
        [Token(Token = "0x600147A")]
        [Address(RVA = "0x4B9BBE0", Offset = "0x4B9A5E0", VA = "0x184B9BBE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147A token=0x600147A RVA=0x4B9BBE0"); }
    }

    [Token(Token = "0x170007D2")]
    public long ResidentGpuBytesUsed
    {
        [Token(Token = "0x600147B")]
        [Address(RVA = "0x4B9BC30", Offset = "0x4B9A630", VA = "0x184B9BC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147B token=0x600147B RVA=0x4B9BC30"); }
    }

    [Token(Token = "0x170007D3")]
    public long ResidentGpuBytesAllocated
    {
        [Token(Token = "0x600147C")]
        [Address(RVA = "0x4B9BC40", Offset = "0x4B9A640", VA = "0x184B9BC40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147C token=0x600147C RVA=0x4B9BC40"); }
    }

    [Token(Token = "0x170007D4")]
    public DetailResidentBuffers ResidentBuffers
    {
        [Token(Token = "0x600147D")]
        [Address(RVA = "0x4B9BD40", Offset = "0x4B9A740", VA = "0x184B9BD40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147D token=0x600147D RVA=0x4B9BD40"); }
    }

    [Token(Token = "0x170007D5")]
    public DetailDrawInput DrawInput
    {
        [Token(Token = "0x600147E")]
        [Address(RVA = "0x4B9BD70", Offset = "0x4B9A770", VA = "0x184B9BD70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147E token=0x600147E RVA=0x4B9BD70"); }
    }

    [Token(Token = "0x170007D6")]
    private int InstanceCapacity
    {
        [Token(Token = "0x600147F")]
        [Address(RVA = "0x4B9BE60", Offset = "0x4B9A860", VA = "0x184B9BE60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147F token=0x600147F RVA=0x4B9BE60"); }
    }

    [Token(Token = "0x6001480")]
    [Address(RVA = "0x4B9BEE0", Offset = "0x4B9A8E0", VA = "0x184B9BEE0")]
    public DetailsResources(DetailsProfile profile, DetailCollection collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001480 token=0x6001480 RVA=0x4B9BEE0");
    }

    [Token(Token = "0x6001481")]
    [Address(RVA = "0x4B9CC10", Offset = "0x4B9B610", VA = "0x184B9CC10")]
    public DetailCullingInput GetCullingInput(bool writeShadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001481 token=0x6001481 RVA=0x4B9CC10");
    }

    [Token(Token = "0x6001482")]
    [Address(RVA = "0x4B9CE80", Offset = "0x4B9B880", VA = "0x184B9CE80")]
    public void UpdateWind(Vector3 tramplePosition, Vector3 trampleDirection, float trampleRadius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001482 token=0x6001482 RVA=0x4B9CE80");
    }

    [Token(Token = "0x6001483")]
    [Address(RVA = "0x4B9D1C0", Offset = "0x4B9BBC0", VA = "0x184B9D1C0")]
    public void ReservePending(int pendingInstances)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001483 token=0x6001483 RVA=0x4B9D1C0");
    }

    [Token(Token = "0x6001484")]
    [Address(RVA = "0x4B9D1D0", Offset = "0x4B9BBD0", VA = "0x184B9D1D0")]
    public int PendingStart(int pendingOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001484 token=0x6001484 RVA=0x4B9D1D0");
    }

    [Token(Token = "0x6001485")]
    [Address(RVA = "0x4B9D1E0", Offset = "0x4B9BBE0", VA = "0x184B9D1E0")]
    public void CommitUpload(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001485 token=0x6001485 RVA=0x4B9D1E0");
    }

    [Token(Token = "0x6001486")]
    [Address(RVA = "0x4B9D210", Offset = "0x4B9BC10", VA = "0x184B9D210")]
    public void Trim(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001486 token=0x6001486 RVA=0x4B9D210");
    }

    [Token(Token = "0x6001487")]
    [Address(RVA = "0x4B9D220", Offset = "0x4B9BC20", VA = "0x184B9D220")]
    public int Compact(GpuCopyRange[] ranges, int rangeCount, int groupCount, int residentCount, int[] prototypeCounts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001487 token=0x6001487 RVA=0x4B9D220");
    }

    [Token(Token = "0x6001488")]
    [Address(RVA = "0x4B9D2A0", Offset = "0x4B9BCA0", VA = "0x184B9D2A0")]
    private void CommitCompaction(int residentCount, int[] prototypeCounts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001488 token=0x6001488 RVA=0x4B9D2A0");
    }

    [Token(Token = "0x6001489")]
    [Address(RVA = "0x4B9D600", Offset = "0x4B9C000", VA = "0x184B9D600")]
    private int CopyCompactionRanges(GpuCopyRange[] ranges, int rangeCount, int groupCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001489 token=0x6001489 RVA=0x4B9D600");
    }

    [Token(Token = "0x600148A")]
    [Address(RVA = "0x4B9D820", Offset = "0x4B9C220", VA = "0x184B9D820")]
    public void CopyUploadTransforms(GraphicsBuffer rows, GraphicsBuffer cull, int residentStart, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148A token=0x600148A RVA=0x4B9D820");
    }

    [Token(Token = "0x600148B")]
    [Address(RVA = "0x4B9D8C0", Offset = "0x4B9C2C0", VA = "0x184B9D8C0")]
    public void AdjustPrototypeCounts(int[] perPrototype, int offset, int count, int sign)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148B token=0x600148B RVA=0x4B9D8C0");
    }

    [Token(Token = "0x600148C")]
    [Address(RVA = "0x4B9D970", Offset = "0x4B9C370", VA = "0x184B9D970")]
    public void CopyPrototypeCountsTo(int[] destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148C token=0x600148C RVA=0x4B9D970");
    }

    [Token(Token = "0x600148D")]
    [Address(RVA = "0x4B9D9E0", Offset = "0x4B9C3E0", VA = "0x184B9D9E0")]
    public void RefreshCapacities()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148D token=0x600148D RVA=0x4B9D9E0");
    }

    [Token(Token = "0x600148E")]
    [Address(RVA = "0x4B9DA20", Offset = "0x4B9C420", VA = "0x184B9DA20")]
    public void UpdatePerFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148E token=0x600148E RVA=0x4B9DA20");
    }

    [Token(Token = "0x600148F")]
    [Address(RVA = "0x4B9DBD0", Offset = "0x4B9C5D0", VA = "0x184B9DBD0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148F token=0x600148F RVA=0x4B9DBD0");
    }

    [Token(Token = "0x6001490")]
    [Address(RVA = "0x4B9E2C0", Offset = "0x4B9CCC0", VA = "0x184B9E2C0")]
    private void EnsureInstanceCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001490 token=0x6001490 RVA=0x4B9E2C0");
    }

    [Token(Token = "0x6001491")]
    [Address(RVA = "0x4B9E4D0", Offset = "0x4B9CED0", VA = "0x184B9E4D0")]
    private void EnsureDestinationCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001491 token=0x6001491 RVA=0x4B9E4D0");
    }

    [Token(Token = "0x6001492")]
    [Address(RVA = "0x4B9E800", Offset = "0x4B9D200", VA = "0x184B9E800")]
    private GraphicsBuffer GrowBuffer(GraphicsBuffer buffer, int newElementCount, int residentElements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001492 token=0x6001492 RVA=0x4B9E800");
    }

    [Token(Token = "0x6001493")]
    [Address(RVA = "0x4B9E8E0", Offset = "0x4B9D2E0", VA = "0x184B9E8E0")]
    private void BindStaticTextures(DetailsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001493 token=0x6001493 RVA=0x4B9E8E0");
    }

    [Token(Token = "0x6001494")]
    [Address(RVA = "0x4B9ED20", Offset = "0x4B9D720", VA = "0x184B9ED20")]
    private static Vector4 LodScreenSizes(DetailPrototypeAsset prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001494 token=0x6001494 RVA=0x4B9ED20");
    }
}
