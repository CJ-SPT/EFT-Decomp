// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Mathematics;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011D7")]
internal static class TransmissionCalculatorUtils
{
    [Token(Token = "0x4006DBB")]
    private const float TWO_PI = (float)Math.PI * 2f;

    [Token(Token = "0x60075B0")]
    [Address(RVA = "0x2222A00", Offset = "0x2221400", VA = "0x182222A00")]
    public static float3 ComputeMainDirection(float3 listenerPos, float3 sourcePos, float minDistanceThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B0 token=0x60075B0 RVA=0x2222A00");
    }

    [Token(Token = "0x60075B1")]
    [Address(RVA = "0x2222B10", Offset = "0x2221510", VA = "0x182222B10")]
    public static void ComputeHorizontalAxes(float3 mainDirection, float minDistanceThreshold, out float3 forwardXZ, out float3 rightXZ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B1 token=0x60075B1 RVA=0x2222B10");
    }

    [Token(Token = "0x60075B2")]
    [Address(RVA = "0x2222BE0", Offset = "0x22215E0", VA = "0x182222BE0")]
    public static float3 CalculateRayOffset(int rayIndex, int wideningRayCount, float wideningRadius, float3 forwardXZ, float3 rightXZ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B2 token=0x60075B2 RVA=0x2222BE0");
    }

    [Token(Token = "0x60075B3")]
    [Address(RVA = "0x2222D40", Offset = "0x2221740", VA = "0x182222D40")]
    public static float3 ApplyHeightOffset(float3 basePosition, float height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B3 token=0x60075B3 RVA=0x2222D40");
    }

    [Token(Token = "0x60075B4")]
    [Address(RVA = "0x2222D60", Offset = "0x2221760", VA = "0x182222D60")]
    public static float ComputeDistanceSq(float3 a, float3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B4 token=0x60075B4 RVA=0x2222D60");
    }

    [Token(Token = "0x60075B5")]
    [Address(RVA = "0x2222DB0", Offset = "0x22217B0", VA = "0x182222DB0")]
    public static float ComputeCastDistance(float distSq)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B5 token=0x60075B5 RVA=0x2222DB0");
    }

    [Token(Token = "0x60075B6")]
    [Address(RVA = "0x2222DC0", Offset = "0x22217C0", VA = "0x182222DC0")]
    public static bool IsValidCastDistance(float distSq, float sphereCastRadius, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B6 token=0x60075B6 RVA=0x2222DC0");
    }
}
