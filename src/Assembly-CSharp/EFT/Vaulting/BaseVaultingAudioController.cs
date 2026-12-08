// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationEventSystem;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x2002859")]
public abstract class BaseVaultingAudioController : IDisposable
{
    [Token(Token = "0x400E145")]
    private const float SURFACE_CHECK_RAYCAST_OFFSET = 0.5f;

    [Token(Token = "0x400E146")]
    private const float VAULTING_POINT_HEIGHT_OFFSET = 0.1f;

    [Token(Token = "0x400E147")]
    private const float VAULTING_SPHERE_CAST_RADIUS = 0.1f;

    [Token(Token = "0x400E148")]
    [FieldOffset(Offset = "0x10")]
    private readonly IVaultingParameters _vaultingParameters;

    [Token(Token = "0x400E149")]
    [FieldOffset(Offset = "0x18")]
    private readonly Sounds _sounds;

    [Token(Token = "0x400E14A")]
    [FieldOffset(Offset = "0x20")]
    private readonly BetterAudio _betterAudio;

    [Token(Token = "0x400E14B")]
    [FieldOffset(Offset = "0x28")]
    private readonly SpatialAudioSystem _spatialSystem;

    [Token(Token = "0x400E14C")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<BaseBallistic.ESurfaceSound, SurfaceSet> _soundBySurface;

    [Token(Token = "0x400E14D")]
    [FieldOffset(Offset = "0x38")]
    private readonly LayerMask _castMask;

    [Token(Token = "0x400E14E")]
    [FieldOffset(Offset = "0x3C")]
    private int _rolloff;

    [Token(Token = "0x400E14F")]
    [FieldOffset(Offset = "0x40")]
    private SoundBank _gearSoundBank;

    [Token(Token = "0x400E150")]
    [FieldOffset(Offset = "0x48")]
    private float _baseVolume;

    [Token(Token = "0x400E151")]
    [FieldOffset(Offset = "0x4C")]
    protected readonly EVaultingSoundType SoundType;

    [Token(Token = "0x400E152")]
    [FieldOffset(Offset = "0x50")]
    protected readonly IVaultingSoundsEvents VaultingEvents;

    [Token(Token = "0x400E153")]
    [FieldOffset(Offset = "0x58")]
    protected readonly IPlayer Player;

    [Token(Token = "0x400E154")]
    [FieldOffset(Offset = "0x60")]
    protected BaseBallistic.ESurfaceSound CurrentObstacleSurface;

    [Token(Token = "0x400E155")]
    [FieldOffset(Offset = "0x64")]
    protected BaseBallistic.ESurfaceSound CurrentTerrainSurface;

    [Token(Token = "0x600FC6D")]
    [Address(RVA = "0xE95BB0", Offset = "0xE945B0", VA = "0x180E95BB0")]
    protected BaseVaultingAudioController(
        Sounds sounds,
        BetterAudio betterAudio,
        SpatialAudioSystem spatialSystem,
        IVaultingSoundsEvents vaultingEvents,
        IVaultingParameters vaultingParams,
        IPlayer player,
        EVaultingSoundType vaultingSoundType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC6D token=0x600FC6D RVA=0xE95BB0");
    }

    [Token(Token = "0x600FC6E")]
    protected abstract float GetDistanceToCamera();

    [Token(Token = "0x600FC6F")]
    [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
    public void SetBaseVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC6F token=0x600FC6F RVA=0xE16DC0");
    }

    [Token(Token = "0x600FC70")]
    [Address(RVA = "0xE95FC0", Offset = "0xE949C0", VA = "0x180E95FC0")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC70 token=0x600FC70 RVA=0xE95FC0");
    }

    [Token(Token = "0x600FC71")]
    [Address(RVA = "0xE960D0", Offset = "0xE94AD0", VA = "0x180E960D0")]
    private void ChooseGearBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC71 token=0x600FC71 RVA=0xE960D0");
    }

    [Token(Token = "0x600FC72")]
    [Address(RVA = "0xE962F0", Offset = "0xE94CF0", VA = "0x180E962F0", Slot = "6")]
    protected virtual void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC72 token=0x600FC72 RVA=0xE962F0");
    }

    [Token(Token = "0x600FC73")]
    [Address(RVA = "0xE96480", Offset = "0xE94E80", VA = "0x180E96480", Slot = "7")]
    protected virtual void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC73 token=0x600FC73 RVA=0xE96480");
    }

    [Token(Token = "0x600FC74")]
    [Address(RVA = "0xE96620", Offset = "0xE95020", VA = "0x180E96620", Slot = "8")]
    protected virtual void OnStart(IAnimatorEventParameter eventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC74 token=0x600FC74 RVA=0xE96620");
    }

    [Token(Token = "0x600FC75")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    protected virtual void OnGrab(IAnimatorEventParameter eventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC75 token=0x600FC75 RVA=0x6C2000");
    }

    [Token(Token = "0x600FC76")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected virtual void OnSlide(IAnimatorEventParameter eventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC76 token=0x600FC76 RVA=0x6C2000");
    }

    [Token(Token = "0x600FC77")]
    [Address(RVA = "0xE96640", Offset = "0xE95040", VA = "0x180E96640", Slot = "11")]
    protected virtual void OnEnd(IAnimatorEventParameter eventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC77 token=0x600FC77 RVA=0xE96640");
    }

    [Token(Token = "0x600FC78")]
    [Address(RVA = "0xE96650", Offset = "0xE95050", VA = "0x180E96650")]
    private void FillSoundDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC78 token=0x600FC78 RVA=0xE96650");
    }

    [Token(Token = "0x600FC79")]
    [Address(RVA = "0xE96750", Offset = "0xE95150", VA = "0x180E96750")]
    protected bool TryGetVaultingSoundElement(
        EVaultingSoundState soundState,
        BaseBallistic.ESurfaceSound surfaceSound,
        out VaultingSoundSet.VaultingSoundElement soundElement
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC79 token=0x600FC79 RVA=0xE96750");
    }

    [Token(Token = "0x600FC7A")]
    [Address(RVA = "0xE96860", Offset = "0xE95260", VA = "0x180E96860")]
    protected bool TryGetSurfaceSet(BaseBallistic.ESurfaceSound surface, out SurfaceSet surfaceSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC7A token=0x600FC7A RVA=0xE96860");
    }

    [Token(Token = "0x600FC7B")]
    [Address(RVA = "0xE968D0", Offset = "0xE952D0", VA = "0x180E968D0", Slot = "12")]
    protected virtual void PlayGearSound(bool stereo = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC7B token=0x600FC7B RVA=0xE968D0");
    }

    [Token(Token = "0x600FC7C")]
    [Address(RVA = "0xE969E0", Offset = "0xE953E0", VA = "0x180E969E0")]
    protected void PlaySound(SoundBank bank, in VolumeRange volumeRange, bool stereo = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC7C token=0x600FC7C RVA=0xE969E0");
    }

    [Token(Token = "0x600FC7D")]
    [Address(RVA = "0xE96A20", Offset = "0xE95420", VA = "0x180E96A20")]
    protected void PlaySound(SoundBank bank, float minVolume = 0.1f, float maxVolume = 1f, bool stereo = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC7D token=0x600FC7D RVA=0xE96A20");
    }

    [Token(Token = "0x600FC7E")]
    [Address(RVA = "0xE96E70", Offset = "0xE95870", VA = "0x180E96E70")]
    private void UpdateObstacleSurface()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC7E token=0x600FC7E RVA=0xE96E70");
    }

    [Token(Token = "0x600FC7F")]
    [Address(RVA = "0xE971B0", Offset = "0xE95BB0", VA = "0x180E971B0")]
    private void UpdateTerrainSurface()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC7F token=0x600FC7F RVA=0xE971B0");
    }

    [Token(Token = "0x600FC80")]
    [Address(RVA = "0xE97480", Offset = "0xE95E80", VA = "0x180E97480")]
    private bool TryGetSurfaceBySphereCast(
        Vector3 startPos,
        Vector3 direction,
        float radius,
        float maxDistance,
        out BaseBallistic.ESurfaceSound surface
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC80 token=0x600FC80 RVA=0xE97480");
    }

    [Token(Token = "0x600FC81")]
    [Address(RVA = "0xE97630", Offset = "0xE96030", VA = "0x180E97630")]
    private bool TryGetSurfaceByRaycast(Vector3 startPos, Vector3 endPos, float maxDistance, out BaseBallistic.ESurfaceSound surface)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC81 token=0x600FC81 RVA=0xE97630");
    }

    [Token(Token = "0x600FC82")]
    [Address(RVA = "0xE97740", Offset = "0xE96140", VA = "0x180E97740")]
    private bool TryGetSurface(in RaycastHit hit, out BaseBallistic.ESurfaceSound surface)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC82 token=0x600FC82 RVA=0xE97740");
    }

    [Token(Token = "0x600FC83")]
    [Address(RVA = "0x871A90", Offset = "0x870490", VA = "0x180871A90")]
    protected void SetSourceRolloff(int rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC83 token=0x600FC83 RVA=0x871A90");
    }

    [Token(Token = "0x600FC84")]
    [Address(RVA = "0xE97980", Offset = "0xE96380", VA = "0x180E97980", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC84 token=0x600FC84 RVA=0xE97980");
    }
}
