// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001264")]
public class RoomToneController : IDisposable
{
    [Token(Token = "0x4006FF3")]
    private const int INVALID_CLIP_HASH = -1;

    [Token(Token = "0x4006FF4")]
    [FieldOffset(Offset = "0x10")]
    private bool _isPlayerIndoorPrev;

    [Token(Token = "0x4006FF5")]
    [FieldOffset(Offset = "0x18")]
    private ISpatialAudioRoom _prevEnteredRoom;

    [Token(Token = "0x4006FF6")]
    [FieldOffset(Offset = "0x20")]
    private int _lastIndoorClipHash;

    [Token(Token = "0x4006FF7")]
    [FieldOffset(Offset = "0x28")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x6007867")]
    [Address(RVA = "0x22464D0", Offset = "0x2244ED0", VA = "0x1822464D0")]
    public RoomToneController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007867 token=0x6007867 RVA=0x22464D0");
    }

    [Token(Token = "0x6007868")]
    [Address(RVA = "0x2246850", Offset = "0x2245250", VA = "0x182246850")]
    private void OnPlayerRoomChanged(MyPlayerRoomChangedEvent roomChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007868 token=0x6007868 RVA=0x2246850");
    }

    [Token(Token = "0x6007869")]
    [Address(RVA = "0x2246870", Offset = "0x2245270", VA = "0x182246870")]
    private void ChangeRoomTone(ISpatialAudioRoom newRoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007869 token=0x6007869 RVA=0x2246870");
    }

    [Token(Token = "0x600786A")]
    [Address(RVA = "0x2246B80", Offset = "0x2245580", VA = "0x182246B80")]
    private void TryStopPrevRoomToneSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600786A token=0x600786A RVA=0x2246B80");
    }

    [Token(Token = "0x600786B")]
    [Address(RVA = "0x2246BE0", Offset = "0x22455E0", VA = "0x182246BE0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600786B token=0x600786B RVA=0x2246BE0");
    }

    [Token(Token = "0x600786C")]
    [Address(RVA = "0x2246D10", Offset = "0x2245710", VA = "0x182246D10")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600786C token=0x600786C RVA=0x2246D10");
    }
}
