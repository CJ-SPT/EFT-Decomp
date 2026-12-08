// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using NPC;
using UnityEngine;

namespace EFT.NPC;

[Token(Token = "0x20022FB")]
public class NPCAdditionalSoundPlayer : NPCSoundPlayerBase
{
    [Serializable]
    [Token(Token = "0x20022FC")]
    public struct AudioClipWithID
    {
        [Token(Token = "0x400C894")]
        [FieldOffset(Offset = "0x0")]
        public string ID;

        [Token(Token = "0x400C895")]
        [FieldOffset(Offset = "0x8")]
        public AudioClip clip;
    }

    [Token(Token = "0x400C891")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<AudioClipWithID> _clips;

    [Token(Token = "0x400C892")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x400C893")]
    [FieldOffset(Offset = "0x40")]
    private Dictionary<string, AudioClip> _clipsByID;

    [Token(Token = "0x600DFAF")]
    [Address(RVA = "0xC637D0", Offset = "0xC621D0", VA = "0x180C637D0", Slot = "4")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFAF token=0x600DFAF RVA=0xC637D0");
    }

    [Token(Token = "0x600DFB0")]
    [Address(RVA = "0xC63990", Offset = "0xC62390", VA = "0x180C63990", Slot = "5")]
    protected override void OnNeedToPlaySomeSound(string soundID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB0 token=0x600DFB0 RVA=0xC63990");
    }

    [Token(Token = "0x600DFB1")]
    [Address(RVA = "0xC63C60", Offset = "0xC62660", VA = "0x180C63C60")]
    public NPCAdditionalSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB1 token=0x600DFB1 RVA=0xC63C60");
    }
}
