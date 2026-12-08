// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.AudioWeatherSystem;
using CommonAssets.Scripts.Audio;
using EFT;
using Il2CppDummyDll;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001287")]
public class PlayerStepLayerAudioController : IPlayerStepAudioController, IDisposable
{
    [Token(Token = "0x40070B6")]
    private const float DEFAULT_SURFACE_MULTIPLIER = 0f;

    [Token(Token = "0x40070B7")]
    private const float MAX_STEP_VOLUME = 1f;

    [Token(Token = "0x40070B8")]
    [FieldOffset(Offset = "0x10")]
    private readonly float _minStepVolume;

    [Token(Token = "0x40070B9")]
    [FieldOffset(Offset = "0x14")]
    private readonly float _overallVolumeMultiplier;

    [Token(Token = "0x40070BA")]
    [FieldOffset(Offset = "0x18")]
    private Dictionary<EAudioMovementState, SoundBank> _banks;

    [Token(Token = "0x40070BB")]
    [FieldOffset(Offset = "0x20")]
    private BetterSource _source;

    [Token(Token = "0x40070BC")]
    [FieldOffset(Offset = "0x28")]
    private BaseBallistic.ESurfaceSound _currentSurface;

    [Token(Token = "0x40070BD")]
    [FieldOffset(Offset = "0x2C")]
    private bool _isUnderRoof;

    [Token(Token = "0x40070BE")]
    [FieldOffset(Offset = "0x30")]
    private readonly IPlayer _player;

    [Token(Token = "0x40070BF")]
    [FieldOffset(Offset = "0x38")]
    private readonly bool _allowedLimiter;

    [Token(Token = "0x40070C0")]
    [FieldOffset(Offset = "0x39")]
    private bool _isSourceInit;

    [Token(Token = "0x6007926")]
    [Address(RVA = "0x22537C0", Offset = "0x22521C0", VA = "0x1822537C0")]
    public PlayerStepLayerAudioController(
        SurfaceSet surfaceSet,
        IPlayer player,
        float minStepVolume = 0.1f,
        bool useOcclusion = false,
        ESeasonStatus season = ESeasonStatus.Summer,
        bool allowedLimiter = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007926 token=0x6007926 RVA=0x22537C0");
    }

    [Token(Token = "0x6007927")]
    [Address(RVA = "0x2253A90", Offset = "0x2252490", VA = "0x182253A90")]
    private void PlayerEnvironmentChangedHandler(int playerRaidId, EnvironmentType env)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007927 token=0x6007927 RVA=0x2253A90");
    }

    [Token(Token = "0x6007928")]
    [Address(RVA = "0x2253B60", Offset = "0x2252560", VA = "0x182253B60")]
    private void Init(SurfaceSet surfaceSet, IPlayer player, bool useOcclusion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007928 token=0x6007928 RVA=0x2253B60");
    }

    [Token(Token = "0x6007929")]
    [Address(RVA = "0x2253BB0", Offset = "0x22525B0", VA = "0x182253BB0")]
    private void FillBanks(SurfaceSet surfaceSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007929 token=0x6007929 RVA=0x2253BB0");
    }

    [Token(Token = "0x600792A")]
    [Address(RVA = "0x2253EA0", Offset = "0x22528A0", VA = "0x182253EA0", Slot = "9")]
    protected virtual void InitializeSource(IPlayer player, bool useOcclusion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600792A token=0x600792A RVA=0x2253EA0");
    }

    [Token(Token = "0x600792B")]
    [Address(RVA = "0x2254120", Offset = "0x2252B20", VA = "0x182254120")]
    public void SetUseOcclusion(bool useOcclusion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600792B token=0x600792B RVA=0x2254120");
    }

    [Token(Token = "0x600792C")]
    [Address(RVA = "0x2254140", Offset = "0x2252B40", VA = "0x182254140", Slot = "5")]
    public void UpdateSoundRolloff(float rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600792C token=0x600792C RVA=0x2254140");
    }

    [Token(Token = "0x600792D")]
    [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0", Slot = "6")]
    public void UpdateSurface(BaseBallistic.ESurfaceSound surface)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600792D token=0x600792D RVA=0x75EBA0");
    }

    [Token(Token = "0x600792E")]
    [Address(RVA = "0xE2FEF0", Offset = "0xE2E8F0", VA = "0x180E2FEF0", Slot = "7")]
    public void UpdateUnderRoofStatus(bool isUnderRoof)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600792E token=0x600792E RVA=0xE2FEF0");
    }

    [Token(Token = "0x600792F")]
    [Address(RVA = "0x2254240", Offset = "0x2252C40", VA = "0x182254240", Slot = "10")]
    public virtual void Play(
        EAudioMovementState movementState,
        EnvironmentType environment,
        float distance = 0f,
        float baseStepVolume = 1f,
        float blendParameter = 0f,
        bool stereo = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600792F token=0x600792F RVA=0x2254240");
    }

    [Token(Token = "0x6007930")]
    [Address(RVA = "0x2254460", Offset = "0x2252E60", VA = "0x182254460", Slot = "11")]
    protected virtual float CalculateFinalVolume(float baseStepVolume, SoundBank bank, bool stereo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007930 token=0x6007930 RVA=0x2254460");
    }

    [Token(Token = "0x6007931")]
    [Address(RVA = "0x2254670", Offset = "0x2253070", VA = "0x182254670")]
    private float GetSurfaceVolumeMult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007931 token=0x6007931 RVA=0x2254670");
    }

    [Token(Token = "0x6007932")]
    [Address(RVA = "0x22547C0", Offset = "0x22531C0", VA = "0x1822547C0")]
    protected bool TryGetBank(EAudioMovementState movementState, out SoundBank bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007932 token=0x6007932 RVA=0x22547C0");
    }

    [Token(Token = "0x6007933")]
    [Address(RVA = "0x2254830", Offset = "0x2253230", VA = "0x182254830", Slot = "12")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007933 token=0x6007933 RVA=0x2254830");
    }

    [Token(Token = "0x6007934")]
    [Address(RVA = "0x22549C0", Offset = "0x22533C0", VA = "0x1822549C0")]
    private void ReleaseSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007934 token=0x6007934 RVA=0x22549C0");
    }
}
