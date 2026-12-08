// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Tripwire;

[Token(Token = "0x2002468")]
public class PlayerTripwireInteractionSoundController : ISoundInteractionController, IDisposable
{
    [Token(Token = "0x400CE51")]
    private const float CHECK_DISTANCE_MULTIPLIER = 2f;

    [Token(Token = "0x400CE52")]
    [FieldOffset(Offset = "0x10")]
    private readonly bool _isFirstPerson;

    [Token(Token = "0x400CE53")]
    [FieldOffset(Offset = "0x18")]
    private readonly IPlayer _player;

    [Token(Token = "0x400CE54")]
    [FieldOffset(Offset = "0x20")]
    private readonly BetterAudio _betterAudio;

    [Token(Token = "0x400CE55")]
    [FieldOffset(Offset = "0x28")]
    private readonly TripwireSoundStorageSO _soundStorage;

    [Token(Token = "0x400CE56")]
    [FieldOffset(Offset = "0x30")]
    private BetterSource _source;

    [Token(Token = "0x600E5DC")]
    [Address(RVA = "0xCCB930", Offset = "0xCCA330", VA = "0x180CCB930")]
    public PlayerTripwireInteractionSoundController(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5DC token=0x600E5DC RVA=0xCCB930");
    }

    [Token(Token = "0x600E5DD")]
    [Address(RVA = "0xCCBB30", Offset = "0xCCA530", VA = "0x180CCBB30", Slot = "4")]
    public void PlayInteractionSound(bool hasSpecialItem = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5DD token=0x600E5DD RVA=0xCCBB30");
    }

    [Token(Token = "0x600E5DE")]
    [Address(RVA = "0xCCBEC0", Offset = "0xCCA8C0", VA = "0x180CCBEC0", Slot = "5")]
    public void StopInteractionSound(bool interactionSuccess, bool hasSpecialItem = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5DE token=0x600E5DE RVA=0xCCBEC0");
    }

    [Token(Token = "0x600E5DF")]
    [Address(RVA = "0xCCC270", Offset = "0xCCAC70", VA = "0x180CCC270")]
    private void StopLoopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5DF token=0x600E5DF RVA=0xCCC270");
    }

    [Token(Token = "0x600E5E0")]
    [Address(RVA = "0xCCC3A0", Offset = "0xCCADA0", VA = "0x180CCC3A0")]
    private void ReleaseSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5E0 token=0x600E5E0 RVA=0xCCC3A0");
    }

    [Token(Token = "0x600E5E1")]
    [Address(RVA = "0xCCC540", Offset = "0xCCAF40", VA = "0x180CCC540")]
    private bool IsInRange(Vector3 position, float maxDistance, float mult = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5E1 token=0x600E5E1 RVA=0xCCC540");
    }

    [Token(Token = "0x600E5E2")]
    [Address(RVA = "0xCCC5F0", Offset = "0xCCAFF0", VA = "0x180CCC5F0", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5E2 token=0x600E5E2 RVA=0xCCC5F0");
    }
}
