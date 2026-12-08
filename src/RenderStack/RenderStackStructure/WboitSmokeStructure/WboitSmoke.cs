// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000F2")]
public class WboitSmoke : IWboitSmoke, IFeature
{
    [Token(Token = "0x400072C")]
    private const int DEFAULT_VOLUME_ID = 0;

    [Token(Token = "0x400072D")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<WboitSmokeVolume> _volumes;

    [Token(Token = "0x400072E")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, WboitSmokeVolume> _volumeById;

    [Token(Token = "0x400072F")]
    [FieldOffset(Offset = "0x20")]
    private readonly WboitSmokeProfile _profile;

    [Token(Token = "0x4000730")]
    [FieldOffset(Offset = "0x28")]
    private readonly WboitSmokeSettings _settings;

    [Token(Token = "0x4000731")]
    [FieldOffset(Offset = "0x30")]
    private readonly StencilCacheHandler _stencilCacheHandler;

    [Token(Token = "0x4000732")]
    [FieldOffset(Offset = "0x38")]
    private GpuParticleBatchBuilder _particleBatchBuilder;

    [Token(Token = "0x4000733")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _origin;

    [Token(Token = "0x4000734")]
    [FieldOffset(Offset = "0x4C")]
    private float _voxelSize;

    [Token(Token = "0x4000735")]
    [FieldOffset(Offset = "0x50")]
    private Bounds _localBounds;

    [Token(Token = "0x4000736")]
    [FieldOffset(Offset = "0x68")]
    private bool _hasLocalBounds;

    [Token(Token = "0x4000737")]
    [FieldOffset(Offset = "0x69")]
    private bool _initialized;

    [Token(Token = "0x4000738")]
    [FieldOffset(Offset = "0x6C")]
    private int _activeVolumeId;

    [Token(Token = "0x4000739")]
    [FieldOffset(Offset = "0x70")]
    private int _dataVersion;

    [Token(Token = "0x400073A")]
    [FieldOffset(Offset = "0x74")]
    private float _totalAlpha;

    [Token(Token = "0x400073B")]
    [FieldOffset(Offset = "0x78")]
    private float _fadeoutStartTime;

    [Token(Token = "0x400073C")]
    [FieldOffset(Offset = "0x7C")]
    private bool _fadeoutStarted;

    [Token(Token = "0x400073D")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private int ParticleCount__BackingField;

    [Token(Token = "0x400073E")]
    [FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private bool FadeoutComplete__BackingField;

    [Token(Token = "0x170002B3")]
    private float EnvironmentCacheCellSize
    {
        [Token(Token = "0x6000662")]
        [Address(RVA = "0x4AB96E0", Offset = "0x4AB80E0", VA = "0x184AB96E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000662 token=0x6000662 RVA=0x4AB96E0"); }
    }

    [Token(Token = "0x170002B4")]
    public WboitSmokeProfile Profile
    {
        [Token(Token = "0x6000663")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000663 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._profile;
        }
    }

    [Token(Token = "0x170002B5")]
    public WboitSmokeSettings Settings
    {
        [Token(Token = "0x6000664")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000664 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x170002B6")]
    public IReadOnlyList<WboitSmokeVolume> Volumes
    {
        [Token(Token = "0x6000665")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000665 token=0x6000665 RVA=0x747140"); }
    }

    [Token(Token = "0x170002B7")]
    public int VolumeVersion
    {
        [Token(Token = "0x6000666")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        get
        {
            // Reimplemented token=0x06000666 nativeRVA=0xFCDD40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dataVersion;
        }
    }

    [Token(Token = "0x170002B8")]
    public int ParticleCount
    {
        [Token(Token = "0x6000667")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000667 nativeRVA=0xBAC3F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ParticleCount__BackingField;
        }
        [Token(Token = "0x6000668")]
        [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000668 nativeRVA=0xBAC400.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.ParticleCount__BackingField = value;
        }
    }

    [Token(Token = "0x170002B9")]
    public Vector3 Origin
    {
        [Token(Token = "0x6000669")]
        [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000669 token=0x6000669 RVA=0x1B05210"); }
    }

    [Token(Token = "0x170002BA")]
    public float TotalAlpha
    {
        [Token(Token = "0x600066A")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x0600066A nativeRVA=0xBE6AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._totalAlpha;
        }
    }

    [Token(Token = "0x170002BB")]
    public bool HasLocalBounds
    {
        [Token(Token = "0x600066B")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0")]
        get
        {
            // Reimplemented token=0x0600066B nativeRVA=0x714AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hasLocalBounds;
        }
    }

    [Token(Token = "0x170002BC")]
    public bool IsInitialized
    {
        [Token(Token = "0x600066C")]
        [Address(RVA = "0x1FED7B0", Offset = "0x1FEC1B0", VA = "0x181FED7B0")]
        get
        {
            // Reimplemented token=0x0600066C nativeRVA=0x1FED7B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._initialized;
        }
    }

    [Token(Token = "0x170002BD")]
    public bool FadeoutComplete
    {
        [Token(Token = "0x600066D")]
        [Address(RVA = "0xE486A0", Offset = "0xE470A0", VA = "0x180E486A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600066D nativeRVA=0xE486A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.FadeoutComplete__BackingField;
        }
        [Token(Token = "0x600066E")]
        [Address(RVA = "0x23B8350", Offset = "0x23B6D50", VA = "0x1823B8350")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600066E nativeRVA=0x23B8350.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.FadeoutComplete__BackingField = value;
        }
    }

    [Token(Token = "0x170002BE")]
    public Bounds WorldBounds
    {
        [Token(Token = "0x600066F")]
        [Address(RVA = "0x4AB9730", Offset = "0x4AB8130", VA = "0x184AB9730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600066F token=0x600066F RVA=0x4AB9730"); }
    }

    [Token(Token = "0x6000670")]
    [Address(RVA = "0x4AB9790", Offset = "0x4AB8190", VA = "0x184AB9790")]
    public WboitSmoke(WboitSmokeProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000670 token=0x6000670 RVA=0x4AB9790");
    }

    [Token(Token = "0x6000671")]
    [Address(RVA = "0x4AB9BD0", Offset = "0x4AB85D0", VA = "0x184AB9BD0", Slot = "4")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000671 token=0x6000671 RVA=0x4AB9BD0");
    }

    [Token(Token = "0x6000672")]
    [Address(RVA = "0x4AB9C40", Offset = "0x4AB8640", VA = "0x184AB9C40")]
    public void Initialize(Vector3 origin, float voxelSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000672 token=0x6000672 RVA=0x4AB9C40");
    }

    [Token(Token = "0x6000673")]
    [Address(RVA = "0x4AB9D40", Offset = "0x4AB8740", VA = "0x184AB9D40")]
    public void SetActiveSmokeBuffer(int volumeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000673 token=0x6000673 RVA=0x4AB9D40");
    }

    [Token(Token = "0x6000674")]
    [Address(RVA = "0x4AB9D60", Offset = "0x4AB8760", VA = "0x184AB9D60")]
    public void AppendVoxels(IReadOnlyList<ParticleUnit> voxels, int fromIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000674 token=0x6000674 RVA=0x4AB9D60");
    }

    [Token(Token = "0x6000675")]
    [Address(RVA = "0x4AB9E00", Offset = "0x4AB8800", VA = "0x184AB9E00")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000675 token=0x6000675 RVA=0x4AB9E00");
    }

    [Token(Token = "0x6000676")]
    [Address(RVA = "0x4ABA0C0", Offset = "0x4AB8AC0", VA = "0x184ABA0C0")]
    public void StartFadeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000676 token=0x6000676 RVA=0x4ABA0C0");
    }

    [Token(Token = "0x6000677")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000677 token=0x6000677 RVA=0x6C2000");
    }

    [Token(Token = "0x6000678")]
    [Address(RVA = "0x4ABA120", Offset = "0x4AB8B20", VA = "0x184ABA120", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000678 token=0x6000678 RVA=0x4ABA120");
    }

    [Token(Token = "0x6000679")]
    [Address(RVA = "0x4ABA240", Offset = "0x4AB8C40", VA = "0x184ABA240", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000679 token=0x6000679 RVA=0x4ABA240");
    }

    [Token(Token = "0x600067A")]
    [Address(RVA = "0x4ABA250", Offset = "0x4AB8C50", VA = "0x184ABA250")]
    private int GetSafeAppendCount(IReadOnlyList<ParticleUnit> source, int fromIndex, int requestedCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067A token=0x600067A RVA=0x4ABA250");
    }

    [Token(Token = "0x600067B")]
    [Address(RVA = "0x4ABA410", Offset = "0x4AB8E10", VA = "0x184ABA410")]
    private WboitSmokeVolume GetOrCreateVolume(int volumeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067B token=0x600067B RVA=0x4ABA410");
    }

    [Token(Token = "0x600067C")]
    [Address(RVA = "0x4ABA5C0", Offset = "0x4AB8FC0", VA = "0x184ABA5C0")]
    private void AppendParticles(WboitSmokeVolume volume, IReadOnlyList<ParticleUnit> voxels, int fromIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067C token=0x600067C RVA=0x4ABA5C0");
    }

    [Token(Token = "0x600067D")]
    [Address(RVA = "0x4ABAC40", Offset = "0x4AB9640", VA = "0x184ABAC40")]
    private void EncapsulateBounds(Bounds appendBounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067D token=0x600067D RVA=0x4ABAC40");
    }
}
