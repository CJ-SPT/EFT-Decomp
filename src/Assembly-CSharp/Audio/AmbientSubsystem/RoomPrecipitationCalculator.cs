// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001279")]
public class RoomPrecipitationCalculator : IDisposable
{
    [Token(Token = "0x4007097")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _listenerTransform;

    [Token(Token = "0x4007098")]
    [FieldOffset(Offset = "0x18")]
    private Bounds _roomBounds;

    [Token(Token = "0x4007099")]
    [FieldOffset(Offset = "0x30")]
    private RoomAmbientData _ambientData;

    [Token(Token = "0x17001251")]
    private Vector3 ListenerPos
    {
        [Token(Token = "0x60078F7")]
        [Address(RVA = "0x22512E0", Offset = "0x224FCE0", VA = "0x1822512E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F7 token=0x60078F7 RVA=0x22512E0"); }
    }

    [Token(Token = "0x60078F8")]
    [Address(RVA = "0x22514B0", Offset = "0x224FEB0", VA = "0x1822514B0")]
    public RoomPrecipitationCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F8 token=0x60078F8 RVA=0x22514B0");
    }

    [Token(Token = "0x60078F9")]
    [Address(RVA = "0x22516B0", Offset = "0x22500B0", VA = "0x1822516B0")]
    public void UpdateRoom(ISpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F9 token=0x60078F9 RVA=0x22516B0");
    }

    [Token(Token = "0x60078FA")]
    [Address(RVA = "0x2251790", Offset = "0x2250190", VA = "0x182251790")]
    public float CalculateNormalizedVolumeByRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078FA token=0x60078FA RVA=0x2251790");
    }

    [Token(Token = "0x60078FB")]
    [Address(RVA = "0x22519D0", Offset = "0x22503D0", VA = "0x1822519D0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078FB token=0x60078FB RVA=0x22519D0");
    }
}
