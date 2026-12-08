// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.ConfiguredAudioPlayer;

[Token(Token = "0x200120B")]
public sealed class UiAudioSourcePool
{
    [Token(Token = "0x200120C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4006EB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UiAudioSourcePool _003C_003E4__this;

        [Token(Token = "0x4006EB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AudioSource source;

        [Token(Token = "0x4006EB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action onReturned;

        [Token(Token = "0x6007654")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007654 token=0x6007654 RVA=0x6C2000");
        }

        [Token(Token = "0x6007655")]
        [Address(RVA = "0x222DE20", Offset = "0x222C820", VA = "0x18222DE20")]
        internal void _003CStopAndReturn_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007655 token=0x6007655 RVA=0x222DE20");
        }
    }

    [Token(Token = "0x4006EB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly GameObject _owner;

    [Token(Token = "0x4006EB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly AudioMixerGroup _mixerGroup;

    [Token(Token = "0x4006EB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<AudioSource> _availableSources;

    [Token(Token = "0x4006EB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly HashSet<AudioSource> _ownedSources;

    [Token(Token = "0x600764C")]
    [Address(RVA = "0x222CAB0", Offset = "0x222B4B0", VA = "0x18222CAB0")]
    public UiAudioSourcePool(GameObject owner, AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600764C token=0x600764C RVA=0x222CAB0");
    }

    [Token(Token = "0x600764D")]
    [Address(RVA = "0x222CCD0", Offset = "0x222B6D0", VA = "0x18222CCD0")]
    public AudioSource Rent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600764D token=0x600764D RVA=0x222CCD0");
    }

    [Token(Token = "0x600764E")]
    [Address(RVA = "0x222CFB0", Offset = "0x222B9B0", VA = "0x18222CFB0")]
    public void StopAndReturn(AudioSource source, [Optional] [DefaultParameterValue(0f)] float fadeOutTime, [Optional] Action onReturned)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600764E token=0x600764E RVA=0x222CFB0");
    }

    [Token(Token = "0x600764F")]
    [Address(RVA = "0x222D400", Offset = "0x222BE00", VA = "0x18222D400")]
    public void Return(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600764F token=0x600764F RVA=0x222D400");
    }

    [Token(Token = "0x6007650")]
    [Address(RVA = "0x222D640", Offset = "0x222C040", VA = "0x18222D640")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007650 token=0x6007650 RVA=0x222D640");
    }

    [Token(Token = "0x6007651")]
    [Address(RVA = "0x222D960", Offset = "0x222C360", VA = "0x18222D960")]
    private AudioSource CreateSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007651 token=0x6007651 RVA=0x222D960");
    }

    [Token(Token = "0x6007652")]
    [Address(RVA = "0x222DA10", Offset = "0x222C410", VA = "0x18222DA10")]
    private void PrepareForRent(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007652 token=0x6007652 RVA=0x222DA10");
    }

    [Token(Token = "0x6007653")]
    [Address(RVA = "0x222DC70", Offset = "0x222C670", VA = "0x18222DC70")]
    private void ResetSource(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007653 token=0x6007653 RVA=0x222DC70");
    }
}
