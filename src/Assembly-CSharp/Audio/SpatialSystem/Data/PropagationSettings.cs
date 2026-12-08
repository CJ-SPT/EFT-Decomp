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
[Token(Token = "0x20011E2")]
public class PropagationSettings
{
    [Token(Token = "0x4006DEB")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("percentage total routes count by quality")]
    public QualityFloatValue[] routesCompressionFactorByQuality;

    [Token(Token = "0x4006DEC")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Weight of distance factor in propagation-based occlusion calculation")]
    public float distanceWeight;

    [Token(Token = "0x4006DED")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Exponent applied to diffraction factor in propagation calculation")]
    public float diffractionExponent;

    [Token(Token = "0x4006DEE")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Exponent applied to height influence (normalized)")]
    public float heightExponent;

    [Token(Token = "0x4006DEF")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Weight of ascending segment height cost")]
    public float segmentHeightWeightUp;

    [Token(Token = "0x4006DF0")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Weight of descending segment height cost")]
    public float segmentHeightWeightDown;

    [Token(Token = "0x4006DF1")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Min cost percentage when source or listener close to portal")]
    public float minPortalCostPercent;

    [Token(Token = "0x4006DF2")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Number of portal-to-portal relaxation iterations")]
    [Obsolete]
    public int relaxationIterations;

    [Token(Token = "0x4006DF3")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Weight of absolute vertical displacement in propagation calculation")]
    public float absoluteHeightWeight;

    [Token(Token = "0x4006DF4")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Typical room height (in meters) for normalization of vertical displacement")]
    public float typicalRoomHeight;

    [Token(Token = "0x4006DF5")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Max path segment length (in meters) for normalization of magnitude scaling")]
    public float maxSegmentLength;

    [Token(Token = "0x4006DF6")]
    [FieldOffset(Offset = "0x40")]
    private Dictionary<EAudioQuality, float> _routesCompressionFactorByQualityMap;

    [Token(Token = "0x60075D3")]
    [Address(RVA = "0x2224560", Offset = "0x2222F60", VA = "0x182224560")]
    public float GetCompressionFactorByQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D3 token=0x60075D3 RVA=0x2224560");
    }

    [Token(Token = "0x60075D4")]
    [Address(RVA = "0x2224710", Offset = "0x2223110", VA = "0x182224710")]
    public void Apply(PropagationSettings newSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D4 token=0x60075D4 RVA=0x2224710");
    }

    [Token(Token = "0x60075D5")]
    [Address(RVA = "0x22247D0", Offset = "0x22231D0", VA = "0x1822247D0")]
    public PropagationSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D5 token=0x60075D5 RVA=0x22247D0");
    }
}
