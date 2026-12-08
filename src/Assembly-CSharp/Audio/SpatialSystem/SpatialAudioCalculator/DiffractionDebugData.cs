// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011B8")]
public class DiffractionDebugData
{
    [Token(Token = "0x4006C70")]
    [FieldOffset(Offset = "0x10")]
    public readonly List<Vector3> candidateEdgePoints;

    [Token(Token = "0x4006C71")]
    [FieldOffset(Offset = "0x18")]
    public readonly List<Tuple<Vector3, Vector3, bool>> validationLines;

    [Token(Token = "0x4006C72")]
    [FieldOffset(Offset = "0x20")]
    public readonly List<Tuple<Vector3, Vector3, bool>> searchLines;

    [Token(Token = "0x4006C73")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 sourceHitPoint;

    [Token(Token = "0x4006C74")]
    [FieldOffset(Offset = "0x34")]
    public Vector3 listenerHitPoint;

    [Token(Token = "0x4006C75")]
    [FieldOffset(Offset = "0x40")]
    public Vector3 bestEdgePoint;

    [Token(Token = "0x4006C76")]
    [FieldOffset(Offset = "0x4C")]
    public bool needsEdgeSearch;

    [Token(Token = "0x4006C77")]
    [FieldOffset(Offset = "0x4D")]
    public bool foundPath;

    [Token(Token = "0x6007562")]
    [Address(RVA = "0x2217860", Offset = "0x2216260", VA = "0x182217860")]
    public DiffractionDebugData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007562 token=0x6007562 RVA=0x2217860");
    }
}
