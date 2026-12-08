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
[Token(Token = "0x20011E0")]
public class DiffractionSettings
{
    [Token(Token = "0x4006DDA")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Number of rays used to search for an edge candidate from each side (source/listener hit point)")]
    public QualityIntValue[] edgeSearchRayCount;

    [Token(Token = "0x4006DDB")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Maximum distance from edge to consider for diffraction")]
    public float maxEdgeDist;

    [Token(Token = "0x4006DDC")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Maximum allowed path length multiplier for diffracted rays")]
    public float maxPathFactor;

    [Token(Token = "0x4006DDD")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Length of the rays used to search for edge candidates")]
    public float edgeSearchRayLength;

    [Token(Token = "0x4006DDE")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Offset from the candidate edge point when checking visibility from source/listener")]
    public float edgeValidationRayOffset;

    [Token(Token = "0x4006DDF")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<EAudioQuality, int> _edgeSearchRayCount;

    [Token(Token = "0x60075CD")]
    [Address(RVA = "0x2223D00", Offset = "0x2222700", VA = "0x182223D00")]
    public int GetRaysCountByQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075CD token=0x60075CD RVA=0x2223D00");
    }

    [Token(Token = "0x60075CE")]
    [Address(RVA = "0x2223EA0", Offset = "0x22228A0", VA = "0x182223EA0")]
    public void Apply(DiffractionSettings newSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075CE token=0x60075CE RVA=0x2223EA0");
    }

    [Token(Token = "0x60075CF")]
    [Address(RVA = "0x2223F20", Offset = "0x2222920", VA = "0x182223F20")]
    public DiffractionSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075CF token=0x60075CF RVA=0x2223F20");
    }
}
