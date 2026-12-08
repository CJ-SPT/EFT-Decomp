// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B19")]
public static class MovementDirectionExtension
{
    [Token(Token = "0x4009DE4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<byte, Vector2> CONVERSION_DICTIONARY;

    [Token(Token = "0x4009DE5")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Dictionary<EMovementDirection, float> INVERT_CONVERSION_DICTIONARY;

    [Token(Token = "0x600B1D9")]
    [Address(RVA = "0x8241A0", Offset = "0x822BA0", VA = "0x1808241A0")]
    public static EMovementDirection ConvertToMovementDirection(Vector2 movementDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1D9 token=0x600B1D9 RVA=0x8241A0");
    }

    [Token(Token = "0x600B1DA")]
    [Address(RVA = "0x8242F0", Offset = "0x822CF0", VA = "0x1808242F0")]
    public static float InvertDirection(this EMovementDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1DA token=0x600B1DA RVA=0x8242F0");
    }

    [Token(Token = "0x600B1DB")]
    [Address(RVA = "0x824400", Offset = "0x822E00", VA = "0x180824400")]
    public static Vector2 ToVector2(this EMovementDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1DB token=0x600B1DB RVA=0x824400");
    }

    [Token(Token = "0x600B1DC")]
    [Address(RVA = "0x824520", Offset = "0x822F20", VA = "0x180824520")]
    public static bool IsDiagonal(this EMovementDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1DC token=0x600B1DC RVA=0x824520");
    }

    [Token(Token = "0x600B1DD")]
    [Address(RVA = "0x824540", Offset = "0x822F40", VA = "0x180824540")]
    static MovementDirectionExtension()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1DD token=0x600B1DD RVA=0x824540");
    }
}
