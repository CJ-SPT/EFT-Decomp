// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.GameTriggers;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers;

[Token(Token = "0x2001585")]
public class HandlerAudioSourceMute : BaseTriggerHandler
{
    [Token(Token = "0x4008250")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<bool> m_OnMuteStateChanged;

    [Token(Token = "0x4008251")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _targetMuteState;

    [Token(Token = "0x4008252")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x14000163")]
    public event Action<bool> OnMuteStateChanged
    {
        [Token(Token = "0x6008B45")]
        [Address(RVA = "0x2425350", Offset = "0x2423D50", VA = "0x182425350")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B45 token=0x6008B45 RVA=0x2425350"); }
        [Token(Token = "0x6008B46")]
        [Address(RVA = "0x2425460", Offset = "0x2423E60", VA = "0x182425460")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B46 token=0x6008B46 RVA=0x2425460"); }
    }

    [Token(Token = "0x6008B47")]
    [Address(RVA = "0x2425570", Offset = "0x2423F70", VA = "0x182425570")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B47 token=0x6008B47 RVA=0x2425570");
    }

    [Token(Token = "0x6008B48")]
    [Address(RVA = "0x2425660", Offset = "0x2424060", VA = "0x182425660")]
    public void ApplyState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B48 token=0x6008B48 RVA=0x2425660");
    }

    [Token(Token = "0x6008B49")]
    [Address(RVA = "0x2425750", Offset = "0x2424150", VA = "0x182425750")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B49 token=0x6008B49 RVA=0x2425750");
    }

    [Token(Token = "0x6008B4A")]
    [Address(RVA = "0x2425800", Offset = "0x2424200", VA = "0x182425800")]
    private void OnTrigger(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B4A token=0x6008B4A RVA=0x2425800");
    }

    [Token(Token = "0x6008B4B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerAudioSourceMute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B4B token=0x6008B4B RVA=0x6C3700");
    }
}
