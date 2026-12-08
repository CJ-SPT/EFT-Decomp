// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.Data;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Data;

[Serializable]
[Token(Token = "0x20011E1")]
public class TransmissionSettings
{
    [Token(Token = "0x4006DE0")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Number of additional rays used to check transmission around the center ray")]
    public QualityIntValue[] initialRaysCount;

    [Token(Token = "0x4006DE1")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Energy loss factor per unit of thickness for transmission")]
    public float absorptionPerUnit;

    [Token(Token = "0x4006DE2")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Radius of the circle on which widening transmission rays are cast")]
    public float raysWideningRadius;

    [Token(Token = "0x4006DE3")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Vertical offset for second sampling level above listener and source")]
    public float listenerHeightSamplingOffset;

    [Token(Token = "0x4006DE4")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Vertical offset for second sampling level above listener and source")]
    public float sourceHeightSamplingOffset;

    [Token(Token = "0x4006DE5")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Minimum thickness of an obstacle to start absorbing transmitted sound energy")]
    public float obstacleMinThickness;

    [Token(Token = "0x4006DE6")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Maximum thickness of an obstacle before it's considered fully blocking transmission")]
    public float obstacleMaxThickness;

    [Token(Token = "0x4006DE7")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Minimum energy threshold for transmitted sound")]
    public float minEnergyThreshold;

    [Token(Token = "0x4006DE8")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Use Raycast instead of Spherecast for transmission")]
    public bool useRaycast;

    [Token(Token = "0x4006DE9")]
    [FieldOffset(Offset = "0x38")]
    public float minClearPathScore;

    [Token(Token = "0x4006DEA")]
    [FieldOffset(Offset = "0x40")]
    private Dictionary<EAudioQuality, int> _initialRaysCountMap;

    [Token(Token = "0x60075D0")]
    [Address(RVA = "0x2224110", Offset = "0x2222B10", VA = "0x182224110")]
    public int GetRaysCountByQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D0 token=0x60075D0 RVA=0x2224110");
    }

    [Token(Token = "0x60075D1")]
    [Address(RVA = "0x22242B0", Offset = "0x2222CB0", VA = "0x1822242B0")]
    public void Apply(TransmissionSettings newSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D1 token=0x60075D1 RVA=0x22242B0");
    }

    [Token(Token = "0x60075D2")]
    [Address(RVA = "0x2224360", Offset = "0x2222D60", VA = "0x182224360")]
    public TransmissionSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D2 token=0x60075D2 RVA=0x2224360");
    }
}
