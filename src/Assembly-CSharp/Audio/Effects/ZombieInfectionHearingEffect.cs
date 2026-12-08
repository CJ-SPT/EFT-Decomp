// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Token(Token = "0x200112E")]
public sealed class ZombieInfectionHearingEffect : HearingEffect
{
    [Token(Token = "0x4006938")]
    [FieldOffset(Offset = "0x30")]
    private readonly ZombieInfectionHearingPreset _preset;

    [Token(Token = "0x4006939")]
    [FieldOffset(Offset = "0x38")]
    private readonly EffectsSettings.ZombieInfectionSettings _settings;

    [Token(Token = "0x400693A")]
    [FieldOffset(Offset = "0x40")]
    private float _elapsed;

    [Token(Token = "0x400693B")]
    [FieldOffset(Offset = "0x44")]
    private float _psychoTimeLeft;

    [Token(Token = "0x400693C")]
    [FieldOffset(Offset = "0x48")]
    private float _coughTimeLeft;

    [Token(Token = "0x400693D")]
    [FieldOffset(Offset = "0x4C")]
    private bool _isAccumulating;

    [Token(Token = "0x400693E")]
    [FieldOffset(Offset = "0x4D")]
    private bool _isHeartbeatActive;

    [Token(Token = "0x1700111D")]
    private float ScaledApplyTime
    {
        [Token(Token = "0x600711B")]
        [Address(RVA = "0x21CCC90", Offset = "0x21CB690", VA = "0x1821CCC90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600711B token=0x600711B RVA=0x21CCC90"); }
    }

    [Token(Token = "0x1700111E")]
    private float Progress
    {
        [Token(Token = "0x600711C")]
        [Address(RVA = "0x21CCCC0", Offset = "0x21CB6C0", VA = "0x1821CCCC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600711C token=0x600711C RVA=0x21CCCC0"); }
    }

    [Token(Token = "0x600711A")]
    [Address(RVA = "0x21CCBA0", Offset = "0x21CB5A0", VA = "0x1821CCBA0")]
    public ZombieInfectionHearingEffect(ZombieInfectionHearingPreset preset, EffectsSettings.ZombieInfectionSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600711A token=0x600711A RVA=0x21CCBA0");
    }

    [Token(Token = "0x600711D")]
    [Address(RVA = "0x21CCD40", Offset = "0x21CB740", VA = "0x1821CCD40", Slot = "4")]
    public override void Enable(float fadeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600711D token=0x600711D RVA=0x21CCD40");
    }

    [Token(Token = "0x600711E")]
    [Address(RVA = "0x21CCDE0", Offset = "0x21CB7E0", VA = "0x1821CCDE0", Slot = "5")]
    public override void ForceApply(float fadeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600711E token=0x600711E RVA=0x21CCDE0");
    }

    [Token(Token = "0x600711F")]
    [Address(RVA = "0x21CCE70", Offset = "0x21CB870", VA = "0x1821CCE70", Slot = "6")]
    public override void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600711F token=0x600711F RVA=0x21CCE70");
    }

    [Token(Token = "0x6007120")]
    [Address(RVA = "0x21CCEE0", Offset = "0x21CB8E0", VA = "0x1821CCEE0", Slot = "9")]
    public override bool TryGetValue(EHearingMixerParameter parameter, float defaultValue, out float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007120 token=0x6007120 RVA=0x21CCEE0");
    }

    [Token(Token = "0x6007121")]
    [Address(RVA = "0x21CD110", Offset = "0x21CBB10", VA = "0x1821CD110", Slot = "10")]
    protected override void OnTick(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007121 token=0x6007121 RVA=0x21CD110");
    }

    [Token(Token = "0x6007122")]
    [Address(RVA = "0x21CD3C0", Offset = "0x21CBDC0", VA = "0x1821CD3C0", Slot = "11")]
    protected override void OnStopped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007122 token=0x6007122 RVA=0x21CD3C0");
    }

    [Token(Token = "0x6007123")]
    [Address(RVA = "0x21CD3D0", Offset = "0x21CBDD0", VA = "0x1821CD3D0")]
    private void Enable(float fadeTime, bool accumulating)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007123 token=0x6007123 RVA=0x21CD3D0");
    }

    [Token(Token = "0x6007124")]
    [Address(RVA = "0x21CD4B0", Offset = "0x21CBEB0", VA = "0x1821CD4B0")]
    private void StartHeartbeat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007124 token=0x6007124 RVA=0x21CD4B0");
    }

    [Token(Token = "0x6007125")]
    [Address(RVA = "0x21CD6A0", Offset = "0x21CC0A0", VA = "0x1821CD6A0")]
    private void TickHeartbeat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007125 token=0x6007125 RVA=0x21CD6A0");
    }

    [Token(Token = "0x6007126")]
    [Address(RVA = "0x21CDAB0", Offset = "0x21CC4B0", VA = "0x1821CDAB0")]
    private void StopHeartbeat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007126 token=0x6007126 RVA=0x21CDAB0");
    }

    [Token(Token = "0x6007127")]
    [Address(RVA = "0x21CDBE0", Offset = "0x21CC5E0", VA = "0x1821CDBE0")]
    private float HeartbeatCurveEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007127 token=0x6007127 RVA=0x21CDBE0");
    }

    [Token(Token = "0x6007128")]
    [Address(RVA = "0x21CDD60", Offset = "0x21CC760", VA = "0x1821CDD60")]
    private void TickPsycho(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007128 token=0x6007128 RVA=0x21CDD60");
    }

    [Token(Token = "0x6007129")]
    [Address(RVA = "0x21CDE70", Offset = "0x21CC870", VA = "0x1821CDE70")]
    private void TickCough(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007129 token=0x6007129 RVA=0x21CDE70");
    }

    [Token(Token = "0x600712A")]
    [Address(RVA = "0x21CE000", Offset = "0x21CCA00", VA = "0x1821CE000")]
    private void PlayOneShot(AudioClip clip, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600712A token=0x600712A RVA=0x21CE000");
    }
}
