// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Data;

[Serializable]
[Token(Token = "0x20011F9")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/SoundBankWithSettings", fileName = "SoundBankWithSettings")]
public class SoundBankWithSettings : ScriptableObject
{
    [Token(Token = "0x4006E70")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<AudioClip> Clips;

    [Token(Token = "0x4006E71")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 5f)]
    public int Importance;

    [Token(Token = "0x4006E72")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 1f)]
    public float BaseVolume;

    [Token(Token = "0x4006E73")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 1000f)]
    public float Rolloff;

    [Token(Token = "0x4006E74")]
    [FieldOffset(Offset = "0x30")]
    private List<AudioClip> _excludedClips;

    [Token(Token = "0x4006E75")]
    [FieldOffset(Offset = "0x38")]
    private List<AudioClip> _includedClips;

    [Token(Token = "0x6007604")]
    [Address(RVA = "0x2227970", Offset = "0x2226370", VA = "0x182227970")]
    public bool TryGetRandomClip(out AudioClip clip, bool ignoreExcluded = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007604 token=0x6007604 RVA=0x2227970");
    }

    [Token(Token = "0x6007605")]
    [Address(RVA = "0x2227C10", Offset = "0x2226610", VA = "0x182227C10")]
    private AudioClip GetCommonRandomClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007605 token=0x6007605 RVA=0x2227C10");
    }

    [Token(Token = "0x6007606")]
    [Address(RVA = "0x2227CE0", Offset = "0x22266E0", VA = "0x182227CE0")]
    private AudioClip GetRandomClipWithExclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007606 token=0x6007606 RVA=0x2227CE0");
    }

    [Token(Token = "0x6007607")]
    [Address(RVA = "0x2227EB0", Offset = "0x22268B0", VA = "0x182227EB0")]
    private void ResetData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007607 token=0x6007607 RVA=0x2227EB0");
    }

    [Token(Token = "0x6007608")]
    [Address(RVA = "0x2227F50", Offset = "0x2226950", VA = "0x182227F50")]
    public SoundBankWithSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007608 token=0x6007608 RVA=0x2227F50");
    }
}
