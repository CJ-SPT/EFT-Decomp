// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Data;

[Serializable]
[Token(Token = "0x20011E4")]
public class LocationBakeSettings
{
    [Token(Token = "0x4006DFA")]
    [FieldOffset(Offset = "0x10")]
    private float _maxDistance;

    [Token(Token = "0x4006DFB")]
    [FieldOffset(Offset = "0x14")]
    [Space]
    [Tooltip("Maximum propagation depth for indoor→indoor room pairs")]
    [Min(1f)]
    public int maxDepthIndoorToIndoor;

    [Token(Token = "0x4006DFC")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Maximum propagation depth for indoor→outdoor room pairs")]
    [Min(1f)]
    public int maxDepthIndoorToOutdoor;

    [Token(Token = "0x4006DFD")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Maximum propagation depth for outdoor→outdoor room pairs")]
    [Min(1f)]
    public int maxDepthOutdoorToOutdoor;

    [Token(Token = "0x4006DFE")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Maximum distance for outdoor→outdoor room pairs")]
    [Min(1f)]
    public int maxDistanceOutdoorToOutdoor;

    [Token(Token = "0x4006DFF")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Maximum distance for indoor→outdoor room pairs")]
    [Min(1f)]
    public int maxDistanceIndoorToOutdoor;

    [Token(Token = "0x4006E00")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Maximum distance for indoor→indoor room pairs")]
    [Min(1f)]
    public int maxDistanceIndoorToIndoor;

    [Token(Token = "0x60075D6")]
    [Address(RVA = "0x22249D0", Offset = "0x22233D0", VA = "0x1822249D0")]
    public void Write(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D6 token=0x60075D6 RVA=0x22249D0");
    }

    [Token(Token = "0x60075D7")]
    [Address(RVA = "0x2224A90", Offset = "0x2223490", VA = "0x182224A90")]
    public void Read(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D7 token=0x60075D7 RVA=0x2224A90");
    }

    [Token(Token = "0x60075D8")]
    [Address(RVA = "0x2224B50", Offset = "0x2223550", VA = "0x182224B50")]
    public LocationBakeSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D8 token=0x60075D8 RVA=0x2224B50");
    }
}
