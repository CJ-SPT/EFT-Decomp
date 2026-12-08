// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012B8")]
internal struct AverageAttenuatedDirection
{
    [Token(Token = "0x400716A")]
    [FieldOffset(Offset = "0x0")]
    public Vector3 closestPoint;

    [Token(Token = "0x400716B")]
    [FieldOffset(Offset = "0xC")]
    public Vector3 averageDirection;

    [Token(Token = "0x400716C")]
    [FieldOffset(Offset = "0x18")]
    public double closestDistance;

    [Token(Token = "0x400716D")]
    [FieldOffset(Offset = "0x20")]
    public double averageSpread;

    [Token(Token = "0x400716E")]
    [FieldOffset(Offset = "0x28")]
    public bool withinRange;

    [Token(Token = "0x400716F")]
    [FieldOffset(Offset = "0x29")]
    public bool isInside;
}
