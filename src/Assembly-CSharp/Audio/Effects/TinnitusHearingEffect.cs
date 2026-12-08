// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace Audio.Effects;

[Token(Token = "0x200112C")]
public sealed class TinnitusHearingEffect : HearingEffect
{
    [Token(Token = "0x400692E")]
    [FieldOffset(Offset = "0x30")]
    private readonly TinnitusHearingPreset _preset;

    [Token(Token = "0x400692F")]
    [FieldOffset(Offset = "0x38")]
    private readonly EffectsSettings.ContusionSettings _settings;

    [Token(Token = "0x4006930")]
    [FieldOffset(Offset = "0x40")]
    private readonly LoopedSound _ringing;

    [Token(Token = "0x4006931")]
    [FieldOffset(Offset = "0x48")]
    private float _duration;

    [Token(Token = "0x4006932")]
    [FieldOffset(Offset = "0x4C")]
    private float _timeLeft;

    [Token(Token = "0x4006933")]
    [FieldOffset(Offset = "0x50")]
    private bool _isPaused;

    [Token(Token = "0x17001118")]
    private float Progress
    {
        [Token(Token = "0x600710D")]
        [Address(RVA = "0x21CC5B0", Offset = "0x21CAFB0", VA = "0x1821CC5B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600710D token=0x600710D RVA=0x21CC5B0"); }
    }

    [Token(Token = "0x600710C")]
    [Address(RVA = "0x21CC410", Offset = "0x21CAE10", VA = "0x1821CC410")]
    public TinnitusHearingEffect(TinnitusHearingPreset preset, EffectsSettings.ContusionSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600710C token=0x600710C RVA=0x21CC410");
    }

    [Token(Token = "0x600710E")]
    [Address(RVA = "0x21CC5E0", Offset = "0x21CAFE0", VA = "0x1821CC5E0")]
    public void SetDuration(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600710E token=0x600710E RVA=0x21CC5E0");
    }

    [Token(Token = "0x600710F")]
    [Address(RVA = "0x21CC630", Offset = "0x21CB030", VA = "0x1821CC630", Slot = "7")]
    public override void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600710F token=0x600710F RVA=0x21CC630");
    }

    [Token(Token = "0x6007110")]
    [Address(RVA = "0xE6AE30", Offset = "0xE69830", VA = "0x180E6AE30", Slot = "8")]
    public override void Resume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007110 token=0x6007110 RVA=0xE6AE30");
    }

    [Token(Token = "0x6007111")]
    [Address(RVA = "0x21CC660", Offset = "0x21CB060", VA = "0x1821CC660", Slot = "9")]
    public override bool TryGetValue(EHearingMixerParameter parameter, float defaultValue, out float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007111 token=0x6007111 RVA=0x21CC660");
    }

    [Token(Token = "0x6007112")]
    [Address(RVA = "0x21CC850", Offset = "0x21CB250", VA = "0x1821CC850", Slot = "10")]
    protected override void OnTick(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007112 token=0x6007112 RVA=0x21CC850");
    }

    [Token(Token = "0x6007113")]
    [Address(RVA = "0x21CC9B0", Offset = "0x21CB3B0", VA = "0x1821CC9B0", Slot = "11")]
    protected override void OnStopped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007113 token=0x6007113 RVA=0x21CC9B0");
    }
}
