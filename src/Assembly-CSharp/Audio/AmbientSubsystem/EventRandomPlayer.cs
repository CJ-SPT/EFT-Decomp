// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001245")]
public class EventRandomPlayer : BaseRandomAmbientSoundPlayer, IEventSoundContentChanger
{
    [Token(Token = "0x4006F95")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private EventSoundBankChanger.EventSoundBanks _soundBanks;

    [Token(Token = "0x4006F96")]
    [FieldOffset(Offset = "0x128")]
    private bool _eventInitialized;

    [Token(Token = "0x4006F97")]
    [FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private SoundBank CurrentBank__BackingField;

    [Token(Token = "0x17001230")]
    protected override SoundBank CurrentBank
    {
        [Token(Token = "0x60077D6")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060077D6 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentBank__BackingField;
        }
        [Token(Token = "0x60077D7")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0", Slot = "36")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077D7 token=0x60077D7 RVA=0x7232A0"); }
    }

    [Token(Token = "0x60077D8")]
    [Address(RVA = "0x2240230", Offset = "0x223EC30", VA = "0x182240230", Slot = "39")]
    public void ChangeSoundContent(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077D8 token=0x60077D8 RVA=0x2240230");
    }

    [Token(Token = "0x60077D9")]
    [Address(RVA = "0x22403E0", Offset = "0x223EDE0", VA = "0x1822403E0", Slot = "29")]
    protected override bool CanPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077D9 token=0x60077D9 RVA=0x22403E0");
    }

    [Token(Token = "0x60077DA")]
    [Address(RVA = "0x2238080", Offset = "0x2236A80", VA = "0x182238080")]
    public EventRandomPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077DA token=0x60077DA RVA=0x2238080");
    }
}
