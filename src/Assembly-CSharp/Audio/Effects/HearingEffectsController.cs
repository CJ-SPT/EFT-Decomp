// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.Data;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace Audio.Effects;

[Token(Token = "0x2001126")]
public sealed class HearingEffectsController
{
    [Token(Token = "0x4006913")]
    private const float DEFAULT_REVERB_LEVEL = -10000f;

    [Token(Token = "0x4006914")]
    private const float DEFAULT_HIGHPASS_FREQ = 10f;

    [Token(Token = "0x4006915")]
    private const float DEFAULT_HIGHPASS_RESONANCE = 1f;

    [Token(Token = "0x4006916")]
    private const float DEFAULT_ECHO_DELAY = 118f;

    [Token(Token = "0x4006917")]
    private const float DEFAULT_ECHO_DECAY = 0.00303f;

    [Token(Token = "0x4006918")]
    private const float DEFAULT_CHORUS_DELAY = 0.7f;

    [Token(Token = "0x4006919")]
    private const float DEFAULT_CHORUS_RATE = 0.8f;

    [Token(Token = "0x400691A")]
    private const float DEFAULT_CHORUS_DEPTH = 0.981f;

    [Token(Token = "0x400691B")]
    private const float DEFAULT_CHORUS_FEEDBACK = 0.743f;

    [Token(Token = "0x400691C")]
    private const float DEFAULT_MIX = 0f;

    [Token(Token = "0x400691D")]
    private const float SEND_OPEN_LEVEL = 0f;

    [Token(Token = "0x400691E")]
    private const float SEND_CLOSED_LEVEL = -80f;

    [Token(Token = "0x400691F")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<HearingEffect> _effects;

    [Token(Token = "0x4006920")]
    [FieldOffset(Offset = "0x18")]
    private readonly string[] _names;

    [Token(Token = "0x4006921")]
    [FieldOffset(Offset = "0x20")]
    private readonly float[] _defaultValues;

    [Token(Token = "0x4006922")]
    [FieldOffset(Offset = "0x28")]
    private readonly bool[] _isApplied;

    [Token(Token = "0x4006923")]
    [FieldOffset(Offset = "0x30")]
    private readonly AudioMixer _mixer;

    [Token(Token = "0x4006924")]
    [FieldOffset(Offset = "0x38")]
    private readonly string _sendLevelName;

    [Token(Token = "0x4006925")]
    [FieldOffset(Offset = "0x40")]
    private bool _hasApplied;

    [Token(Token = "0x4006926")]
    [FieldOffset(Offset = "0x41")]
    private bool _isSendOpen;

    [Token(Token = "0x60070EE")]
    [Address(RVA = "0x21CAA30", Offset = "0x21C9430", VA = "0x1821CAA30")]
    public HearingEffectsController(AudioMixer mixer, AudioMixerDataContainer mixerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070EE token=0x60070EE RVA=0x21CAA30");
    }

    [Token(Token = "0x60070EF")]
    [Address(RVA = "0x21CB1E0", Offset = "0x21C9BE0", VA = "0x1821CB1E0")]
    public void Reset(float worldVolume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070EF token=0x60070EF RVA=0x21CB1E0");
    }

    [Token(Token = "0x60070F0")]
    [Address(RVA = "0x21CB300", Offset = "0x21C9D00", VA = "0x1821CB300")]
    public void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070F0 token=0x60070F0 RVA=0x21CB300");
    }

    [Token(Token = "0x60070F1")]
    [Address(RVA = "0x21CB4C0", Offset = "0x21C9EC0", VA = "0x1821CB4C0")]
    public void Add(HearingEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070F1 token=0x60070F1 RVA=0x21CB4C0");
    }

    [Token(Token = "0x60070F2")]
    [Address(RVA = "0x21CB5D0", Offset = "0x21C9FD0", VA = "0x1821CB5D0")]
    public void Remove(HearingEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070F2 token=0x60070F2 RVA=0x21CB5D0");
    }

    [Token(Token = "0x60070F3")]
    [Address(RVA = "0x21CB630", Offset = "0x21CA030", VA = "0x1821CB630")]
    private void SetParameter(EHearingMixerParameter parameter, string name, float defaultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070F3 token=0x60070F3 RVA=0x21CB630");
    }

    [Token(Token = "0x60070F4")]
    [Address(RVA = "0x21CB690", Offset = "0x21CA090", VA = "0x1821CB690")]
    private void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070F4 token=0x60070F4 RVA=0x21CB690");
    }

    [Token(Token = "0x60070F5")]
    [Address(RVA = "0x21CBA60", Offset = "0x21CA460", VA = "0x1821CBA60")]
    private void SetSendOpen(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070F5 token=0x60070F5 RVA=0x21CBA60");
    }

    [Token(Token = "0x60070F6")]
    [Address(RVA = "0x21CBAB0", Offset = "0x21CA4B0", VA = "0x1821CBAB0")]
    private void Release(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070F6 token=0x60070F6 RVA=0x21CBAB0");
    }
}
