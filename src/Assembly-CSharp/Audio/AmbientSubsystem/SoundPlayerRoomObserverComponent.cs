// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001243")]
[RequireComponent(typeof(BaseAmbientSoundPlayer))]
public class SoundPlayerRoomObserverComponent : MonoBehaviour
{
    [Token(Token = "0x4006F8A")]
    private const int INVALID_ROOM_ID = -1;

    [Token(Token = "0x4006F8B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<SpatialAudioRoom> _observedRooms;

    [Token(Token = "0x4006F8C")]
    [FieldOffset(Offset = "0x28")]
    private ISoundPlayer _observerPlayer;

    [Token(Token = "0x4006F8D")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<int> _observedRoomsID;

    [Token(Token = "0x4006F8E")]
    [FieldOffset(Offset = "0x38")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4006F8F")]
    [FieldOffset(Offset = "0x40")]
    private int _lastPlayerRoomID;

    [Token(Token = "0x4006F90")]
    [FieldOffset(Offset = "0x44")]
    private bool _lastIsRoomValid;

    [Token(Token = "0x4006F91")]
    [FieldOffset(Offset = "0x45")]
    private bool _isFirstValidation;

    [Token(Token = "0x60077CA")]
    [Address(RVA = "0x223F8F0", Offset = "0x223E2F0", VA = "0x18223F8F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077CA token=0x60077CA RVA=0x223F8F0");
    }

    [Token(Token = "0x60077CB")]
    [Address(RVA = "0x223F990", Offset = "0x223E390", VA = "0x18223F990")]
    private void ValidateRoomsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077CB token=0x60077CB RVA=0x223F990");
    }

    [Token(Token = "0x60077CC")]
    [Address(RVA = "0x223FB70", Offset = "0x223E570", VA = "0x18223FB70")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077CC token=0x60077CC RVA=0x223FB70");
    }

    [Token(Token = "0x60077CD")]
    [Address(RVA = "0x223FDE0", Offset = "0x223E7E0", VA = "0x18223FDE0")]
    private void OnStartPlay(AmbientAudioSystemInitializedEvent ambientAudioSystemInitializedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077CD token=0x60077CD RVA=0x223FDE0");
    }

    [Token(Token = "0x60077CE")]
    [Address(RVA = "0x223FDF0", Offset = "0x223E7F0", VA = "0x18223FDF0")]
    private void OnMyPlayerRoomChanged(MyPlayerRoomChangedEvent changedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077CE token=0x60077CE RVA=0x223FDF0");
    }

    [Token(Token = "0x60077CF")]
    [Address(RVA = "0x223FE30", Offset = "0x223E830", VA = "0x18223FE30")]
    private void ValidatePlayer(int roomID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077CF token=0x60077CF RVA=0x223FE30");
    }

    [Token(Token = "0x60077D0")]
    [Address(RVA = "0x14884B0", Offset = "0x1486EB0", VA = "0x1814884B0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077D0 token=0x60077D0 RVA=0x14884B0");
    }

    [Token(Token = "0x60077D1")]
    [Address(RVA = "0x223FEE0", Offset = "0x223E8E0", VA = "0x18223FEE0")]
    public SoundPlayerRoomObserverComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077D1 token=0x60077D1 RVA=0x223FEE0");
    }
}
