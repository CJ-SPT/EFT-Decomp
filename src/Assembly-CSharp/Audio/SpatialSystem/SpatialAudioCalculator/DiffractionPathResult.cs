// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011BA")]
public struct DiffractionPathResult
{
    [Token(Token = "0x4006C7F")]
    [FieldOffset(Offset = "0x0")]
    public float pathLength;

    [Token(Token = "0x4006C80")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 diffractionPoint;

    [Token(Token = "0x4006C81")]
    [FieldOffset(Offset = "0x10")]
    public float energyFactor;

    [Token(Token = "0x4006C82")]
    [FieldOffset(Offset = "0x14")]
    public bool isDirectPath;

    [Token(Token = "0x170011E4")]
    public static DiffractionPathResult NoPath
    {
        [Token(Token = "0x6007563")]
        [Address(RVA = "0x2217A30", Offset = "0x2216430", VA = "0x182217A30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007563 token=0x6007563 RVA=0x2217A30"); }
    }

    [Token(Token = "0x170011E5")]
    public bool FoundPath
    {
        [Token(Token = "0x6007565")]
        [Address(RVA = "0x2217AF0", Offset = "0x22164F0", VA = "0x182217AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007565 token=0x6007565 RVA=0x2217AF0"); }
    }

    [Token(Token = "0x6007564")]
    [Address(RVA = "0x2217AA0", Offset = "0x22164A0", VA = "0x182217AA0")]
    public static DiffractionPathResult DirectPath(float directDistance, float3 endPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007564 token=0x6007564 RVA=0x2217AA0");
    }
}
