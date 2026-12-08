// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Collections;
using UnityEngine;

[Token(Token = "0x2000F1E")]
public class VolumetricBounds
{
    [Token(Token = "0x4005E1D")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _maxParticles;

    [Token(Token = "0x4005E1E")]
    [FieldOffset(Offset = "0x14")]
    private readonly float _maxLength;

    [Token(Token = "0x4005E1F")]
    [FieldOffset(Offset = "0x18")]
    private NativeArray<Vector3> _directions;

    [Token(Token = "0x6006680")]
    [Address(RVA = "0x20C4BA0", Offset = "0x20C35A0", VA = "0x1820C4BA0")]
    public VolumetricBounds(float radius, float subdivisions, int maxParticles, float maxLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006680 token=0x6006680 RVA=0x20C4BA0");
    }

    [Token(Token = "0x6006681")]
    [Address(RVA = "0x20C4BE0", Offset = "0x20C35E0", VA = "0x1820C4BE0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006681 token=0x6006681 RVA=0x20C4BE0");
    }

    [Token(Token = "0x6006682")]
    [Address(RVA = "0x20C4C20", Offset = "0x20C3620", VA = "0x1820C4C20")]
    public void RayCast(List<Vector3> output, Vector3 origin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006682 token=0x6006682 RVA=0x20C4C20");
    }

    [Token(Token = "0x6006683")]
    [Address(RVA = "0x20C5280", Offset = "0x20C3C80", VA = "0x1820C5280")]
    private void AddPointInRadius(
        in NativeArray<RaycastHit> hitResults,
        List<Vector3> output,
        float radius,
        Vector3 origin,
        Vector3 dirOffset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006683 token=0x6006683 RVA=0x20C5280");
    }

    [Token(Token = "0x6006684")]
    [Address(RVA = "0x20C5870", Offset = "0x20C4270", VA = "0x1820C5870")]
    private static NativeArray<Vector3> ComputeDirections(float r, float n)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006684 token=0x6006684 RVA=0x20C5870");
    }
}
