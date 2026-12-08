// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Token(Token = "0x200111C")]
[RequireComponent(typeof(AudioHighPassFilter), typeof(AudioLowPassFilter))]
public sealed class AudioBuiltinEQFilter : AudioEQFilterBase
{
    [Token(Token = "0x40068CE")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AudioHighPassFilter _highPassFilter;

    [Token(Token = "0x40068CF")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AudioLowPassFilter _lowPassFilter;

    [Token(Token = "0x60070B3")]
    [Address(RVA = "0x21C86E0", Offset = "0x21C70E0", VA = "0x1821C86E0", Slot = "13")]
    protected override void InitializeComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070B3 token=0x60070B3 RVA=0x21C86E0");
    }

    [Token(Token = "0x60070B4")]
    [Address(RVA = "0x21C8930", Offset = "0x21C7330", VA = "0x1821C8930", Slot = "14")]
    protected override void ApplyHighPass(float frequency, float q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070B4 token=0x60070B4 RVA=0x21C8930");
    }

    [Token(Token = "0x60070B5")]
    [Address(RVA = "0x21C8980", Offset = "0x21C7380", VA = "0x1821C8980", Slot = "15")]
    protected override void ApplyLowPass(float frequency, float q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070B5 token=0x60070B5 RVA=0x21C8980");
    }

    [Token(Token = "0x60070B6")]
    [Address(RVA = "0x21C89D0", Offset = "0x21C73D0", VA = "0x1821C89D0", Slot = "16")]
    protected override void OnHighPassEnabled(bool targetState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070B6 token=0x60070B6 RVA=0x21C89D0");
    }

    [Token(Token = "0x60070B7")]
    [Address(RVA = "0x21C8A30", Offset = "0x21C7430", VA = "0x1821C8A30", Slot = "17")]
    protected override void OnLowPassEnabled(bool targetState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070B7 token=0x60070B7 RVA=0x21C8A30");
    }

    [Token(Token = "0x60070B8")]
    [Address(RVA = "0x21C8A90", Offset = "0x21C7490", VA = "0x1821C8A90", Slot = "18")]
    protected override void OnSetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070B8 token=0x60070B8 RVA=0x21C8A90");
    }

    [Token(Token = "0x60070B9")]
    [Address(RVA = "0x21C8B80", Offset = "0x21C7580", VA = "0x1821C8B80")]
    public AudioBuiltinEQFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070B9 token=0x60070B9 RVA=0x21C8B80");
    }
}
