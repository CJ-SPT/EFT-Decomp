// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001288")]
public class TriggerSoundBankPlayer : MonoBehaviour
{
    [Token(Token = "0x2001289")]
    private struct PlayerPlayingData
    {
        [Token(Token = "0x40070CB")]
        [FieldOffset(Offset = "0x0")]
        public float NextPLayingTime;

        [Token(Token = "0x40070CC")]
        [FieldOffset(Offset = "0x4")]
        public Vector3 Position;
    }

    [Token(Token = "0x40070C1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioTriggerArea _audioTriggerArea;

    [Token(Token = "0x40070C2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private SoundBank _soundBank;

    [Token(Token = "0x40070C3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _volume;

    [Token(Token = "0x40070C4")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private int _rolloff;

    [Token(Token = "0x40070C5")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private EnvironmentType _environmentType;

    [Token(Token = "0x40070C6")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private BetterAudio.AudioSourceGroupType _groupType;

    [Token(Token = "0x40070C7")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AudioMixerGroup _mixerGroup;

    [Token(Token = "0x40070C8")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _cooldown;

    [Token(Token = "0x40070C9")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<int, PlayerPlayingData> _playersData;

    [Token(Token = "0x40070CA")]
    [FieldOffset(Offset = "0x58")]
    private readonly List<IPlayer> _currentPlayers;

    [Token(Token = "0x6007935")]
    [Address(RVA = "0x2254B10", Offset = "0x2253510", VA = "0x182254B10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007935 token=0x6007935 RVA=0x2254B10");
    }

    [Token(Token = "0x6007936")]
    [Address(RVA = "0x2254BB0", Offset = "0x22535B0", VA = "0x182254BB0")]
    private void TriggerEventHandler(object sender, AudioTriggerAreaEventArgs audioTriggerAreaEventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007936 token=0x6007936 RVA=0x2254BB0");
    }

    [Token(Token = "0x6007937")]
    [Address(RVA = "0x2254E70", Offset = "0x2253870", VA = "0x182254E70")]
    private void PlayerDeadOrUnspawnEventHandler(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007937 token=0x6007937 RVA=0x2254E70");
    }

    [Token(Token = "0x6007938")]
    [Address(RVA = "0x2254F90", Offset = "0x2253990", VA = "0x182254F90")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007938 token=0x6007938 RVA=0x2254F90");
    }

    [Token(Token = "0x6007939")]
    [Address(RVA = "0x2255380", Offset = "0x2253D80", VA = "0x182255380")]
    private void PlaySound(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007939 token=0x6007939 RVA=0x2255380");
    }

    [Token(Token = "0x600793A")]
    [Address(RVA = "0x2255680", Offset = "0x2254080", VA = "0x182255680")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600793A token=0x600793A RVA=0x2255680");
    }

    [Token(Token = "0x600793B")]
    [Address(RVA = "0x2255980", Offset = "0x2254380", VA = "0x182255980")]
    public TriggerSoundBankPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600793B token=0x600793B RVA=0x2255980");
    }
}
