// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002F9")]
internal sealed class DetailUpload : IDisposable
{
    [Token(Token = "0x20002FA")]
    private readonly struct PinnedPayload : IDisposable
    {
        [Token(Token = "0x40013CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly GCHandle _handle;

        [Token(Token = "0x40013CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private readonly unsafe byte* _ptr;

        [Token(Token = "0x40013D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly byte[] Bytes;

        [Token(Token = "0x6001407")]
        [Address(RVA = "0x4B93E60", Offset = "0x4B92860", VA = "0x184B93E60")]
        public PinnedPayload(byte[] bytes)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001407 token=0x6001407 RVA=0x4B93E60");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001408")]
        [Address(RVA = "0x4B93F40", Offset = "0x4B92940", VA = "0x184B93F40")]
        public unsafe byte* PointerAt(int offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001408 token=0x6001408 RVA=0x4B93F40");
        }

        [Token(Token = "0x6001409")]
        [Address(RVA = "0x4B93F50", Offset = "0x4B92950", VA = "0x184B93F50", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001409 token=0x6001409 RVA=0x4B93F50");
        }
    }

    [Token(Token = "0x20002FB")]
    [BurstCompile(OptimizeFor = OptimizeFor.Performance)]
    private struct StageUploadJob : IJob
    {
        [Token(Token = "0x40013D1")]
        private const int Vector4Bytes = 16;

        [Token(Token = "0x40013D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [ReadOnly]
        [NoAlias]
        public NativeArray<DetailUploadItem> Items;

        [Token(Token = "0x40013D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int ItemCount;

        [Token(Token = "0x40013D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public int PrototypeCount;

        [Token(Token = "0x40013D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<Vector4> TransformRows;

        [Token(Token = "0x40013D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<Vector4> TransformCull;

        [Token(Token = "0x40013D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<DetailChunkDecoding.WorkItem> WorkItems;

        [Token(Token = "0x40013D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<uint> Heights;

        [Token(Token = "0x40013D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<DetailTerrainUploadMeta> TerrainMeta;

        [Token(Token = "0x40013DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [NoAlias]
        public NativeArray<int> PrototypeCounts;

        [Token(Token = "0x40013DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public uint TerrainDensityScale;

        [Token(Token = "0x40013DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [NoAlias]
        public NativeArray<int> Result;

        [Token(Token = "0x600140A")]
        [Address(RVA = "0x4B93FE0", Offset = "0x4B929E0", VA = "0x184B93FE0", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140A token=0x600140A RVA=0x4B93FE0");
        }

        [Token(Token = "0x600140B")]
        [Address(RVA = "0x4B940B0", Offset = "0x4B92AB0", VA = "0x184B940B0")]
        private void StageTransform(in DetailUploadItem item, int itemIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140B token=0x600140B RVA=0x4B940B0");
        }

        [Token(Token = "0x600140C")]
        [Address(RVA = "0x4B94270", Offset = "0x4B92C70", VA = "0x184B94270")]
        private void StageTerrain(in DetailUploadItem item, int itemIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140C token=0x600140C RVA=0x4B94270");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x600140D")]
        [Address(RVA = "0x4B94650", Offset = "0x4B93050", VA = "0x184B94650")]
        private void ClearCounts(int start)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140D token=0x600140D RVA=0x4B94650");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x600140E")]
        [Address(RVA = "0x4B946F0", Offset = "0x4B930F0", VA = "0x184B946F0")]
        private void Fail(int code, int itemIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140E token=0x600140E RVA=0x4B946F0");
        }
    }

    [Token(Token = "0x40013BB")]
    public const int TransformKind = 0;

    [Token(Token = "0x40013BC")]
    public const int TerrainKind = 1;

    [Token(Token = "0x40013BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly List<DetailUploadCell> _cells;

    [Token(Token = "0x40013BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly List<PinnedPayload> _pins;

    [Token(Token = "0x40013BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private NativeArray<DetailUploadItem> _items;

    [Token(Token = "0x40013C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private NativeArray<int> _prototypeCounts;

    [Token(Token = "0x40013C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private NativeArray<int> _result;

    [Token(Token = "0x40013C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private JobHandle _handle;

    [Token(Token = "0x40013C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly uint _terrainDensityScale;

    [Token(Token = "0x40013C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly DetailUploadBuffers _buffers;

    [Token(Token = "0x40013C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly CommandBuffer _cmd;

    [Token(Token = "0x40013C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private DetailUploadBuffers.WriteScope _write;

    [Token(Token = "0x40013C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private DetailUploadLayout _layout;

    [Token(Token = "0x40013C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private int _transformStart;

    [Token(Token = "0x40013C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    private int _prototypeCount;

    [Token(Token = "0x40013CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private bool Busy__BackingField;

    [Token(Token = "0x40013CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
    [CompilerGenerated]
    private int InstanceCount__BackingField;

    [Token(Token = "0x40013CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private int TransformCount__BackingField;

    [Token(Token = "0x40013CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    [CompilerGenerated]
    private int WorkItemCount__BackingField;

    [Token(Token = "0x1700079F")]
    public bool Busy
    {
        [Token(Token = "0x60013E9")]
        [Address(RVA = "0x777450", Offset = "0x775E50", VA = "0x180777450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060013E9 nativeRVA=0x777450.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Busy__BackingField;
        }
        [Token(Token = "0x60013EA")]
        [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060013EA nativeRVA=0x7C3D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Busy__BackingField = value;
        }
    }

    [Token(Token = "0x170007A0")]
    public bool Ready
    {
        [Token(Token = "0x60013EB")]
        [Address(RVA = "0x4B924A0", Offset = "0x4B90EA0", VA = "0x184B924A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013EB token=0x60013EB RVA=0x4B924A0"); }
    }

    [Token(Token = "0x170007A1")]
    public int CellCount
    {
        [Token(Token = "0x60013EC")]
        [Address(RVA = "0x4B924F0", Offset = "0x4B90EF0", VA = "0x184B924F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013EC token=0x60013EC RVA=0x4B924F0"); }
    }

    [Token(Token = "0x170007A2")]
    public int InstanceCount
    {
        [Token(Token = "0x60013ED")]
        [Address(RVA = "0x729B90", Offset = "0x728590", VA = "0x180729B90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060013ED nativeRVA=0x729B90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.InstanceCount__BackingField;
        }
        [Token(Token = "0x60013EE")]
        [Address(RVA = "0x729BA0", Offset = "0x7285A0", VA = "0x180729BA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060013EE nativeRVA=0x729BA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.InstanceCount__BackingField = value;
        }
    }

    [Token(Token = "0x170007A3")]
    public int TransformCount
    {
        [Token(Token = "0x60013EF")]
        [Address(RVA = "0x729BB0", Offset = "0x7285B0", VA = "0x180729BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060013EF nativeRVA=0x729BB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.TransformCount__BackingField;
        }
        [Token(Token = "0x60013F0")]
        [Address(RVA = "0x729BC0", Offset = "0x7285C0", VA = "0x180729BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060013F0 nativeRVA=0x729BC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.TransformCount__BackingField = value;
        }
    }

    [Token(Token = "0x170007A4")]
    public int Error
    {
        [Token(Token = "0x60013F1")]
        [Address(RVA = "0x4B92540", Offset = "0x4B90F40", VA = "0x184B92540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F1 token=0x60013F1 RVA=0x4B92540"); }
    }

    [Token(Token = "0x170007A5")]
    public int ErrorCell
    {
        [Token(Token = "0x60013F2")]
        [Address(RVA = "0x4B92550", Offset = "0x4B90F50", VA = "0x184B92550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F2 token=0x60013F2 RVA=0x4B92550"); }
    }

    [Token(Token = "0x170007A6")]
    public bool HasError
    {
        [Token(Token = "0x60013F3")]
        [Address(RVA = "0x4B92560", Offset = "0x4B90F60", VA = "0x184B92560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F3 token=0x60013F3 RVA=0x4B92560"); }
    }

    [Token(Token = "0x170007A7")]
    private int WorkItemCount
    {
        [Token(Token = "0x60013F4")]
        [Address(RVA = "0x729BD0", Offset = "0x7285D0", VA = "0x180729BD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060013F4 nativeRVA=0x729BD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.WorkItemCount__BackingField;
        }
        [Token(Token = "0x60013F5")]
        [Address(RVA = "0x729BE0", Offset = "0x7285E0", VA = "0x180729BE0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060013F5 nativeRVA=0x729BE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.WorkItemCount__BackingField = value;
        }
    }

    [Token(Token = "0x60013F6")]
    [Address(RVA = "0x4B92570", Offset = "0x4B90F70", VA = "0x184B92570")]
    public DetailUpload(bool doubleBuffered, uint terrainDensityScale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F6 token=0x60013F6 RVA=0x4B92570");
    }

    [Token(Token = "0x60013F7")]
    [Address(RVA = "0x4B92850", Offset = "0x4B91250", VA = "0x184B92850")]
    public void Begin(in DetailUploadLayout layout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F7 token=0x60013F7 RVA=0x4B92850");
    }

    [Token(Token = "0x60013F8")]
    [Address(RVA = "0x4B92930", Offset = "0x4B91330", VA = "0x184B92930")]
    public void AddTransform(
        int cellIndex,
        int start,
        int count,
        int sourceCount,
        int stageStart,
        byte[] bytes,
        int rowsOffset,
        int cullOffset,
        int[] counts,
        int countsOffset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F8 token=0x60013F8 RVA=0x4B92930");
    }

    [Token(Token = "0x60013F9")]
    [Address(RVA = "0x4B92AD0", Offset = "0x4B914D0", VA = "0x184B92AD0")]
    public void AddTerrain(
        int cellIndex,
        int start,
        int count,
        int workItemStart,
        int workItemCount,
        int heightsStart,
        int metaIndex,
        int bakeParamsStart,
        int bakedPrototypeCount,
        byte[] bytes,
        int payloadOffset,
        int payloadLength,
        int texels,
        float originX,
        float originZ,
        float texelSize,
        float minY
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F9 token=0x60013F9 RVA=0x4B92AD0");
    }

    [Token(Token = "0x60013FA")]
    [Address(RVA = "0x4B92C10", Offset = "0x4B91610", VA = "0x184B92C10")]
    private unsafe byte* PinPayload(byte[] bytes, int offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FA token=0x60013FA RVA=0x4B92C10");
    }

    [Token(Token = "0x60013FB")]
    [Address(RVA = "0x4B92E20", Offset = "0x4B91820", VA = "0x184B92E20")]
    private int AddCell(int cellIndex, int start, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FB token=0x60013FB RVA=0x4B92E20");
    }

    [Token(Token = "0x60013FC")]
    [Address(RVA = "0x4B92F30", Offset = "0x4B91930", VA = "0x184B92F30")]
    public DetailUploadCell Cell(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FC token=0x60013FC RVA=0x4B92F30");
    }

    [Token(Token = "0x60013FD")]
    [Address(RVA = "0x4B92FD0", Offset = "0x4B919D0", VA = "0x184B92FD0")]
    private void CopyCountsFrom(int uploadIndex, int[] source, int sourceOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FD token=0x60013FD RVA=0x4B92FD0");
    }

    [Token(Token = "0x60013FE")]
    [Address(RVA = "0x4B93040", Offset = "0x4B91A40", VA = "0x184B93040")]
    public void CopyCountsTo(int uploadIndex, int[] target, int targetOffset, int prototypeCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FE token=0x60013FE RVA=0x4B93040");
    }

    [Token(Token = "0x60013FF")]
    [Address(RVA = "0x4B930C0", Offset = "0x4B91AC0", VA = "0x184B930C0")]
    public void Schedule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FF token=0x60013FF RVA=0x4B930C0");
    }

    [Token(Token = "0x6001400")]
    [Address(RVA = "0x4B934E0", Offset = "0x4B91EE0", VA = "0x184B934E0")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001400 token=0x6001400 RVA=0x4B934E0");
    }

    [Token(Token = "0x6001401")]
    [Address(RVA = "0x4B935A0", Offset = "0x4B91FA0", VA = "0x184B935A0")]
    public void Finish()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001401 token=0x6001401 RVA=0x4B935A0");
    }

    [Token(Token = "0x6001402")]
    [Address(RVA = "0x4B935B0", Offset = "0x4B91FB0", VA = "0x184B935B0")]
    private void ReleasePins()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001402 token=0x6001402 RVA=0x4B935B0");
    }

    [Token(Token = "0x6001403")]
    [Address(RVA = "0x4B93730", Offset = "0x4B92130", VA = "0x184B93730", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001403 token=0x6001403 RVA=0x4B93730");
    }

    [Token(Token = "0x6001404")]
    [Address(RVA = "0x4B938E0", Offset = "0x4B922E0", VA = "0x184B938E0")]
    private void ClearLists()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001404 token=0x6001404 RVA=0x4B938E0");
    }

    [Token(Token = "0x6001405")]
    [Address(RVA = "0x4B93960", Offset = "0x4B92360", VA = "0x184B93960")]
    private void EnsureNative(int cellCapacity, int prototypeCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001405 token=0x6001405 RVA=0x4B93960");
    }

    [Token(Token = "0x6001406")]
    [Address(RVA = "0x4B93B50", Offset = "0x4B92550", VA = "0x184B93B50")]
    public void Apply(
        DetailsResources resources,
        ComputeShader compute,
        int kernel,
        Texture noise,
        GraphicsBuffer bakeParams,
        in DetailTerrainUnpack.Sink sink
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001406 token=0x6001406 RVA=0x4B93B50");
    }
}
