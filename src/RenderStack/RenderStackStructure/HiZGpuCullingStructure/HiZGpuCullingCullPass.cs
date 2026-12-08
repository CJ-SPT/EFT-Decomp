// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001E6")]
internal sealed class HiZGpuCullingCullPass : IDisposable
{
    [Token(Token = "0x4000E5E")]
    private const int ThreadsPerGroup = 64;

    [Token(Token = "0x4000E5F")]
    [FieldOffset(Offset = "0x10")]
    private readonly CommandBuffer _cmd;

    [Token(Token = "0x4000E60")]
    [FieldOffset(Offset = "0x18")]
    private bool _dirty;

    [Token(Token = "0x170005B7")]
    public CommandBuffer CmdBuffer
    {
        [Token(Token = "0x6000DA4")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000DA4 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cmd;
        }
    }

    [Token(Token = "0x170005B8")]
    public bool IsDirty
    {
        [Token(Token = "0x6000DA5")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get
        {
            // Reimplemented token=0x06000DA5 nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dirty;
        }
    }

    [Token(Token = "0x6000DA6")]
    [Address(RVA = "0x1ABAC60", Offset = "0x1AB9660", VA = "0x181ABAC60")]
    public void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DA6 token=0x6000DA6 RVA=0x1ABAC60");
    }

    [Token(Token = "0x6000DA7")]
    [Address(RVA = "0x4B30DD0", Offset = "0x4B2F7D0", VA = "0x184B30DD0")]
    public void ClearRecord()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DA7 token=0x6000DA7 RVA=0x4B30DD0");
    }

    [Token(Token = "0x6000DA8")]
    [Address(RVA = "0x4B30E50", Offset = "0x4B2F850", VA = "0x184B30E50")]
    public void Record(
        ComputeShader compute,
        in HiZGpuCulling.CullingKernels kernels,
        HiZGpuCullingPyramid pyramid,
        HiZGpuCullingPyramidData pyramidData,
        IReadOnlyList<HiZCullingRequest> requests,
        IReadOnlyList<IHiZCullRequest> customRequests
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DA8 token=0x6000DA8 RVA=0x4B30E50");
    }

    [Token(Token = "0x6000DA9")]
    [Address(RVA = "0x4B301F0", Offset = "0x4B2EBF0", VA = "0x184B301F0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DA9 token=0x6000DA9 RVA=0x4B301F0");
    }

    [Token(Token = "0x6000DAA")]
    [Address(RVA = "0x4B31630", Offset = "0x4B30030", VA = "0x184B31630")]
    private void RecordRequest(ComputeShader compute, in HiZGpuCulling.CullingKernels kernels, HiZCullingRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DAA token=0x6000DAA RVA=0x4B31630");
    }

    [Token(Token = "0x6000DAB")]
    [Address(RVA = "0x4B31950", Offset = "0x4B30350", VA = "0x184B31950")]
    public HiZGpuCullingCullPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DAB token=0x6000DAB RVA=0x4B31950");
    }
}
