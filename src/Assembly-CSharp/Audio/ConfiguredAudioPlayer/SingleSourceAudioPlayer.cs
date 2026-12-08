// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace Audio.ConfiguredAudioPlayer;

[Token(Token = "0x2001208")]
public sealed class SingleSourceAudioPlayer : IConfiguredAudioPlayer
{
    [Token(Token = "0x2001209")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4006EB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SingleSourceAudioPlayer _003C_003E4__this;

        [Token(Token = "0x4006EB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action onStopped;

        [Token(Token = "0x6007648")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007648 token=0x6007648 RVA=0x6C2000");
        }

        [Token(Token = "0x6007649")]
        [Address(RVA = "0x222CA00", Offset = "0x222B400", VA = "0x18222CA00")]
        internal void _003CStop_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007649 token=0x6007649 RVA=0x222CA00");
        }
    }

    [Token(Token = "0x200120A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4006EB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action onReleased;

        [Token(Token = "0x600764A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600764A token=0x600764A RVA=0x6C2000");
        }

        [Token(Token = "0x600764B")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        internal void _003CRelease_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600764B token=0x600764B RVA=0x8F63A0");
        }
    }

    [Token(Token = "0x4006EAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private EPlayerState _state;

    [Token(Token = "0x4006EAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private BetterSource _source;

    [Token(Token = "0x4006EAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private AudioClipConfig _prevClipConfig;

    [Token(Token = "0x4006EAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly BetterAudio _betterAudio;

    [Token(Token = "0x6007640")]
    [Address(RVA = "0x222BC50", Offset = "0x222A650", VA = "0x18222BC50")]
    public SingleSourceAudioPlayer(BetterAudio betterAudio, BetterAudio.AudioSourceGroupType groupType, AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007640 token=0x6007640 RVA=0x222BC50");
    }

    [Token(Token = "0x6007641")]
    [Address(RVA = "0x222BDA0", Offset = "0x222A7A0", VA = "0x18222BDA0")]
    private void ConfigureSource(AudioClipConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007641 token=0x6007641 RVA=0x222BDA0");
    }

    [Token(Token = "0x6007642")]
    [Address(RVA = "0x222BEC0", Offset = "0x222A8C0", VA = "0x18222BEC0", Slot = "4")]
    public void Play(AudioClipConfig config, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007642 token=0x6007642 RVA=0x222BEC0");
    }

    [Token(Token = "0x6007643")]
    [Address(RVA = "0x222C190", Offset = "0x222AB90", VA = "0x18222C190", Slot = "5")]
    public void Stop([Optional] [DefaultParameterValue(false)] bool allowFadeout, [Optional] Action onStopped)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007643 token=0x6007643 RVA=0x222C190");
    }

    [Token(Token = "0x6007644")]
    [Address(RVA = "0x222C400", Offset = "0x222AE00", VA = "0x18222C400")]
    private void OnStopComplete([Optional] Action onStopped)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007644 token=0x6007644 RVA=0x222C400");
    }

    [Token(Token = "0x6007645")]
    [Address(RVA = "0x222C4A0", Offset = "0x222AEA0", VA = "0x18222C4A0", Slot = "6")]
    public void Release([Optional] [DefaultParameterValue(false)] bool allowFadeout, [Optional] Action onReleased)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007645 token=0x6007645 RVA=0x222C4A0");
    }

    [Token(Token = "0x6007646")]
    [Address(RVA = "0x222C860", Offset = "0x222B260", VA = "0x18222C860")]
    private void ReleaseSource(BetterSource source, bool allowFadeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007646 token=0x6007646 RVA=0x222C860");
    }

    [Token(Token = "0x6007647")]
    [Address(RVA = "0x222C9F0", Offset = "0x222B3F0", VA = "0x18222C9F0")]
    [CompilerGenerated]
    private void _003CPlay_003Eb__6_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007647 token=0x6007647 RVA=0x222C9F0");
    }
}
