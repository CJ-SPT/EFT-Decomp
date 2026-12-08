// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AuxiliaryAudioUtils;

[Token(Token = "0x2001214")]
[RequireComponent(typeof(AudioSource))]
public class AudioLocalizedSimplePlayer : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001215")]
    private struct LocalizedClip
    {
        [Token(Token = "0x4006EDE")]
        [FieldOffset(Offset = "0x0")]
        public string language;

        [Token(Token = "0x4006EDF")]
        [FieldOffset(Offset = "0x8")]
        public AudioClip clip;
    }

    [Token(Token = "0x4006EDA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _playOnAwake;

    [Token(Token = "0x4006EDB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSource _source;

    [Token(Token = "0x4006EDC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private LocalizedClip[] _localizedClips;

    [Token(Token = "0x4006EDD")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioClip _defaultClip;

    [Token(Token = "0x6007674")]
    [Address(RVA = "0x222EBC0", Offset = "0x222D5C0", VA = "0x18222EBC0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007674 token=0x6007674 RVA=0x222EBC0");
    }

    [Token(Token = "0x6007675")]
    [Address(RVA = "0x222EDB0", Offset = "0x222D7B0", VA = "0x18222EDB0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007675 token=0x6007675 RVA=0x222EDB0");
    }

    [Token(Token = "0x6007676")]
    [Address(RVA = "0x222EDC0", Offset = "0x222D7C0", VA = "0x18222EDC0")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007676 token=0x6007676 RVA=0x222EDC0");
    }

    [Token(Token = "0x6007677")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AudioLocalizedSimplePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007677 token=0x6007677 RVA=0x6C3700");
    }
}
