// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.VolumePropagation;
using EFT.VolumePropagation.Rendering;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002218")]
public sealed class IndirectParticlesRenderer : IVolumeRenderer, IDisposable
{
    [Token(Token = "0x400C40A")]
    [FieldOffset(Offset = "0x10")]
    private readonly IndirectParticlesProfile _profile;

    [Token(Token = "0x400C40B")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<GpuParticle> _particles;

    [Token(Token = "0x400C40C")]
    [FieldOffset(Offset = "0x20")]
    private readonly Vector3 _origin;

    [Token(Token = "0x400C40D")]
    [FieldOffset(Offset = "0x30")]
    private readonly Plane[] _frustumPlanes;

    [Token(Token = "0x400C40E")]
    [FieldOffset(Offset = "0x38")]
    private readonly float _voxelSize;

    [Token(Token = "0x400C40F")]
    [FieldOffset(Offset = "0x40")]
    private readonly ParticleCompositeObject _compositeObject;

    [Token(Token = "0x400C410")]
    [FieldOffset(Offset = "0x48")]
    private readonly ParticleCameraRegistry _cameraRegistry;

    [Token(Token = "0x400C411")]
    [FieldOffset(Offset = "0x50")]
    private readonly ParticleCommandBuilder _commandBuilder;

    [Token(Token = "0x400C412")]
    [FieldOffset(Offset = "0x58")]
    private readonly GpuParticleBatchBuilder _particleBatchBuilder;

    [Token(Token = "0x400C413")]
    [FieldOffset(Offset = "0x60")]
    private readonly EnvironmentStencilCache _environmentStencilCache;

    [Token(Token = "0x400C414")]
    [FieldOffset(Offset = "0x68")]
    private Bounds _localBounds;

    [Token(Token = "0x400C415")]
    [FieldOffset(Offset = "0x80")]
    private bool _hasLocalBounds;

    [Token(Token = "0x400C416")]
    [FieldOffset(Offset = "0x81")]
    private bool _isDisposed;

    [Token(Token = "0x400C417")]
    [FieldOffset(Offset = "0x84")]
    private float _totalAlpha;

    [Token(Token = "0x400C418")]
    [FieldOffset(Offset = "0x88")]
    private float _fadeoutStartTime;

    [Token(Token = "0x400C419")]
    [FieldOffset(Offset = "0x8C")]
    private bool _fadeoutStarted;

    [Token(Token = "0x400C41A")]
    [FieldOffset(Offset = "0x8D")]
    [CompilerGenerated]
    private bool FadeoutComplete__BackingField;

    [Token(Token = "0x17001F6A")]
    public float DistanceToCamera
    {
        [Token(Token = "0x600DB89")]
        [Address(RVA = "0xBE72E0", Offset = "0xBE5CE0", VA = "0x180BE72E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB89 token=0x600DB89 RVA=0xBE72E0"); }
    }

    [Token(Token = "0x17001F6B")]
    public bool FadeoutComplete
    {
        [Token(Token = "0x600DB8A")]
        [Address(RVA = "0xBE75A0", Offset = "0xBE5FA0", VA = "0x180BE75A0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DB8A nativeRVA=0xBE75A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FadeoutComplete__BackingField;
        }
        [Token(Token = "0x600DB8B")]
        [Address(RVA = "0xBE75B0", Offset = "0xBE5FB0", VA = "0x180BE75B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600DB8B nativeRVA=0xBE75B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FadeoutComplete__BackingField = value;
        }
    }

    [Token(Token = "0x600DB8C")]
    [Address(RVA = "0xBE75C0", Offset = "0xBE5FC0", VA = "0x180BE75C0")]
    public IndirectParticlesRenderer(IndirectParticlesProfile profile, Vector3 origin, float voxelSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB8C token=0x600DB8C RVA=0xBE75C0");
    }

    [Token(Token = "0x600DB8D")]
    [Address(RVA = "0xBE7E10", Offset = "0xBE6810", VA = "0x180BE7E10", Slot = "9")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB8D token=0x600DB8D RVA=0xBE7E10");
    }

    [Token(Token = "0x600DB8E")]
    [Address(RVA = "0xBE7F20", Offset = "0xBE6920", VA = "0x180BE7F20", Slot = "5")]
    public void AppendVoxels(IReadOnlyList<VoxelUnit> particles, int fromIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB8E token=0x600DB8E RVA=0xBE7F20");
    }

    [Token(Token = "0x600DB8F")]
    [Address(RVA = "0xBE8140", Offset = "0xBE6B40", VA = "0x180BE8140", Slot = "7")]
    public void StartFadeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB8F token=0x600DB8F RVA=0xBE8140");
    }

    [Token(Token = "0x600DB90")]
    [Address(RVA = "0xBE81A0", Offset = "0xBE6BA0", VA = "0x180BE81A0", Slot = "6")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB90 token=0x600DB90 RVA=0xBE81A0");
    }

    [Token(Token = "0x600DB91")]
    [Address(RVA = "0xBE8500", Offset = "0xBE6F00", VA = "0x180BE8500")]
    private bool TryGetAppendCount(IReadOnlyList<VoxelUnit> source, int fromIndex, int requestedCount, out int countToAdd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB91 token=0x600DB91 RVA=0xBE8500");
    }

    [Token(Token = "0x600DB92")]
    [Address(RVA = "0xBE87C0", Offset = "0xBE71C0", VA = "0x180BE87C0")]
    private void AppendParticleBatch(IReadOnlyList<VoxelUnit> source, int fromIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB92 token=0x600DB92 RVA=0xBE87C0");
    }

    [Token(Token = "0x600DB93")]
    [Address(RVA = "0xBE8BC0", Offset = "0xBE75C0", VA = "0x180BE8BC0")]
    private void AppendParticles(IndirectParticleBatch batch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB93 token=0x600DB93 RVA=0xBE8BC0");
    }

    [Token(Token = "0x600DB94")]
    [Address(RVA = "0xBE8DB0", Offset = "0xBE77B0", VA = "0x180BE8DB0")]
    private void EncapsulateBounds(Bounds appendBounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB94 token=0x600DB94 RVA=0xBE8DB0");
    }

    [Token(Token = "0x600DB95")]
    [Address(RVA = "0xBE8E30", Offset = "0xBE7830", VA = "0x180BE8E30")]
    private void ResetSmokeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB95 token=0x600DB95 RVA=0xBE8E30");
    }

    [Token(Token = "0x600DB96")]
    [Address(RVA = "0xBE8FA0", Offset = "0xBE79A0", VA = "0x180BE8FA0")]
    private void HideSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB96 token=0x600DB96 RVA=0xBE8FA0");
    }

    [Token(Token = "0x600DB97")]
    [Address(RVA = "0xBE9000", Offset = "0xBE7A00", VA = "0x180BE9000")]
    private void UpdateFadeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB97 token=0x600DB97 RVA=0xBE9000");
    }

    [Token(Token = "0x600DB98")]
    [Address(RVA = "0xBE9120", Offset = "0xBE7B20", VA = "0x180BE9120")]
    private bool CanRenderSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB98 token=0x600DB98 RVA=0xBE9120");
    }

    [Token(Token = "0x600DB99")]
    [Address(RVA = "0xBE9520", Offset = "0xBE7F20", VA = "0x180BE9520")]
    private bool UpdateCamera(ParticleCameraContext context, ParticleRenderData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB99 token=0x600DB99 RVA=0xBE9520");
    }

    [Token(Token = "0x600DB9A")]
    [Address(RVA = "0xBE95E0", Offset = "0xBE7FE0", VA = "0x180BE95E0")]
    private float GetEnvironmentCacheCellSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB9A token=0x600DB9A RVA=0xBE95E0");
    }

    [Token(Token = "0x600DB9B")]
    [Address(RVA = "0xBE9630", Offset = "0xBE8030", VA = "0x180BE9630")]
    private void ResetBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB9B token=0x600DB9B RVA=0xBE9630");
    }

    [Token(Token = "0x600DB9C")]
    [Address(RVA = "0xBE9670", Offset = "0xBE8070", VA = "0x180BE9670")]
    private Bounds GetWorldBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB9C token=0x600DB9C RVA=0xBE9670");
    }

    [Token(Token = "0x600DB9D")]
    [Address(RVA = "0xBE9700", Offset = "0xBE8100", VA = "0x180BE9700")]
    private bool IsVisibleFromCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB9D token=0x600DB9D RVA=0xBE9700");
    }

    [Token(Token = "0x600DB9E")]
    [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__22_0()
    {
        // Reimplemented token=0x0600DB9E nativeRVA=0x8612B0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._totalAlpha;
    }
}
