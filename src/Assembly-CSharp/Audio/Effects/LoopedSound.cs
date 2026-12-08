// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Token(Token = "0x200112A")]
public sealed class LoopedSound
{
    [Token(Token = "0x200112B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400692B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public LoopedSound _003C_003E4__this;

        [Token(Token = "0x400692C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AudioHandle handle;

        [Token(Token = "0x400692D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action onStopped;

        [Token(Token = "0x600710A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600710A token=0x600710A RVA=0x6C2000");
        }

        [Token(Token = "0x600710B")]
        [Address(RVA = "0x21CC3D0", Offset = "0x21CADD0", VA = "0x1821CC3D0")]
        internal void _003CStop_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600710B token=0x600710B RVA=0x21CC3D0");
        }
    }

    [Token(Token = "0x400692A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private AudioHandle _handle;

    [Token(Token = "0x17001117")]
    public bool IsPlaying
    {
        [Token(Token = "0x6007103")]
        [Address(RVA = "0x21CBC60", Offset = "0x21CA660", VA = "0x1821CBC60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007103 token=0x6007103 RVA=0x21CBC60"); }
    }

    [Token(Token = "0x6007104")]
    [Address(RVA = "0x21CBC70", Offset = "0x21CA670", VA = "0x1821CBC70")]
    public void Play(AudioClip clip, float volume, float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007104 token=0x6007104 RVA=0x21CBC70");
    }

    [Token(Token = "0x6007105")]
    [Address(RVA = "0x21CBEC0", Offset = "0x21CA8C0", VA = "0x1821CBEC0")]
    public void SetVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007105 token=0x6007105 RVA=0x21CBEC0");
    }

    [Token(Token = "0x6007106")]
    [Address(RVA = "0x21CBF10", Offset = "0x21CA910", VA = "0x1821CBF10")]
    public void SetPitch(float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007106 token=0x6007106 RVA=0x21CBF10");
    }

    [Token(Token = "0x6007107")]
    [Address(RVA = "0x21CBF60", Offset = "0x21CA960", VA = "0x1821CBF60")]
    public void Stop(float fadeOutTime, [Optional] Action onStopped)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007107 token=0x6007107 RVA=0x21CBF60");
    }

    [Token(Token = "0x6007108")]
    [Address(RVA = "0x21CC1B0", Offset = "0x21CABB0", VA = "0x1821CC1B0")]
    private void Finish(AudioHandle handle, Action onStopped)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007108 token=0x6007108 RVA=0x21CC1B0");
    }

    [Token(Token = "0x6007109")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoopedSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007109 token=0x6007109 RVA=0x6C2000");
    }
}
