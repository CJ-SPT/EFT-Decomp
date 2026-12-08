// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000EF")]
public sealed class WboitBuffer : IDisposable
{
    [Token(Token = "0x400071A")]
    private const int MIN_CAPACITY = 64;

    [Token(Token = "0x400071B")]
    [FieldOffset(Offset = "0x10")]
    private readonly uint[] _drawArgs;

    [Token(Token = "0x400071C")]
    [FieldOffset(Offset = "0x18")]
    private ComputeBuffer _allInstances;

    [Token(Token = "0x400071D")]
    [FieldOffset(Offset = "0x20")]
    private ComputeBuffer _visibleInstances;

    [Token(Token = "0x400071E")]
    [FieldOffset(Offset = "0x28")]
    private ComputeBuffer _argsBuffer;

    [Token(Token = "0x400071F")]
    [FieldOffset(Offset = "0x30")]
    private ComputeBuffer _prepassArgsBuffer;

    [Token(Token = "0x4000720")]
    [FieldOffset(Offset = "0x38")]
    private bool _isDisposed;

    [Token(Token = "0x4000721")]
    [FieldOffset(Offset = "0x3C")]
    private int _capacity;

    [Token(Token = "0x170002AE")]
    public ComputeBuffer AllInstances
    {
        [Token(Token = "0x6000647")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000647 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._allInstances;
        }
    }

    [Token(Token = "0x170002AF")]
    public ComputeBuffer VisibleInstances
    {
        [Token(Token = "0x6000648")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000648 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._visibleInstances;
        }
    }

    [Token(Token = "0x170002B0")]
    public ComputeBuffer ArgsBuffer
    {
        [Token(Token = "0x6000649")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000649 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._argsBuffer;
        }
    }

    [Token(Token = "0x170002B1")]
    public ComputeBuffer PrepassArgsBuffer
    {
        [Token(Token = "0x600064A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600064A nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._prepassArgsBuffer;
        }
    }

    [Token(Token = "0x170002B2")]
    public bool IsReady
    {
        [Token(Token = "0x600064B")]
        [Address(RVA = "0xBED570", Offset = "0xBEBF70", VA = "0x180BED570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064B token=0x600064B RVA=0xBED570"); }
    }

    [Token(Token = "0x600064C")]
    [Address(RVA = "0x4AB7180", Offset = "0x4AB5B80", VA = "0x184AB7180")]
    public WboitBuffer(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064C token=0x600064C RVA=0x4AB7180");
    }

    [Token(Token = "0x600064D")]
    [Address(RVA = "0x4AB73A0", Offset = "0x4AB5DA0", VA = "0x184AB73A0")]
    public bool EnsureCapacity(int requiredCapacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064D token=0x600064D RVA=0x4AB73A0");
    }

    [Token(Token = "0x600064E")]
    [Address(RVA = "0x4AB7410", Offset = "0x4AB5E10", VA = "0x184AB7410")]
    public void Upload(List<GpuParticle> particles, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064E token=0x600064E RVA=0x4AB7410");
    }

    [Token(Token = "0x600064F")]
    [Address(RVA = "0x4AB7440", Offset = "0x4AB5E40", VA = "0x184AB7440")]
    public void UploadRange(List<GpuParticle> particles, int sourceIndex, int targetIndex, int count, int totalCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064F token=0x600064F RVA=0x4AB7440");
    }

    [Token(Token = "0x6000650")]
    [Address(RVA = "0x4AB75A0", Offset = "0x4AB5FA0", VA = "0x184AB75A0")]
    public void SetParticleCount(int particleCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000650 token=0x6000650 RVA=0x4AB75A0");
    }

    [Token(Token = "0x6000651")]
    [Address(RVA = "0x4AB7760", Offset = "0x4AB6160", VA = "0x184AB7760")]
    public void ResetVisibleInstances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000651 token=0x6000651 RVA=0x4AB7760");
    }

    [Token(Token = "0x6000652")]
    [Address(RVA = "0x4AB7890", Offset = "0x4AB6290", VA = "0x184AB7890", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000652 token=0x6000652 RVA=0x4AB7890");
    }

    [Token(Token = "0x6000653")]
    [Address(RVA = "0x4AB78E0", Offset = "0x4AB62E0", VA = "0x184AB78E0")]
    private void AllocateInstanceBuffers(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000653 token=0x6000653 RVA=0x4AB78E0");
    }

    [Token(Token = "0x6000654")]
    [Address(RVA = "0x4AB7A90", Offset = "0x4AB6490", VA = "0x184AB7A90")]
    private void SetDrawArgs(ComputeBuffer buffer, int instanceCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000654 token=0x6000654 RVA=0x4AB7A90");
    }

    [Token(Token = "0x6000655")]
    [Address(RVA = "0x1DD5480", Offset = "0x1DD3E80", VA = "0x181DD5480")]
    private static void Release(ref ComputeBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000655 token=0x6000655 RVA=0x1DD5480");
    }
}
