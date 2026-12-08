// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001DF")]
public sealed class HiZCullingRequest : IDisposable
{
    [Token(Token = "0x4000E3A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly GraphicsBuffer.IndirectDrawIndexedArgs[] s_uploadScratch;

    [Token(Token = "0x4000E3B")]
    [FieldOffset(Offset = "0x10")]
    private readonly HiZGpuCullingRenderer _renderer;

    [Token(Token = "0x4000E3C")]
    [FieldOffset(Offset = "0x18")]
    private int _instanceCount;

    [Token(Token = "0x4000E3D")]
    [FieldOffset(Offset = "0x1C")]
    private bool _disposed;

    [Token(Token = "0x4000E3E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly HiZCullingRequestDesc Desc__BackingField;

    [Token(Token = "0x4000E3F")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private ConstantBuffer<HiZGpuCullingPerDispatchCB> ConstantBuffer__BackingField;

    [Token(Token = "0x4000E40")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly int Capacity__BackingField;

    [Token(Token = "0x4000E41")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private GraphicsBuffer VisibleIndices__BackingField;

    [Token(Token = "0x4000E42")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private GraphicsBuffer IndirectArgs__BackingField;

    [Token(Token = "0x170005A7")]
    internal HiZCullingRequestDesc Desc
    {
        [Token(Token = "0x6000D74")]
        [Address(RVA = "0x2482D70", Offset = "0x2481770", VA = "0x182482D70")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D74 token=0x6000D74 RVA=0x2482D70"); }
    }

    [Token(Token = "0x170005A8")]
    internal ConstantBuffer<HiZGpuCullingPerDispatchCB> ConstantBuffer
    {
        [Token(Token = "0x6000D75")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D75 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ConstantBuffer__BackingField;
        }
        [Token(Token = "0x6000D76")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D76 token=0x6000D76 RVA=0x7227D0"); }
    }

    [Token(Token = "0x170005A9")]
    public bool IsValid
    {
        [Token(Token = "0x6000D77")]
        [Address(RVA = "0x4B2EAC0", Offset = "0x4B2D4C0", VA = "0x184B2EAC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D77 token=0x6000D77 RVA=0x4B2EAC0"); }
    }

    [Token(Token = "0x170005AA")]
    public int Capacity
    {
        [Token(Token = "0x6000D78")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D78 nativeRVA=0x739D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Capacity__BackingField;
        }
    }

    [Token(Token = "0x170005AB")]
    public int InstanceCount
    {
        [Token(Token = "0x6000D79")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06000D79 nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._instanceCount;
        }
        [Token(Token = "0x6000D7A")]
        [Address(RVA = "0x4B2EAF0", Offset = "0x4B2D4F0", VA = "0x184B2EAF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D7A token=0x6000D7A RVA=0x4B2EAF0"); }
    }

    [Token(Token = "0x170005AC")]
    public GraphicsBuffer VisibleIndices
    {
        [Token(Token = "0x6000D7B")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D7B nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.VisibleIndices__BackingField;
        }
        [Token(Token = "0x6000D7C")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D7C token=0x6000D7C RVA=0x7228A0"); }
    }

    [Token(Token = "0x170005AD")]
    public GraphicsBuffer IndirectArgs
    {
        [Token(Token = "0x6000D7D")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D7D nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IndirectArgs__BackingField;
        }
        [Token(Token = "0x6000D7E")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D7E token=0x6000D7E RVA=0x722910"); }
    }

    [Token(Token = "0x6000D73")]
    [Address(RVA = "0x4B2E5E0", Offset = "0x4B2CFE0", VA = "0x184B2E5E0")]
    internal HiZCullingRequest(HiZGpuCullingRenderer renderer, in HiZCullingRequestDesc desc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D73 token=0x6000D73 RVA=0x4B2E5E0");
    }

    [Token(Token = "0x6000D7F")]
    [Address(RVA = "0x4B2EC30", Offset = "0x4B2D630", VA = "0x184B2EC30", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D7F token=0x6000D7F RVA=0x4B2EC30");
    }

    [Token(Token = "0x6000D80")]
    [Address(RVA = "0x4B2EE70", Offset = "0x4B2D870", VA = "0x184B2EE70")]
    private static void Release(GraphicsBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D80 token=0x6000D80 RVA=0x4B2EE70");
    }

    [Token(Token = "0x6000D81")]
    [Address(RVA = "0x4B2EEA0", Offset = "0x4B2D8A0", VA = "0x184B2EEA0")]
    private void UploadIndirectArgs(GraphicsBuffer.IndirectDrawIndexedArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D81 token=0x6000D81 RVA=0x4B2EEA0");
    }

    [Token(Token = "0x6000D82")]
    [Address(RVA = "0x4B2EF60", Offset = "0x4B2D960", VA = "0x184B2EF60")]
    static HiZCullingRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D82 token=0x6000D82 RVA=0x4B2EF60");
    }
}
