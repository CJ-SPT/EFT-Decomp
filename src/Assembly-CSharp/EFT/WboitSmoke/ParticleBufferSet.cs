// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002222")]
internal sealed class ParticleBufferSet : IDisposable
{
    [Token(Token = "0x400C43F")]
    [FieldOffset(Offset = "0x10")]
    private readonly IndirectDrawArgs _drawArgs;

    [Token(Token = "0x400C440")]
    [FieldOffset(Offset = "0x18")]
    private ComputeBuffer _allInstances;

    [Token(Token = "0x400C441")]
    [FieldOffset(Offset = "0x20")]
    private ComputeBuffer _visibleInstances;

    [Token(Token = "0x400C442")]
    [FieldOffset(Offset = "0x28")]
    private ComputeBuffer _argsBuffer;

    [Token(Token = "0x400C443")]
    [FieldOffset(Offset = "0x30")]
    private ComputeBuffer _prepassArgsBuffer;

    [Token(Token = "0x400C444")]
    [FieldOffset(Offset = "0x38")]
    private bool _isDisposed;

    [Token(Token = "0x17001F6E")]
    public ComputeBuffer AllInstances
    {
        [Token(Token = "0x600DBBB")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600DBBB nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._allInstances;
        }
    }

    [Token(Token = "0x17001F6F")]
    public ComputeBuffer VisibleInstances
    {
        [Token(Token = "0x600DBBC")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600DBBC nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._visibleInstances;
        }
    }

    [Token(Token = "0x17001F70")]
    public ComputeBuffer ArgsBuffer
    {
        [Token(Token = "0x600DBBD")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600DBBD nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._argsBuffer;
        }
    }

    [Token(Token = "0x17001F71")]
    public ComputeBuffer PrepassArgsBuffer
    {
        [Token(Token = "0x600DBBE")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600DBBE nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._prepassArgsBuffer;
        }
    }

    [Token(Token = "0x17001F72")]
    public bool IsReady
    {
        [Token(Token = "0x600DBBF")]
        [Address(RVA = "0xBED570", Offset = "0xBEBF70", VA = "0x180BED570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBBF token=0x600DBBF RVA=0xBED570"); }
    }

    [Token(Token = "0x600DBC0")]
    [Address(RVA = "0xBED5A0", Offset = "0xBEBFA0", VA = "0x180BED5A0")]
    public ParticleBufferSet(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC0 token=0x600DBC0 RVA=0xBED5A0");
    }

    [Token(Token = "0x600DBC1")]
    [Address(RVA = "0xBED6E0", Offset = "0xBEC0E0", VA = "0x180BED6E0")]
    public void UploadRange(List<GpuParticle> particles, int startIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC1 token=0x600DBC1 RVA=0xBED6E0");
    }

    [Token(Token = "0x600DBC2")]
    [Address(RVA = "0xBED790", Offset = "0xBEC190", VA = "0x180BED790")]
    public void SetParticleCount(int particleCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC2 token=0x600DBC2 RVA=0xBED790");
    }

    [Token(Token = "0x600DBC3")]
    [Address(RVA = "0xBED960", Offset = "0xBEC360", VA = "0x180BED960")]
    public void ResetVisibleInstances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC3 token=0x600DBC3 RVA=0xBED960");
    }

    [Token(Token = "0x600DBC4")]
    [Address(RVA = "0xBEDA90", Offset = "0xBEC490", VA = "0x180BEDA90", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC4 token=0x600DBC4 RVA=0xBEDA90");
    }

    [Token(Token = "0x600DBC5")]
    [Address(RVA = "0xBEDAF0", Offset = "0xBEC4F0", VA = "0x180BEDAF0")]
    private void Create(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC5 token=0x600DBC5 RVA=0xBEDAF0");
    }

    [Token(Token = "0x600DBC6")]
    [Address(RVA = "0xBEDD90", Offset = "0xBEC790", VA = "0x180BEDD90")]
    private void ReleaseBuffer(ref ComputeBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC6 token=0x600DBC6 RVA=0xBEDD90");
    }
}
