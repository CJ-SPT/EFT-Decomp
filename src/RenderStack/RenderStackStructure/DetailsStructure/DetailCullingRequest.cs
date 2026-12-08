// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.HiZGpuCullingStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002E3")]
internal sealed class DetailCullingRequest : IHiZCullRequest, IDisposable
{
    [Token(Token = "0x4001304")]
    private const int ThreadsPerGroup = 64;

    [Token(Token = "0x4001305")]
    private const int MaxThreadGroups = 65535;

    [Token(Token = "0x4001306")]
    private const int MaxInstancesPerDispatch = 4194240;

    [Token(Token = "0x4001307")]
    [FieldOffset(Offset = "0x10")]
    private readonly IHiZCullRequestHost _host;

    [Token(Token = "0x4001308")]
    [FieldOffset(Offset = "0x18")]
    private readonly ComputeShader _compute;

    [Token(Token = "0x4001309")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _kernel;

    [Token(Token = "0x400130A")]
    [FieldOffset(Offset = "0x28")]
    private readonly GraphicsBuffer _cullData;

    [Token(Token = "0x400130B")]
    [FieldOffset(Offset = "0x30")]
    private readonly GraphicsBuffer _transforms;

    [Token(Token = "0x400130C")]
    [FieldOffset(Offset = "0x38")]
    private readonly GraphicsBuffer _prototypes;

    [Token(Token = "0x400130D")]
    [FieldOffset(Offset = "0x40")]
    private readonly GraphicsBuffer _routing;

    [Token(Token = "0x400130E")]
    [FieldOffset(Offset = "0x48")]
    private readonly GraphicsBuffer _ranges;

    [Token(Token = "0x400130F")]
    [FieldOffset(Offset = "0x50")]
    private readonly GraphicsBuffer _args;

    [Token(Token = "0x4001310")]
    [FieldOffset(Offset = "0x58")]
    private readonly GraphicsBuffer _visible;

    [Token(Token = "0x4001311")]
    [FieldOffset(Offset = "0x60")]
    private readonly uint[] _argsTemplate;

    [Token(Token = "0x4001312")]
    [FieldOffset(Offset = "0x68")]
    private HiZCullingSettings _cullingSettings;

    [Token(Token = "0x4001313")]
    [FieldOffset(Offset = "0x78")]
    private readonly ConstantBuffer<HiZGpuCullingPerDispatchCB> _dispatchCb;

    [Token(Token = "0x4001314")]
    [FieldOffset(Offset = "0x80")]
    private readonly ConstantBuffer<DetailCullingCB> _detailCb;

    [Token(Token = "0x4001315")]
    [FieldOffset(Offset = "0x88")]
    private int _instanceCount;

    [Token(Token = "0x4001316")]
    [FieldOffset(Offset = "0x8C")]
    private bool _disposed;

    [Token(Token = "0x17000790")]
    public float OcclusionBias
    {
        [Token(Token = "0x6001364")]
        [Address(RVA = "0x4B823A0", Offset = "0x4B80DA0", VA = "0x184B823A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001364 token=0x6001364 RVA=0x4B823A0"); }
    }

    [Token(Token = "0x17000791")]
    public int InstanceCount
    {
        [Token(Token = "0x6001365")]
        [Address(RVA = "0xD02510", Offset = "0xD00F10", VA = "0x180D02510")]
        get
        {
            // Reimplemented token=0x06001365 nativeRVA=0xD02510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._instanceCount;
        }
        [Token(Token = "0x6001366")]
        [Address(RVA = "0x4B82670", Offset = "0x4B81070", VA = "0x184B82670")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001366 token=0x6001366 RVA=0x4B82670"); }
    }

    [Token(Token = "0x6001363")]
    [Address(RVA = "0x4B81230", Offset = "0x4B7FC30", VA = "0x184B81230")]
    public DetailCullingRequest(
        IHiZCullRequestHost host,
        ComputeShader compute,
        in DetailCullingInput input,
        GraphicsBuffer args,
        GraphicsBuffer visible,
        int instanceCount,
        float maxDistance,
        float occlusionBias,
        float shadowDistance,
        bool writeShadow
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001363 token=0x6001363 RVA=0x4B81230");
    }

    [Token(Token = "0x6001367")]
    [Address(RVA = "0x4B82910", Offset = "0x4B81310", VA = "0x184B82910")]
    public void Record(CommandBuffer cmd, in HiZCullContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001367 token=0x6001367 RVA=0x4B82910");
    }

    [Token(Token = "0x6001368")]
    [Address(RVA = "0x4B82F00", Offset = "0x4B81900", VA = "0x184B82F00", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001368 token=0x6001368 RVA=0x4B82F00");
    }

    [Token(Token = "0x6001369")]
    [Address(RVA = "0x4B83030", Offset = "0x4B81A30", VA = "0x184B83030")]
    private static GraphicsBuffer Check(GraphicsBuffer buffer, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001369 token=0x6001369 RVA=0x4B83030");
    }

    [Token(Token = "0x600136A")]
    [Address(RVA = "0x4B830F0", Offset = "0x4B81AF0", VA = "0x184B830F0", Slot = "4")]
    private void RenderStackStructure_002EHiZGpuCullingStructure_002EIHiZCullRequest_002ERecord(
        CommandBuffer cmd,
        in HiZCullContext context
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600136A token=0x600136A RVA=0x4B830F0");
    }
}
