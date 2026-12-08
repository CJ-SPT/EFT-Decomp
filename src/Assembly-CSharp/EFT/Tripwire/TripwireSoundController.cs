// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Tripwire;

[Token(Token = "0x200246A")]
public class TripwireSoundController : ITripwireSoundController, IDisposable
{
    [Token(Token = "0x400CE57")]
    private const float SURFACE_CHECK_RAYCAST_OFFSET = 1f;

    [Token(Token = "0x400CE58")]
    private const float RELEASE_SOURCE_DELAY_OFFSET = 0.5f;

    [Token(Token = "0x400CE59")]
    [FieldOffset(Offset = "0x10")]
    private readonly TripwireSoundStorageSO _soundStorage;

    [Token(Token = "0x400CE5A")]
    [FieldOffset(Offset = "0x18")]
    private readonly bool _isFirstPerson;

    [Token(Token = "0x400CE5B")]
    [FieldOffset(Offset = "0x1C")]
    private BaseBallistic.ESurfaceSound _plantSurface;

    [Token(Token = "0x600E5E5")]
    [Address(RVA = "0xCCC610", Offset = "0xCCB010", VA = "0x180CCC610")]
    public TripwireSoundController(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5E5 token=0x600E5E5 RVA=0xCCC610");
    }

    [Token(Token = "0x600E5E6")]
    [Address(RVA = "0xCCC7B0", Offset = "0xCCB1B0", VA = "0x180CCC7B0", Slot = "4")]
    public void PlayPlantSound(Vector3 startPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5E6 token=0x600E5E6 RVA=0xCCC7B0");
    }

    [Token(Token = "0x600E5E7")]
    [Address(RVA = "0xCCCB40", Offset = "0xCCB540", VA = "0x180CCCB40", Slot = "5")]
    public void PlayPinSound(Vector3 grenadePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5E7 token=0x600E5E7 RVA=0xCCCB40");
    }

    [Token(Token = "0x600E5E8")]
    [Address(RVA = "0xCCCB90", Offset = "0xCCB590", VA = "0x180CCCB90", Slot = "6")]
    public void PlayFuzeSound(Vector3 grenadePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5E8 token=0x600E5E8 RVA=0xCCCB90");
    }

    [Token(Token = "0x600E5E9")]
    [Address(RVA = "0xCCCBF0", Offset = "0xCCB5F0", VA = "0x180CCCBF0", Slot = "7")]
    public void PlayCollisionSound(Vector3 grenadePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5E9 token=0x600E5E9 RVA=0xCCCBF0");
    }

    [Token(Token = "0x600E5EA")]
    [Address(RVA = "0xCCCC40", Offset = "0xCCB640", VA = "0x180CCCC40")]
    private void PlayAtPoint(IAudioClipContainer clipContainer, Vector3 position, bool spatialize = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5EA token=0x600E5EA RVA=0xCCCC40");
    }

    [Token(Token = "0x600E5EB")]
    [Address(RVA = "0xCCCEA0", Offset = "0xCCB8A0", VA = "0x180CCCEA0")]
    private void PlayAtPointWithDelay(IAudioClipContainer clipContainer, Vector3 position, float delay, bool spatialize = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5EB token=0x600E5EB RVA=0xCCCEA0");
    }

    [Token(Token = "0x600E5EC")]
    [Address(RVA = "0xCCD1A0", Offset = "0xCCBBA0", VA = "0x180CCD1A0")]
    private EOcclusionTest GetOcclusionTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5EC token=0x600E5EC RVA=0xCCD1A0");
    }

    [Token(Token = "0x600E5ED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5ED token=0x600E5ED RVA=0x6C2000");
    }

    [Token(Token = "0x600E5EE")]
    [Address(RVA = "0xCCD1B0", Offset = "0xCCBBB0", VA = "0x180CCD1B0", Slot = "1")]
    ~TripwireSoundController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5EE token=0x600E5EE RVA=0xCCD1B0");
    }
}
