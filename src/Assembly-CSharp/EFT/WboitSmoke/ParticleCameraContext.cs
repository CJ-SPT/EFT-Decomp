// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002210")]
internal sealed class ParticleCameraContext : IDisposable
{
    [Token(Token = "0x400C3C4")]
    [FieldOffset(Offset = "0x10")]
    private readonly CameraEvent _injectionEvent;

    [Token(Token = "0x400C3C5")]
    [FieldOffset(Offset = "0x18")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x400C3C6")]
    [FieldOffset(Offset = "0x20")]
    private bool _isDisposed;

    [Token(Token = "0x400C3C7")]
    [FieldOffset(Offset = "0x21")]
    private bool _hasCommands;

    [Token(Token = "0x400C3C8")]
    [FieldOffset(Offset = "0x28")]
    private Camera _camera;

    [Token(Token = "0x400C3C9")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly ECameraType CameraType__BackingField;

    [Token(Token = "0x400C3CA")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ParticleRenderTargetHandler RenderTargetHandler__BackingField;

    [Token(Token = "0x400C3CB")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly ParticleBufferSet Buffers__BackingField;

    [Token(Token = "0x400C3CC")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly MaterialPropertyBlock PropertyBlock__BackingField;

    [Token(Token = "0x17001F36")]
    public ECameraType CameraType
    {
        [Token(Token = "0x600DB35")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DB35 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CameraType__BackingField;
        }
    }

    [Token(Token = "0x17001F37")]
    public Camera Camera
    {
        [Token(Token = "0x600DB36")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600DB36 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._camera;
        }
    }

    [Token(Token = "0x17001F38")]
    public CommandBuffer CommandBuffer
    {
        [Token(Token = "0x600DB37")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600DB37 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._commandBuffer;
        }
    }

    [Token(Token = "0x17001F39")]
    public ParticleRenderTargetHandler RenderTargetHandler
    {
        [Token(Token = "0x600DB38")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DB38 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RenderTargetHandler__BackingField;
        }
    }

    [Token(Token = "0x17001F3A")]
    public ParticleBufferSet Buffers
    {
        [Token(Token = "0x600DB39")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DB39 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Buffers__BackingField;
        }
    }

    [Token(Token = "0x17001F3B")]
    public MaterialPropertyBlock PropertyBlock
    {
        [Token(Token = "0x600DB3A")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DB3A nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PropertyBlock__BackingField;
        }
    }

    [Token(Token = "0x17001F3C")]
    public bool CanRender
    {
        [Token(Token = "0x600DB3B")]
        [Address(RVA = "0xBE4F00", Offset = "0xBE3900", VA = "0x180BE4F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB3B token=0x600DB3B RVA=0xBE4F00"); }
    }

    [Token(Token = "0x17001F3D")]
    public bool HasPreparedFrame
    {
        [Token(Token = "0x600DB3C")]
        [Address(RVA = "0xBE5030", Offset = "0xBE3A30", VA = "0x180BE5030")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB3C token=0x600DB3C RVA=0xBE5030"); }
    }

    [Token(Token = "0x600DB3D")]
    [Address(RVA = "0xBE5060", Offset = "0xBE3A60", VA = "0x180BE5060")]
    public ParticleCameraContext(
        ECameraType cameraType,
        string commandBufferName,
        CameraEvent injectionEvent,
        IndirectParticlesProfile profile
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB3D token=0x600DB3D RVA=0xBE5060");
    }

    [Token(Token = "0x600DB3E")]
    [Address(RVA = "0xBE5510", Offset = "0xBE3F10", VA = "0x180BE5510")]
    public void SetCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB3E token=0x600DB3E RVA=0xBE5510");
    }

    [Token(Token = "0x600DB3F")]
    [Address(RVA = "0xBE5690", Offset = "0xBE4090", VA = "0x180BE5690")]
    public void UploadParticleRange(List<GpuParticle> particles, int startIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB3F token=0x600DB3F RVA=0xBE5690");
    }

    [Token(Token = "0x600DB40")]
    [Address(RVA = "0xBE5750", Offset = "0xBE4150", VA = "0x180BE5750")]
    public void SetParticleCount(int particleCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB40 token=0x600DB40 RVA=0xBE5750");
    }

    [Token(Token = "0x600DB41")]
    [Address(RVA = "0xBE5770", Offset = "0xBE4170", VA = "0x180BE5770")]
    public void Attach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB41 token=0x600DB41 RVA=0xBE5770");
    }

    [Token(Token = "0x600DB42")]
    [Address(RVA = "0xBE58A0", Offset = "0xBE42A0", VA = "0x180BE58A0")]
    public void Detach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB42 token=0x600DB42 RVA=0xBE58A0");
    }

    [Token(Token = "0x600DB43")]
    [Address(RVA = "0xBE5990", Offset = "0xBE4390", VA = "0x180BE5990")]
    public void ClearCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB43 token=0x600DB43 RVA=0xBE5990");
    }

    [Token(Token = "0x600DB44")]
    [Address(RVA = "0xBE5BB0", Offset = "0xBE45B0", VA = "0x180BE5BB0")]
    public void MarkFramePrepared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB44 token=0x600DB44 RVA=0xBE5BB0");
    }

    [Token(Token = "0x600DB45")]
    [Address(RVA = "0xBE5BC0", Offset = "0xBE45C0", VA = "0x180BE5BC0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB45 token=0x600DB45 RVA=0xBE5BC0");
    }
}
