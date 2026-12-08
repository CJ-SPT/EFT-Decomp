// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001258")]
public class CustomShakeFromAudioPlayerEventsProvider : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001259")]
    private class AudioShakeSettings
    {
        [Token(Token = "0x4006FC1")]
        [FieldOffset(Offset = "0x10")]
        public BaseAmbientSoundPlayer audioPlayer;

        [Token(Token = "0x4006FC2")]
        [FieldOffset(Offset = "0x18")]
        public float maxReactionDistance;

        [Token(Token = "0x4006FC3")]
        [FieldOffset(Offset = "0x1C")]
        public float exponentValue;

        [Token(Token = "0x4006FC4")]
        [FieldOffset(Offset = "0x20")]
        public CustomExplosionShakeSettings explosionShakeSettings;

        [Token(Token = "0x6007840")]
        [Address(RVA = "0x2243C10", Offset = "0x2242610", VA = "0x182243C10")]
        public AudioShakeSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007840 token=0x6007840 RVA=0x2243C10");
        }
    }

    [Token(Token = "0x200125A")]
    private class AudioPlayerShakeHandler
    {
        [Token(Token = "0x4006FC5")]
        [FieldOffset(Offset = "0x10")]
        private readonly AudioShakeSettings _audioShakeSettings;

        [Token(Token = "0x4006FC6")]
        [FieldOffset(Offset = "0x18")]
        private readonly BaseAmbientSoundPlayer _audioPlayer;

        [Token(Token = "0x6007841")]
        [Address(RVA = "0x2243CC0", Offset = "0x22426C0", VA = "0x182243CC0")]
        public AudioPlayerShakeHandler(AudioShakeSettings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007841 token=0x6007841 RVA=0x2243CC0");
        }

        [Token(Token = "0x6007842")]
        [Address(RVA = "0x2243DA0", Offset = "0x22427A0", VA = "0x182243DA0")]
        public void Subscribe()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007842 token=0x6007842 RVA=0x2243DA0");
        }

        [Token(Token = "0x6007843")]
        [Address(RVA = "0x2243EE0", Offset = "0x22428E0", VA = "0x182243EE0")]
        public void Unsubscribe()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007843 token=0x6007843 RVA=0x2243EE0");
        }

        [Token(Token = "0x6007844")]
        [Address(RVA = "0x2244020", Offset = "0x2242A20", VA = "0x182244020")]
        private void SoundPlayHandler()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007844 token=0x6007844 RVA=0x2244020");
        }
    }

    [Token(Token = "0x4006FBF")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioShakeSettings[] _playSettings;

    [Token(Token = "0x4006FC0")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<AudioPlayerShakeHandler> _handlers;

    [Token(Token = "0x600783D")]
    [Address(RVA = "0x2243850", Offset = "0x2242250", VA = "0x182243850")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600783D token=0x600783D RVA=0x2243850");
    }

    [Token(Token = "0x600783E")]
    [Address(RVA = "0x2243960", Offset = "0x2242360", VA = "0x182243960")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600783E token=0x600783E RVA=0x2243960");
    }

    [Token(Token = "0x600783F")]
    [Address(RVA = "0x2243B10", Offset = "0x2242510", VA = "0x182243B10")]
    public CustomShakeFromAudioPlayerEventsProvider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600783F token=0x600783F RVA=0x2243B10");
    }
}
