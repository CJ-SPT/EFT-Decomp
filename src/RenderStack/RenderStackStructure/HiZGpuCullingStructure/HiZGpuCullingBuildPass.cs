// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001E3")]
internal sealed class HiZGpuCullingBuildPass : IDisposable
{
    [Token(Token = "0x4000E4F")]
    private const int LowerLastMip = 6;

    [Token(Token = "0x4000E50")]
    private const int UpperLastMip = 12;

    [Token(Token = "0x4000E51")]
    [FieldOffset(Offset = "0x10")]
    private readonly CommandBuffer _cmd;

    [Token(Token = "0x4000E52")]
    [FieldOffset(Offset = "0x18")]
    private bool _dirty;

    [Token(Token = "0x4000E53")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int RecordedDispatchCount__BackingField;

    [Token(Token = "0x170005B4")]
    public CommandBuffer CmdBuffer
    {
        [Token(Token = "0x6000D96")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000D96 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cmd;
        }
    }

    [Token(Token = "0x170005B5")]
    public bool IsDirty
    {
        [Token(Token = "0x6000D97")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get
        {
            // Reimplemented token=0x06000D97 nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dirty;
        }
    }

    [Token(Token = "0x170005B6")]
    public int RecordedDispatchCount
    {
        [Token(Token = "0x6000D98")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D98 nativeRVA=0x7DDD20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.RecordedDispatchCount__BackingField;
        }
        [Token(Token = "0x6000D99")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000D99 nativeRVA=0x7DDD30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.RecordedDispatchCount__BackingField = value;
        }
    }

    [Token(Token = "0x6000D9A")]
    [Address(RVA = "0x1ABAC60", Offset = "0x1AB9660", VA = "0x181ABAC60")]
    public void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D9A token=0x6000D9A RVA=0x1ABAC60");
    }

    [Token(Token = "0x6000D9B")]
    [Address(RVA = "0x4B2FDE0", Offset = "0x4B2E7E0", VA = "0x184B2FDE0")]
    public void ClearRecord()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D9B token=0x6000D9B RVA=0x4B2FDE0");
    }

    [Token(Token = "0x6000D9C")]
    [Address(RVA = "0x4B2FE70", Offset = "0x4B2E870", VA = "0x184B2FE70")]
    public void Record(
        ComputeShader compute,
        in HiZGpuCulling.PyramidKernels kernels,
        HiZGpuCullingPyramid pyramid,
        RenderTargetIdentifier depthTarget,
        RenderTextureSubElement depthElement
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D9C token=0x6000D9C RVA=0x4B2FE70");
    }

    [Token(Token = "0x6000D9D")]
    [Address(RVA = "0x4B301F0", Offset = "0x4B2EBF0", VA = "0x184B301F0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D9D token=0x6000D9D RVA=0x4B301F0");
    }

    [Token(Token = "0x6000D9E")]
    [Address(RVA = "0x4B30210", Offset = "0x4B2EC10", VA = "0x184B30210")]
    private void RecordLower(
        ComputeShader compute,
        int kernel,
        RenderTexture texture,
        Vector2Int allocated,
        RenderTargetIdentifier depthTarget,
        RenderTextureSubElement depthElement
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D9E token=0x6000D9E RVA=0x4B30210");
    }

    [Token(Token = "0x6000D9F")]
    [Address(RVA = "0x4B306E0", Offset = "0x4B2F0E0", VA = "0x184B306E0")]
    private void RecordMipBatch(ComputeShader compute, int kernel, RenderTexture texture, int sourceMip, int lastMip, string sampleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D9F token=0x6000D9F RVA=0x4B306E0");
    }

    [Token(Token = "0x6000DA0")]
    [Address(RVA = "0x4B30A80", Offset = "0x4B2F480", VA = "0x184B30A80")]
    public HiZGpuCullingBuildPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DA0 token=0x6000DA0 RVA=0x4B30A80");
    }
}
