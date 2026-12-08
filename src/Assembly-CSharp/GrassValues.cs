// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000D82")]
public class GrassValues
{
    [Token(Token = "0x40051E7")]
    [FieldOffset(Offset = "0x10")]
    public float AngleInRads;

    [Token(Token = "0x40051E8")]
    [FieldOffset(Offset = "0x14")]
    public float TailLength;

    [Token(Token = "0x40051E9")]
    [FieldOffset(Offset = "0x18")]
    [Range(0.01f, 16f)]
    public float Radius;

    [Token(Token = "0x40051EA")]
    [FieldOffset(Offset = "0x1C")]
    [Range(0.01f, 16f)]
    public float PressedRadius;

    [Token(Token = "0x40051EB")]
    [FieldOffset(Offset = "0x20")]
    public float ReturnTime;

    [Token(Token = "0x6005CCD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GrassValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CCD token=0x6005CCD RVA=0x6C2000");
    }

    [Token(Token = "0x6005CCE")]
    [Address(RVA = "0x1FA1EF0", Offset = "0x1FA08F0", VA = "0x181FA1EF0")]
    public GrassValues(float angleInRads, float tailLength, float radius, float pressedRadius, float returnTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CCE token=0x6005CCE RVA=0x1FA1EF0");
    }

    [Token(Token = "0x6005CCF")]
    [Address(RVA = "0xE799C0", Offset = "0xE783C0", VA = "0x180E799C0")]
    public Vector4 ToVector4ExceptReturnTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CCF token=0x6005CCF RVA=0xE799C0");
    }

    [Token(Token = "0x6005CD0")]
    [Address(RVA = "0x1FA1F20", Offset = "0x1FA0920", VA = "0x181FA1F20")]
    public void Lerp(GrassValues from, GrassValues to, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CD0 token=0x6005CD0 RVA=0x1FA1F20");
    }
}
