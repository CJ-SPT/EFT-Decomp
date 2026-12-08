// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000E7C")]
public class RangedInt
{
    [Token(Token = "0x4005963")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private int min;

    [Token(Token = "0x4005964")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private int max;

    [Token(Token = "0x17000F20")]
    public int Min
    {
        [Token(Token = "0x6006271")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06006271 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.min;
        }
    }

    [Token(Token = "0x17000F21")]
    public int Max
    {
        [Token(Token = "0x6006272")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get
        {
            // Reimplemented token=0x06006272 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.max;
        }
    }

    [Token(Token = "0x6006273")]
    [Address(RVA = "0xCE50F0", Offset = "0xCE3AF0", VA = "0x180CE50F0")]
    public RangedInt(int min, int max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006273 token=0x6006273 RVA=0xCE50F0");
    }

    [Token(Token = "0x6006274")]
    [Address(RVA = "0x2055C80", Offset = "0x2054680", VA = "0x182055C80")]
    public int Random()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006274 token=0x6006274 RVA=0x2055C80");
    }

    [Token(Token = "0x6006275")]
    [Address(RVA = "0x2055CE0", Offset = "0x20546E0", VA = "0x182055CE0")]
    public int Clamp(int input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006275 token=0x6006275 RVA=0x2055CE0");
    }
}
