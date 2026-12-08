// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.ConfiguredAudioPlayer;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace NPC;

[Token(Token = "0x200100F")]
public class NPCCrossfadeAnimationSoundPlayer : NPCSoundPlayerBase
{
    [Token(Token = "0x4006409")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioClipConfigDictionary _audioConfigDictionary;

    [Token(Token = "0x400640A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioMixerGroup _mixerGroup;

    [Token(Token = "0x400640B")]
    [FieldOffset(Offset = "0x40")]
    private CrossfadeUnityAudioPlayer _audioPlayer;

    [Token(Token = "0x6006BBC")]
    [Address(RVA = "0x2176400", Offset = "0x2174E00", VA = "0x182176400", Slot = "4")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BBC token=0x6006BBC RVA=0x2176400");
    }

    [Token(Token = "0x6006BBD")]
    [Address(RVA = "0x21764D0", Offset = "0x2174ED0", VA = "0x1821764D0", Slot = "5")]
    protected override void OnNeedToPlaySomeSound(string soundID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BBD token=0x6006BBD RVA=0x21764D0");
    }

    [Token(Token = "0x6006BBE")]
    [Address(RVA = "0x21765B0", Offset = "0x2174FB0", VA = "0x1821765B0", Slot = "6")]
    protected override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BBE token=0x6006BBE RVA=0x21765B0");
    }

    [Token(Token = "0x6006BBF")]
    [Address(RVA = "0x2176630", Offset = "0x2175030", VA = "0x182176630")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BBF token=0x6006BBF RVA=0x2176630");
    }

    [Token(Token = "0x6006BC0")]
    [Address(RVA = "0x21767C0", Offset = "0x21751C0", VA = "0x1821767C0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC0 token=0x6006BC0 RVA=0x21767C0");
    }

    [Token(Token = "0x6006BC1")]
    [Address(RVA = "0x2176840", Offset = "0x2175240", VA = "0x182176840")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC1 token=0x6006BC1 RVA=0x2176840");
    }

    [Token(Token = "0x6006BC2")]
    [Address(RVA = "0x21768C0", Offset = "0x21752C0", VA = "0x1821768C0")]
    private void SequencePlayerStateChanged(bool isPlaying)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC2 token=0x6006BC2 RVA=0x21768C0");
    }

    [Token(Token = "0x6006BC3")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NPCCrossfadeAnimationSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC3 token=0x6006BC3 RVA=0x6C3700");
    }
}
