// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Audio.AmbientSubsystem;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001195")]
public interface ISpatialAudioRoom : ISpatialRoom
{
    [Token(Token = "0x170011C8")]
    EAudioRoomTypeMask Type
    {
        [Token(Token = "0x60074AF")]
        get;
    }

    [Token(Token = "0x170011C9")]
    string Name
    {
        [Token(Token = "0x60074B0")]
        get;
    }

    [Token(Token = "0x170011CA")]
    BoxCollider[] Colliders
    {
        [Token(Token = "0x60074B1")]
        get;
    }

    [Token(Token = "0x170011CB")]
    bool IsOutdoor
    {
        [Token(Token = "0x60074B2")]
        get;
    }

    [Token(Token = "0x170011CC")]
    bool IsIsolated
    {
        [Token(Token = "0x60074B3")]
        get;
    }

    [Token(Token = "0x170011CD")]
    float RoomSize
    {
        [Token(Token = "0x60074B4")]
        get;
    }

    [Token(Token = "0x170011CE")]
    RoomAmbientData RoomAmbientData
    {
        [Token(Token = "0x60074B5")]
        get;
    }

    [Token(Token = "0x170011CF")]
    Bounds Bounds
    {
        [Token(Token = "0x60074B6")]
        get;
    }

    [Token(Token = "0x170011D0")]
    bool IsValid
    {
        [Token(Token = "0x60074B7")]
        get;
    }

    [Token(Token = "0x170011D1")]
    AudioRoomAreaColliderCache[] ColliderCache
    {
        [Token(Token = "0x60074B8")]
        get;
    }

    [Token(Token = "0x60074B9")]
    bool CheckIsolationRelation(ISpatialAudioRoom roomToCheck);

    [Token(Token = "0x60074BA")]
    void PlayRoomToneSound();

    [Token(Token = "0x60074BB")]
    void StopRoomToneSound();
}
