// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20005C9")]
public struct AIGrenadeThrowPositionPair
{
    [Token(Token = "0x4001F83")]
    public const float MaxDistanceBetweenPositions = 1.5f;

    [Token(Token = "0x4001F84")]
    public const float MaxHorizontalOffset = 0.2f;

    [Token(Token = "0x4001F85")]
    [FieldOffset(Offset = "0x0")]
    public Vector3 StayPosition;

    [Token(Token = "0x4001F86")]
    [FieldOffset(Offset = "0xC")]
    public Vector3 ThrowFromPosition;

    [Token(Token = "0x6002B4A")]
    [Address(RVA = "0x1B457C0", Offset = "0x1B441C0", VA = "0x181B457C0")]
    public AIGrenadeThrowPositionPair(Vector3 stayPosition, Vector3 throwFromPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B4A token=0x6002B4A RVA=0x1B457C0");
    }

    [Token(Token = "0x6002B4B")]
    [Address(RVA = "0x1B457E0", Offset = "0x1B441E0", VA = "0x181B457E0")]
    public static bool TryValidate(Vector3 stayPosition, Vector3 throwFromPosition, out string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B4B token=0x6002B4B RVA=0x1B457E0");
    }

    [Token(Token = "0x6002B4C")]
    [Address(RVA = "0x1B45B90", Offset = "0x1B44590", VA = "0x181B45B90")]
    public bool IsValid(out string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B4C token=0x6002B4C RVA=0x1B45B90");
    }
}
