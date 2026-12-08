// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002223")]
internal sealed class ParticleCommandBuilder
{
    [Token(Token = "0x400C445")]
    private const string DEPTH_PREPASS_MARKER = "Depth Prepass";

    [Token(Token = "0x400C446")]
    private const string CULLING_PASS_MARKER = "Culling Pass";

    [Token(Token = "0x400C447")]
    private const string DEPTH_MINMAX_PASS_MARKER = "Depth MinMax Pass";

    [Token(Token = "0x400C448")]
    private const string ACCUMULATION_MARKER = "Accumulation Pass";

    [Token(Token = "0x400C449")]
    private const int DEPTH_PREPASS = 0;

    [Token(Token = "0x400C44A")]
    private const int ACCUMULATION_PASS = 1;

    [Token(Token = "0x400C44B")]
    private const int COMPUTE_THREAD_GROUP_SIZE = 64;

    [Token(Token = "0x400C44C")]
    private const int DEPTH_MINMAX_THREAD_GROUP_SIZE = 8;

    [Token(Token = "0x400C44D")]
    [FieldOffset(Offset = "0x10")]
    private readonly IndirectParticlesProfile _profile;

    [Token(Token = "0x400C44E")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _particleMaterial;

    [Token(Token = "0x400C44F")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _cullingKernel;

    [Token(Token = "0x400C450")]
    [FieldOffset(Offset = "0x24")]
    private readonly int _depthMinMaxKernel;

    [Token(Token = "0x17001F73")]
    public bool IsReady
    {
        [Token(Token = "0x600DBC7")]
        [Address(RVA = "0xBEDE00", Offset = "0xBEC800", VA = "0x180BEDE00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC7 token=0x600DBC7 RVA=0xBEDE00"); }
    }

    [Token(Token = "0x600DBC8")]
    [Address(RVA = "0xBEE0F0", Offset = "0xBECAF0", VA = "0x180BEE0F0")]
    public ParticleCommandBuilder(IndirectParticlesProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC8 token=0x600DBC8 RVA=0xBEE0F0");
    }

    [Token(Token = "0x600DBC9")]
    [Address(RVA = "0xBEE3A0", Offset = "0xBECDA0", VA = "0x180BEE3A0")]
    public void Build(ParticleCameraContext context, SSAA ssaa, ParticleRenderData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBC9 token=0x600DBC9 RVA=0xBEE3A0");
    }

    [Token(Token = "0x600DBCA")]
    [Address(RVA = "0xBEE620", Offset = "0xBED020", VA = "0x180BEE620")]
    private void ApplyPrepass(
        CommandBuffer commandBuffer,
        ParticleRenderTargetHandler renderTargetHandler,
        MaterialPropertyBlock propertyBlock,
        ParticleBufferSet buffers
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBCA token=0x600DBCA RVA=0xBEE620");
    }

    [Token(Token = "0x600DBCB")]
    [Address(RVA = "0xBEEA20", Offset = "0xBED420", VA = "0x180BEEA20")]
    private void ApplyCulling(
        CommandBuffer commandBuffer,
        Camera camera,
        ParticleRenderTargetHandler renderTargetHandler,
        ParticleBufferSet buffers,
        ParticleRenderData data
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBCB token=0x600DBCB RVA=0xBEEA20");
    }

    [Token(Token = "0x600DBCC")]
    [Address(RVA = "0xBEFBA0", Offset = "0xBEE5A0", VA = "0x180BEFBA0")]
    private void ApplyDepthMinMax(
        CommandBuffer commandBuffer,
        ParticleRenderTargetHandler renderTargetHandler,
        MaterialPropertyBlock propertyBlock,
        ParticleRenderTargetSize targetSize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBCC token=0x600DBCC RVA=0xBEFBA0");
    }

    [Token(Token = "0x600DBCD")]
    [Address(RVA = "0xBF02A0", Offset = "0xBEECA0", VA = "0x180BF02A0")]
    private void ApplyAccumulation(
        CommandBuffer commandBuffer,
        ParticleRenderTargetHandler renderTargetHandler,
        MaterialPropertyBlock propertyBlock,
        ParticleBufferSet buffers,
        Vector3 origin
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBCD token=0x600DBCD RVA=0xBF02A0");
    }

    [Token(Token = "0x600DBCE")]
    [Address(RVA = "0xBF06D0", Offset = "0xBEF0D0", VA = "0x180BF06D0")]
    private void ApplyAccumulationProperties(
        MaterialPropertyBlock propertyBlock,
        ParticleBufferSet buffers,
        ParticleRenderTargetHandler renderTargetHandler,
        Vector3 origin
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBCE token=0x600DBCE RVA=0xBF06D0");
    }

    [Token(Token = "0x600DBCF")]
    [Address(RVA = "0xBF1450", Offset = "0xBEFE50", VA = "0x180BF1450")]
    private float GetMaxDistance(Camera camera, Vector3 origin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBCF token=0x600DBCF RVA=0xBF1450");
    }
}
