// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace CW2.Animations;

[Serializable]
[Token(Token = "0x2001020")]
public class SmoothRandom
{
    [Token(Token = "0x4006459")]
    [FieldOffset(Offset = "0x10")]
    [FormerlySerializedAs("Amlitude")]
    [Range(0f, 5f)]
    public float Amplitude;

    [Token(Token = "0x400645A")]
    [FieldOffset(Offset = "0x14")]
    [MinMaxVec2(0f, 1f, -1f)]
    public Vector2 MinMaxDelay;

    [Token(Token = "0x400645B")]
    [FieldOffset(Offset = "0x1C")]
    [Range(0f, 2f)]
    public float Hardness;

    [Token(Token = "0x400645C")]
    [FieldOffset(Offset = "0x20")]
    private float _countDown;

    [Token(Token = "0x400645D")]
    [FieldOffset(Offset = "0x24")]
    private float _currentVal;

    [Token(Token = "0x400645E")]
    [FieldOffset(Offset = "0x28")]
    private float _increase;

    [Token(Token = "0x6006C09")]
    [Address(RVA = "0x217DB90", Offset = "0x217C590", VA = "0x18217DB90")]
    public float GetValue(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C09 token=0x6006C09 RVA=0x217DB90");
    }

    [Token(Token = "0x6006C0A")]
    [Address(RVA = "0x217DC30", Offset = "0x217C630", VA = "0x18217DC30")]
    public SmoothRandom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C0A token=0x6006C0A RVA=0x217DC30");
    }
}
