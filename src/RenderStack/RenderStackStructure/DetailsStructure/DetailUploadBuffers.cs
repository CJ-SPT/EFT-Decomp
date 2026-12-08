// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002FC")]
internal sealed class DetailUploadBuffers : IDisposable
{
    [Token(Token = "0x20002FD")]
    internal readonly struct WriteScope : IDisposable
    {
        [Token(Token = "0x40013E6")]
        [FieldOffset(Offset = "0x0")]
        private readonly DetailUploadBuffers _owner;

        [Token(Token = "0x40013E7")]
        [FieldOffset(Offset = "0x8")]
        public readonly Writes Writes;

        [Token(Token = "0x6001419")]
        [Address(RVA = "0x4B953D0", Offset = "0x4B93DD0", VA = "0x184B953D0")]
        public WriteScope(DetailUploadBuffers owner, in DetailUploadLayout layout)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001419 token=0x6001419 RVA=0x4B953D0");
        }

        [Token(Token = "0x600141A")]
        [Address(RVA = "0x4B955C0", Offset = "0x4B93FC0", VA = "0x184B955C0", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141A token=0x600141A RVA=0x4B955C0");
        }
    }

    [Token(Token = "0x20002FE")]
    internal readonly struct Writes
    {
        [Token(Token = "0x40013E8")]
        [FieldOffset(Offset = "0x0")]
        public readonly NativeArray<Vector4> TransformRows;

        [Token(Token = "0x40013E9")]
        [FieldOffset(Offset = "0x10")]
        public readonly NativeArray<Vector4> TransformCull;

        [Token(Token = "0x40013EA")]
        [FieldOffset(Offset = "0x20")]
        public readonly NativeArray<DetailChunkDecoding.WorkItem> WorkItems;

        [Token(Token = "0x40013EB")]
        [FieldOffset(Offset = "0x30")]
        public readonly NativeArray<uint> Heights;

        [Token(Token = "0x40013EC")]
        [FieldOffset(Offset = "0x40")]
        public readonly NativeArray<DetailTerrainUploadMeta> TerrainMeta;

        [Token(Token = "0x600141B")]
        [Address(RVA = "0x4B955F0", Offset = "0x4B93FF0", VA = "0x184B955F0")]
        public Writes(
            NativeArray<Vector4> transformRows,
            NativeArray<Vector4> transformCull,
            NativeArray<DetailChunkDecoding.WorkItem> workItems,
            NativeArray<uint> heights,
            NativeArray<DetailTerrainUploadMeta> terrainMeta
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141B token=0x600141B RVA=0x4B955F0");
        }
    }

    [Token(Token = "0x20002FF")]
    private sealed class Slot : IDisposable
    {
        [Token(Token = "0x40013ED")]
        [FieldOffset(Offset = "0x10")]
        private GraphicsBuffer _transformRows;

        [Token(Token = "0x40013EE")]
        [FieldOffset(Offset = "0x18")]
        private GraphicsBuffer _transformCull;

        [Token(Token = "0x40013EF")]
        [FieldOffset(Offset = "0x20")]
        private GraphicsBuffer _workItems;

        [Token(Token = "0x40013F0")]
        [FieldOffset(Offset = "0x28")]
        private GraphicsBuffer _heights;

        [Token(Token = "0x40013F1")]
        [FieldOffset(Offset = "0x30")]
        private GraphicsBuffer _terrainMeta;

        [Token(Token = "0x40013F2")]
        [FieldOffset(Offset = "0x38")]
        private int _transformInstances;

        [Token(Token = "0x40013F3")]
        [FieldOffset(Offset = "0x3C")]
        private int _workItemCount;

        [Token(Token = "0x40013F4")]
        [FieldOffset(Offset = "0x40")]
        private int _heightCount;

        [Token(Token = "0x40013F5")]
        [FieldOffset(Offset = "0x44")]
        private int _terrainMetaCount;

        [Token(Token = "0x40013F6")]
        [FieldOffset(Offset = "0x48")]
        private bool _locked;

        [Token(Token = "0x600141C")]
        [Address(RVA = "0x4B95620", Offset = "0x4B94020", VA = "0x184B95620")]
        public void Ensure(in DetailUploadLayout layout)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141C token=0x600141C RVA=0x4B95620");
        }

        [Token(Token = "0x600141D")]
        [Address(RVA = "0x4B957A0", Offset = "0x4B941A0", VA = "0x184B957A0")]
        public Writes Write(in DetailUploadLayout layout, in Writes empty)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141D token=0x600141D RVA=0x4B957A0");
        }

        [Token(Token = "0x600141E")]
        [Address(RVA = "0x4B959C0", Offset = "0x4B943C0", VA = "0x184B959C0")]
        public void EndWrite()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141E token=0x600141E RVA=0x4B959C0");
        }

        [Token(Token = "0x600141F")]
        [Address(RVA = "0x4B95C40", Offset = "0x4B94640", VA = "0x184B95C40")]
        public void CopyTransforms(DetailsResources resources, int residentStart, int transformCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141F token=0x600141F RVA=0x4B95C40");
        }

        [Token(Token = "0x6001420")]
        [Address(RVA = "0x4B95CF0", Offset = "0x4B946F0", VA = "0x184B95CF0")]
        public void BindTerrain(
            CommandBuffer cmd,
            ComputeShader compute,
            int kernel,
            Texture noise,
            GraphicsBuffer transforms,
            GraphicsBuffer cullData
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001420 token=0x6001420 RVA=0x4B95CF0");
        }

        [Token(Token = "0x6001421")]
        [Address(RVA = "0x4B95D60", Offset = "0x4B94760", VA = "0x184B95D60", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001421 token=0x6001421 RVA=0x4B95D60");
        }

        [Token(Token = "0x6001422")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Slot()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001422 token=0x6001422 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40013DD")]
    [FieldOffset(Offset = "0x10")]
    private readonly Slot[] _slots;

    [Token(Token = "0x40013DE")]
    [FieldOffset(Offset = "0x18")]
    private NativeArray<Vector4> _emptyTransformRows;

    [Token(Token = "0x40013DF")]
    [FieldOffset(Offset = "0x28")]
    private NativeArray<Vector4> _emptyTransformCull;

    [Token(Token = "0x40013E0")]
    [FieldOffset(Offset = "0x38")]
    private NativeArray<DetailChunkDecoding.WorkItem> _emptyWorkItems;

    [Token(Token = "0x40013E1")]
    [FieldOffset(Offset = "0x48")]
    private NativeArray<uint> _emptyHeights;

    [Token(Token = "0x40013E2")]
    [FieldOffset(Offset = "0x58")]
    private NativeArray<DetailTerrainUploadMeta> _emptyTerrainMeta;

    [Token(Token = "0x40013E3")]
    [FieldOffset(Offset = "0x68")]
    private int _nextSlot;

    [Token(Token = "0x40013E4")]
    [FieldOffset(Offset = "0x70")]
    private Slot _active;

    [Token(Token = "0x40013E5")]
    [FieldOffset(Offset = "0x78")]
    private bool _writing;

    [Token(Token = "0x600140F")]
    [Address(RVA = "0x4B94700", Offset = "0x4B93100", VA = "0x184B94700")]
    public DetailUploadBuffers(bool doubleBuffered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140F token=0x600140F RVA=0x4B94700");
    }

    [Token(Token = "0x6001410")]
    [Address(RVA = "0x4B94C80", Offset = "0x4B93680", VA = "0x184B94C80")]
    public WriteScope BeginWrite(in DetailUploadLayout layout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001410 token=0x6001410 RVA=0x4B94C80");
    }

    [Token(Token = "0x6001411")]
    [Address(RVA = "0x4B94CC0", Offset = "0x4B936C0", VA = "0x184B94CC0")]
    private Writes Write(in DetailUploadLayout layout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001411 token=0x6001411 RVA=0x4B94CC0");
    }

    [Token(Token = "0x6001412")]
    [Address(RVA = "0x4B94E40", Offset = "0x4B93840", VA = "0x184B94E40")]
    private Writes EmptyWrites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001412 token=0x6001412 RVA=0x4B94E40");
    }

    [Token(Token = "0x6001413")]
    [Address(RVA = "0x4B94E70", Offset = "0x4B93870", VA = "0x184B94E70")]
    private void EndWrite()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001413 token=0x6001413 RVA=0x4B94E70");
    }

    [Token(Token = "0x6001414")]
    [Address(RVA = "0x4B94EA0", Offset = "0x4B938A0", VA = "0x184B94EA0")]
    public void CopyTransforms(DetailsResources resources, int residentStart, int transformCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001414 token=0x6001414 RVA=0x4B94EA0");
    }

    [Token(Token = "0x6001415")]
    [Address(RVA = "0x4B94F50", Offset = "0x4B93950", VA = "0x184B94F50")]
    public void BindTerrain(
        CommandBuffer cmd,
        ComputeShader compute,
        int kernel,
        Texture noise,
        GraphicsBuffer transforms,
        GraphicsBuffer cullData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001415 token=0x6001415 RVA=0x4B94F50");
    }

    [Token(Token = "0x6001416")]
    [Address(RVA = "0x4B94FE0", Offset = "0x4B939E0", VA = "0x184B94FE0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001416 token=0x6001416 RVA=0x4B94FE0");
    }

    [Token(Token = "0x6001417")]
    [Address(RVA = "0x4B95280", Offset = "0x4B93C80", VA = "0x184B95280")]
    private static void EnsureBuffer(ref GraphicsBuffer buffer, int capacity, int stride)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001417 token=0x6001417 RVA=0x4B95280");
    }

    [Token(Token = "0x6001418")]
    [Address(RVA = "0x4B76260", Offset = "0x4B74C60", VA = "0x184B76260")]
    private static void Release(ref GraphicsBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001418 token=0x6001418 RVA=0x4B76260");
    }
}
