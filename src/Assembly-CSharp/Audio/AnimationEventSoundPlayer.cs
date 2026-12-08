// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio;

[Token(Token = "0x200109E")]
[RequireComponent(typeof(GenericEventTranslator))]
public class AnimationEventSoundPlayer : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200109F")]
    private struct PlayConfig
    {
        [Token(Token = "0x40066C0")]
        [FieldOffset(Offset = "0x0")]
        public string ID;

        [Token(Token = "0x40066C1")]
        [FieldOffset(Offset = "0x8")]
        public AudioClip audioClip;

        [Token(Token = "0x40066C2")]
        [FieldOffset(Offset = "0x10")]
        [Range(0f, 1f)]
        public float volume;

        [Token(Token = "0x40066C3")]
        [FieldOffset(Offset = "0x14")]
        public BetterAudio.AudioSourceGroupType groupType;

        [Token(Token = "0x40066C4")]
        [FieldOffset(Offset = "0x18")]
        public int rollOff;

        [Token(Token = "0x40066C5")]
        [FieldOffset(Offset = "0x1C")]
        public float pitch;

        [Token(Token = "0x40066C6")]
        [FieldOffset(Offset = "0x20")]
        public bool spatialize;

        [Token(Token = "0x40066C7")]
        [FieldOffset(Offset = "0x24")]
        public EOcclusionTest occlusionTest;

        [Token(Token = "0x40066C8")]
        [FieldOffset(Offset = "0x28")]
        public AudioMixerGroup mixerGroup;

        [Token(Token = "0x40066C9")]
        [FieldOffset(Offset = "0x30")]
        public AnimationCurve spreadCurve;

        [Token(Token = "0x40066CA")]
        [FieldOffset(Offset = "0x38")]
        public bool enableHighPassFilter;
    }

    [Token(Token = "0x40066BC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private PlayConfig[] _soundsPool;

    [Token(Token = "0x40066BD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _soundOverrideTransform;

    [Token(Token = "0x40066BE")]
    [FieldOffset(Offset = "0x30")]
    private GenericEventTranslator _eventTranslator;

    [Token(Token = "0x40066BF")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<string, PlayConfig> _soundsPoolByID;

    [Token(Token = "0x6006E4D")]
    [Address(RVA = "0x21A5A20", Offset = "0x21A4420", VA = "0x1821A5A20")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E4D token=0x6006E4D RVA=0x21A5A20");
    }

    [Token(Token = "0x6006E4E")]
    [Address(RVA = "0x21A5D90", Offset = "0x21A4790", VA = "0x1821A5D90")]
    private void SoundPlayHandler(string soundName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E4E token=0x6006E4E RVA=0x21A5D90");
    }

    [Token(Token = "0x6006E4F")]
    [Address(RVA = "0x21A63E0", Offset = "0x21A4DE0", VA = "0x1821A63E0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E4F token=0x6006E4F RVA=0x21A63E0");
    }

    [Token(Token = "0x6006E50")]
    [Address(RVA = "0x21A65E0", Offset = "0x21A4FE0", VA = "0x1821A65E0")]
    public AnimationEventSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E50 token=0x6006E50 RVA=0x21A65E0");
    }
}
