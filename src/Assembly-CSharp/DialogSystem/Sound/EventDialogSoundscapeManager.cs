// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.ConfiguredAudioPlayer;
using EFT.Dialogs;
using Il2CppDummyDll;

namespace DialogSystem.Sound;

[Token(Token = "0x200103B")]
public class EventDialogSoundscapeManager : IDialogSoundscapeManager
{
    [Token(Token = "0x200103C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x40064E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int remaining;

        [Token(Token = "0x40064E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action onCompleted;

        [Token(Token = "0x6006C63")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C63 token=0x6006C63 RVA=0x6C2000");
        }

        [Token(Token = "0x6006C64")]
        [Address(RVA = "0x2183CB0", Offset = "0x21826B0", VA = "0x182183CB0")]
        internal void _003CRelease_003Eg__Notify_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C64 token=0x6006C64 RVA=0x2183CB0");
        }
    }

    [Token(Token = "0x40064D9")]
    private const string TYPE_WRITER_SOUND_NAME = "targrad_quill";

    [Token(Token = "0x40064DA")]
    private const string QUIT_GAME_SOUND_NAME = "targrad_quit_game";

    [Token(Token = "0x40064DB")]
    private const string START_GAME_SOUND_NAME = "targrad_start_game";

    [Token(Token = "0x40064DC")]
    private const float LOWPASS_HIDEOUT_TRANSITION_TIME = 2f;

    [Token(Token = "0x40064DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly MediaAnimationController _animationController;

    [Token(Token = "0x40064DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly ClientDialogController _dialogController;

    [Token(Token = "0x40064DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly AudioClipConfigDictionary _clipData;

    [Token(Token = "0x40064E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly IConfiguredAudioPlayer _musicPlayer;

    [Token(Token = "0x40064E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly IConfiguredAudioPlayer _soundPlayer;

    [Token(Token = "0x40064E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly IConfiguredAudioPlayer _typeWriterPlayer;

    [Token(Token = "0x40064E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly IConfiguredAudioPlayer _sfxPlayer;

    [Token(Token = "0x40064E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly List<IConfiguredAudioPlayer> _players;

    [Token(Token = "0x40064E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private CompositeDisposable _disposables;

    [Token(Token = "0x6006C53")]
    [Address(RVA = "0x2182090", Offset = "0x2180A90", VA = "0x182182090")]
    public EventDialogSoundscapeManager(
        MediaAnimationController animationController,
        ClientDialogController dialogController,
        AudioClipConfigDictionary clipData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C53 token=0x6006C53 RVA=0x2182090");
    }

    [Token(Token = "0x6006C54")]
    [Address(RVA = "0x2182700", Offset = "0x2181100", VA = "0x182182700", Slot = "4")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C54 token=0x6006C54 RVA=0x2182700");
    }

    [Token(Token = "0x6006C55")]
    [Address(RVA = "0x2182FC0", Offset = "0x21819C0", VA = "0x182182FC0")]
    private void MusicChangeHandler(string musicName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C55 token=0x6006C55 RVA=0x2182FC0");
    }

    [Token(Token = "0x6006C56")]
    [Address(RVA = "0x2182FD0", Offset = "0x21819D0", VA = "0x182182FD0")]
    private void SoundChangeHandler(string musicName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C56 token=0x6006C56 RVA=0x2182FD0");
    }

    [Token(Token = "0x6006C57")]
    [Address(RVA = "0x2182FE0", Offset = "0x21819E0", VA = "0x182182FE0")]
    private void PlayTypeWriterSound(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C57 token=0x6006C57 RVA=0x2182FE0");
    }

    [Token(Token = "0x6006C58")]
    [Address(RVA = "0x2183030", Offset = "0x2181A30", VA = "0x182183030")]
    private void StopTypeWriterSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C58 token=0x6006C58 RVA=0x2183030");
    }

    [Token(Token = "0x6006C59")]
    [Address(RVA = "0x2183090", Offset = "0x2181A90", VA = "0x182183090")]
    private void ActionFinishedHandler(DialogAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C59 token=0x6006C59 RVA=0x2183090");
    }

    [Token(Token = "0x6006C5A")]
    [Address(RVA = "0x2183110", Offset = "0x2181B10", VA = "0x182183110")]
    private void PlaySFX(string soundName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C5A token=0x6006C5A RVA=0x2183110");
    }

    [Token(Token = "0x6006C5B")]
    [Address(RVA = "0x2183120", Offset = "0x2181B20", VA = "0x182183120", Slot = "5")]
    public void Release([Optional] [DefaultParameterValue(false)] bool allowFadeOut, [Optional] Action onCompleted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C5B token=0x6006C5B RVA=0x2183120");
    }

    [Token(Token = "0x6006C5C")]
    [Address(RVA = "0x2183540", Offset = "0x2181F40", VA = "0x182183540")]
    private void TryPlay(IConfiguredAudioPlayer player, string soundName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C5C token=0x6006C5C RVA=0x2183540");
    }

    [Token(Token = "0x6006C5D")]
    [Address(RVA = "0x2183690", Offset = "0x2182090", VA = "0x182183690")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C5D token=0x6006C5D RVA=0x2183690");
    }

    [Token(Token = "0x6006C5E")]
    [Address(RVA = "0x2183800", Offset = "0x2182200", VA = "0x182183800")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__14_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C5E token=0x6006C5E RVA=0x2183800");
    }

    [Token(Token = "0x6006C5F")]
    [Address(RVA = "0x2183970", Offset = "0x2182370", VA = "0x182183970")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__14_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C5F token=0x6006C5F RVA=0x2183970");
    }

    [Token(Token = "0x6006C60")]
    [Address(RVA = "0x2183A10", Offset = "0x2182410", VA = "0x182183A10")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__14_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C60 token=0x6006C60 RVA=0x2183A10");
    }

    [Token(Token = "0x6006C61")]
    [Address(RVA = "0x2183B70", Offset = "0x2182570", VA = "0x182183B70")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__14_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C61 token=0x6006C61 RVA=0x2183B70");
    }

    [Token(Token = "0x6006C62")]
    [Address(RVA = "0x2183C10", Offset = "0x2182610", VA = "0x182183C10")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__14_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C62 token=0x6006C62 RVA=0x2183C10");
    }
}
