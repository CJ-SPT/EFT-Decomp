// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using AnimationEventSystem;
using Audio;
using Audio.SpatialSystem;
using CommonAssets.Scripts.Audio;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;

namespace EFT.Vaulting;

[Token(Token = "0x200285D")]
public class ObservedVaultingAudioController : BaseVaultingAudioController
{
    [Token(Token = "0x400E161")]
    [FieldOffset(Offset = "0x68")]
    private readonly ObservedPlayerView _observedPlayer;

    [Token(Token = "0x400E162")]
    [FieldOffset(Offset = "0x70")]
    private readonly ClientAudioSettings.PlayerAudioSettings _audioSettings;

    [Token(Token = "0x400E163")]
    [FieldOffset(Offset = "0x78")]
    private EnvironmentType _environment;

    [Token(Token = "0x1700256B")]
    private bool PlayAtListener
    {
        [Token(Token = "0x600FC8C")]
        [Address(RVA = "0xE97E10", Offset = "0xE96810", VA = "0x180E97E10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC8C token=0x600FC8C RVA=0xE97E10"); }
    }

    [Token(Token = "0x600FC8B")]
    [Address(RVA = "0xE97C00", Offset = "0xE96600", VA = "0x180E97C00")]
    public ObservedVaultingAudioController(
        Sounds sounds,
        BetterAudio betterAudio,
        SpatialAudioSystem spatialSystem,
        IVaultingSoundsEvents vaultingEvents,
        IVaultingParameters vaultingParams,
        ObservedPlayerView player,
        EVaultingSoundType vaultingSoundType,
        ClientAudioSettings.PlayerAudioSettings audioSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC8B token=0x600FC8B RVA=0xE97C00");
    }

    [Token(Token = "0x600FC8D")]
    [Address(RVA = "0xE97E30", Offset = "0xE96830", VA = "0x180E97E30")]
    private void SetEnvironment(int playerRaidId, EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC8D token=0x600FC8D RVA=0xE97E30");
    }

    [Token(Token = "0x600FC8E")]
    [Address(RVA = "0xE97E60", Offset = "0xE96860", VA = "0x180E97E60", Slot = "5")]
    protected override float GetDistanceToCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC8E token=0x600FC8E RVA=0xE97E60");
    }

    [Token(Token = "0x600FC8F")]
    [Address(RVA = "0xE97F20", Offset = "0xE96920", VA = "0x180E97F20", Slot = "8")]
    protected override void OnStart(IAnimatorEventParameter eventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC8F token=0x600FC8F RVA=0xE97F20");
    }

    [Token(Token = "0x600FC90")]
    [Address(RVA = "0xE98020", Offset = "0xE96A20", VA = "0x180E98020", Slot = "9")]
    protected override void OnGrab(IAnimatorEventParameter eventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC90 token=0x600FC90 RVA=0xE98020");
    }

    [Token(Token = "0x600FC91")]
    [Address(RVA = "0xE98140", Offset = "0xE96B40", VA = "0x180E98140", Slot = "10")]
    protected override void OnSlide(IAnimatorEventParameter eventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC91 token=0x600FC91 RVA=0xE98140");
    }

    [Token(Token = "0x600FC92")]
    [Address(RVA = "0xE98230", Offset = "0xE96C30", VA = "0x180E98230", Slot = "11")]
    protected override void OnEnd(IAnimatorEventParameter eventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC92 token=0x600FC92 RVA=0xE98230");
    }

    [Token(Token = "0x600FC93")]
    [Address(RVA = "0xE98350", Offset = "0xE96D50", VA = "0x180E98350")]
    private void UpdateSourceRolloff(EAudioMovementState movementState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC93 token=0x600FC93 RVA=0xE98350");
    }

    [Token(Token = "0x600FC94")]
    [Address(RVA = "0xE983B0", Offset = "0xE96DB0", VA = "0x180E983B0", Slot = "7")]
    protected override void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC94 token=0x600FC94 RVA=0xE983B0");
    }
}
