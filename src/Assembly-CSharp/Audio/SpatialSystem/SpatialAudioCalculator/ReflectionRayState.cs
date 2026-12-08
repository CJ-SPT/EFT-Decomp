// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011D0")]
public struct ReflectionRayState
{
    [Token(Token = "0x4006D6A")]
    [FieldOffset(Offset = "0x0")]
    public bool isActive;

    [Token(Token = "0x4006D6B")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 currentOrigin;

    [Token(Token = "0x4006D6C")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 currentDirection;

    [Token(Token = "0x4006D6D")]
    [FieldOffset(Offset = "0x1C")]
    public float distanceTraveled;

    [Token(Token = "0x4006D6E")]
    [FieldOffset(Offset = "0x20")]
    public float remainingDistance;

    [Token(Token = "0x4006D6F")]
    [FieldOffset(Offset = "0x24")]
    public int reflectionCount;

    [Token(Token = "0x4006D70")]
    [FieldOffset(Offset = "0x28")]
    public float currentEnergy;

    [Token(Token = "0x4006D71")]
    [FieldOffset(Offset = "0x2C")]
    public int raySegmentCommandIndex;

    [Token(Token = "0x4006D72")]
    [FieldOffset(Offset = "0x30")]
    public int listenerCheckSphereCommandIndex;
}
