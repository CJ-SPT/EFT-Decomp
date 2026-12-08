// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011A3")]
public class DirectionalWeightCalculator
{
    [Token(Token = "0x4006C31")]
    private const float WEIGHTS_EPSILON = 1E-05f;

    [Token(Token = "0x4006C32")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _listenerTransform;

    [Token(Token = "0x6007503")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public DirectionalWeightCalculator(Transform listenerTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007503 token=0x6007503 RVA=0x700780");
    }

    [Token(Token = "0x6007504")]
    [Address(RVA = "0x22139E0", Offset = "0x22123E0", VA = "0x1822139E0")]
    public DirectionalWeights Calculate(Vector3 soundPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007504 token=0x6007504 RVA=0x22139E0");
    }

    [Token(Token = "0x6007505")]
    [Address(RVA = "0x2213CA0", Offset = "0x22126A0", VA = "0x182213CA0")]
    public DirectionalWeights Influence(
        DirectionalWeights w,
        float rotationCoefficient,
        float distanceCoefficient,
        float distancePercentage
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007505 token=0x6007505 RVA=0x2213CA0");
    }
}
