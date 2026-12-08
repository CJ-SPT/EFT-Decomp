// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001244")]
public class EventLoopPlayer : BaseLoopAmbientSoundPlayer, IEventSoundContentChanger
{
    [Token(Token = "0x4006F92")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    [HideInInspector]
    private EventAudioClipChanger.EventAudioClips _soundClips;

    [Token(Token = "0x4006F93")]
    [FieldOffset(Offset = "0xF8")]
    private AudioClip _currentClip;

    [Token(Token = "0x4006F94")]
    [FieldOffset(Offset = "0x100")]
    private bool _eventInitialized;

    [Token(Token = "0x60077D2")]
    [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0", Slot = "21")]
    protected override AudioClip GetClip()
    {
        // Reimplemented token=0x060077D2 nativeRVA=0x722FA0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._currentClip;
    }

    [Token(Token = "0x60077D3")]
    [Address(RVA = "0x223FFE0", Offset = "0x223E9E0", VA = "0x18223FFE0", Slot = "29")]
    protected override bool CanPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077D3 token=0x60077D3 RVA=0x223FFE0");
    }

    [Token(Token = "0x60077D4")]
    [Address(RVA = "0x2240000", Offset = "0x223EA00", VA = "0x182240000", Slot = "34")]
    public void ChangeSoundContent(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077D4 token=0x60077D4 RVA=0x2240000");
    }

    [Token(Token = "0x60077D5")]
    [Address(RVA = "0x223CB20", Offset = "0x223B520", VA = "0x18223CB20")]
    public EventLoopPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077D5 token=0x60077D5 RVA=0x223CB20");
    }
}
